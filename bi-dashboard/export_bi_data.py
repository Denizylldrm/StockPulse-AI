import csv
import sys
from collections import Counter
from contextlib import closing
from dataclasses import dataclass
from datetime import UTC, date, datetime, time
from decimal import Decimal
from pathlib import Path
from tempfile import TemporaryDirectory

DASHBOARD_DIR = Path(__file__).resolve().parent
sys.dont_write_bytecode = True
sys.path.insert(0, str(DASHBOARD_DIR.parent / "ai-service"))

import pyodbc

from app.config import ISTANBUL, Settings
from app.data_provider import (
    MOCK_PRODUCTS,
    MOCK_SUPPLIERS,
    ObservationPeriod,
    ProductHistory,
    generate_mock_sales,
)
from app.forecaster import calculate_forecast


PRODUCT_COLUMNS = (
    "product_id", "sku", "product_name", "category_name", "supplier_name",
    "stock_qty", "critical_stock", "lead_time_days", "is_active", "unit_cost", "unit_price",
    "estimated_daily_demand", "estimated_days_left", "estimated_stockout_date",
    "recommended_order_qty", "risk_level", "observation_start", "as_of_date", "data_source",
)
SALES_COLUMNS = (
    "sale_id", "sale_date", "sale_month", "sale_year", "product_id", "product_name",
    "category_name", "supplier_name", "quantity", "unit_price", "unit_cost",
    "total_sales_amount", "estimated_gross_profit",
)

EXPORT_QUERY = """
SELECT p.ProductId AS product_id, p.Sku AS sku, p.ProductName AS product_name,
       c.CategoryName AS category_name, sp.SupplierName AS supplier_name,
       p.StockQty AS stock_qty, p.CriticalStock AS critical_stock,
       sp.LeadTimeDays AS lead_time_days, p.IsActive AS is_active,
       p.UnitCost AS unit_cost, p.UnitPrice AS unit_price,
       lines.SaleId AS sale_id, lines.SaleDate AS sale_date,
       lines.Quantity AS quantity, lines.UnitPrice AS sale_unit_price
FROM dbo.Products AS p
INNER JOIN dbo.Categories AS c ON c.CategoryId = p.CategoryId
INNER JOIN dbo.Suppliers AS sp ON sp.SupplierId = p.SupplierId
LEFT JOIN (
    SELECT i.SaleItemId, i.ProductId, s.SaleId, s.SaleDate, i.Quantity, i.UnitPrice
    FROM dbo.Sales AS s
    INNER JOIN dbo.SaleItems AS i ON i.SaleId = s.SaleId
    WHERE s.SaleDate >= ? AND s.SaleDate < ?
) AS lines ON lines.ProductId = p.ProductId
ORDER BY p.ProductId, lines.SaleDate, lines.SaleItemId;
"""

MOCK_CATEGORIES_AND_COSTS = {
    1: ("Sıcak İçecek", Decimal("55.00")),
    2: ("Sıcak İçecek", Decimal("86.00")),
    3: ("Gıda", Decimal("152.00")),
    4: ("Gıda", Decimal("208.00")),
    5: ("Mutfak Gereçleri", Decimal("66.00")),
    6: ("Mutfak Gereçleri", Decimal("242.00")),
}
MOCK_SUPPLIER_NAMES = {1: "Anadolu Tedarik", 2: "Bereket Gıda", 3: "Ege Dağıtım"}


@dataclass(frozen=True)
class Product:
    product_id: int
    sku: str
    product_name: str
    category_name: str
    supplier_name: str
    stock_qty: int
    critical_stock: int
    lead_time_days: int
    is_active: bool
    unit_cost: Decimal
    unit_price: Decimal


@dataclass(frozen=True)
class SaleLine:
    sale_id: int
    sale_date: date
    product_id: int
    quantity: int
    unit_price: Decimal


def read_sql_export(settings, period):
    start_utc, end_utc = (
        datetime.combine(day, time.min, ISTANBUL).astimezone(UTC).replace(tzinfo=None)
        for day in (period.start, period.end)
    )
    products = {}
    sales = []
    with closing(pyodbc.connect(settings.connection_string(), timeout=5, autocommit=True)) as connection:
        connection.timeout = 5
        with closing(connection.cursor()) as cursor:
            for row in cursor.execute(EXPORT_QUERY, start_utc, end_utc):
                product_id = row.product_id
                if product_id not in products:
                    products[product_id] = Product(
                        product_id=product_id,
                        sku=row.sku,
                        product_name=row.product_name,
                        category_name=row.category_name,
                        supplier_name=row.supplier_name,
                        stock_qty=row.stock_qty,
                        critical_stock=row.critical_stock,
                        lead_time_days=row.lead_time_days,
                        is_active=row.is_active,
                        unit_cost=row.unit_cost,
                        unit_price=row.unit_price,
                    )
                if row.sale_id is not None:
                    local_date = row.sale_date.replace(tzinfo=UTC).astimezone(ISTANBUL).date()
                    sales.append(SaleLine(row.sale_id, local_date, product_id, row.quantity, row.sale_unit_price))
    return products, sales


def read_mock_export(period):
    products = {}
    for product in MOCK_PRODUCTS:
        category, cost = MOCK_CATEGORIES_AND_COSTS[product.product_id]
        products[product.product_id] = Product(
            product.product_id, product.sku, product.name, category,
            MOCK_SUPPLIER_NAMES[product.supplier_id], product.stock_qty, product.critical_stock,
            MOCK_SUPPLIERS[product.supplier_id], True, cost, product.unit_price,
        )
    sales = [
        SaleLine(sale.sale_id, sale.sale_date.astimezone(ISTANBUL).date(),
                 item.product_id, item.quantity, item.unit_price)
        for sale in generate_mock_sales(period)
        for item in sale.items
    ]
    return products, sales


def load_export(settings, period):
    if settings.use_mock_data:
        reason = "Örnek veri modu etkin."
    else:
        try:
            products, sales = read_sql_export(settings, period)
        except pyodbc.Error:
            reason = "SQL Server bağlantısı kurulamadı veya kayıtlar okunamadı."
        else:
            if products:
                print("Veri kaynağı SQL Server.")
                return products, sales, "sql"
            reason = "SQL Server'da ürün kaydı bulunamadı."
    print(f"Veri kaynağı örnek veri. {reason}")
    products, sales = read_mock_export(period)
    return products, sales, "mock"


def product_rows(products, sales, period, source):
    quantities = Counter()
    for sale in sales:
        quantities[sale.product_id] += sale.quantity
    for product in products.values():
        history = ProductHistory(
            product.product_id, product.sku, product.product_name, product.stock_qty,
            product.critical_stock, product.lead_time_days, quantities[product.product_id],
        )
        forecast = calculate_forecast(history, period).forecast
        yield (
            product.product_id, product.sku, product.product_name, product.category_name,
            product.supplier_name, product.stock_qty, product.critical_stock, product.lead_time_days,
            int(product.is_active), product.unit_cost, product.unit_price,
            forecast.estimated_daily_demand, forecast.estimated_days_left,
            forecast.estimated_stockout_date, forecast.recommended_order_qty, forecast.risk_level,
            period.start, period.end, source,
        )


def sales_rows(products, sales):
    for line in sales:
        product = products[line.product_id]
        amount = line.quantity * line.unit_price
        yield (
            line.sale_id, line.sale_date, line.sale_date.month, line.sale_date.year, line.product_id,
            product.product_name, product.category_name, product.supplier_name, line.quantity,
            line.unit_price, product.unit_cost, amount, amount - line.quantity * product.unit_cost,
        )


def write_csv(path, columns, rows):
    with path.open("w", encoding="utf-8-sig", newline="") as stream:
        writer = csv.writer(stream)
        writer.writerow(columns)
        writer.writerows(rows)


def main():
    period = ObservationPeriod.six_months_before(datetime.now(ISTANBUL).date())
    products, sales, source = load_export(Settings.from_environment(), period)
    output_dir = DASHBOARD_DIR / "data"
    try:
        output_dir.mkdir(exist_ok=True)
        with TemporaryDirectory(dir=output_dir) as temporary_dir:
            temporary_dir = Path(temporary_dir)
            forecasts_path = temporary_dir / "products_forecasts.csv"
            sales_path = temporary_dir / "sales_history.csv"
            write_csv(forecasts_path, PRODUCT_COLUMNS, product_rows(products, sales, period, source))
            write_csv(sales_path, SALES_COLUMNS, sales_rows(products, sales))
            forecasts_path.replace(output_dir / forecasts_path.name)
            sales_path.replace(output_dir / sales_path.name)
    except OSError:
        print("CSV dosyaları yazılamadı. Yazma iznini ve dosyaların açık olup olmadığını kontrol edin.",
              file=sys.stderr)
        return 1
    print(f"{len(products)} ürün ve {len(sales)} satış kalemi data klasörüne aktarıldı.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
