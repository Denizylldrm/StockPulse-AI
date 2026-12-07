import logging
from calendar import monthrange
from contextlib import closing
from dataclasses import dataclass
from datetime import UTC, date, datetime, time, timedelta
from decimal import Decimal
from random import Random

import pyodbc

from .config import ISTANBUL, Settings


logger = logging.getLogger("uvicorn.error")

PRODUCTS_QUERY = """
WITH DailySales AS (
    SELECT
        i.ProductId,
        CAST(s.SaleDate AT TIME ZONE 'UTC' AT TIME ZONE 'Turkey Standard Time' AS date) AS LocalDate,
        SUM(CAST(i.Quantity AS bigint)) AS Quantity
    FROM dbo.Sales AS s
    INNER JOIN dbo.SaleItems AS i ON i.SaleId = s.SaleId
    WHERE s.SaleDate >= ? AND s.SaleDate < ?
    GROUP BY i.ProductId,
        CAST(s.SaleDate AT TIME ZONE 'UTC' AT TIME ZONE 'Turkey Standard Time' AS date)
),
ProductSales AS (
    SELECT ProductId, SUM(Quantity) AS Quantity
    FROM DailySales
    GROUP BY ProductId
)
SELECT p.ProductId AS product_id, p.Sku AS sku, p.ProductName AS product_name,
       p.StockQty AS stock_qty, p.CriticalStock AS critical_stock,
       supplier.LeadTimeDays AS lead_time_days, COALESCE(sales.Quantity, 0) AS sold_quantity
FROM dbo.Products AS p
INNER JOIN dbo.Suppliers AS supplier ON supplier.SupplierId = p.SupplierId
LEFT JOIN ProductSales AS sales ON sales.ProductId = p.ProductId
ORDER BY p.ProductId;
"""


@dataclass(frozen=True)
class ProductHistory:
    product_id: int
    sku: str
    product_name: str
    stock_qty: int
    critical_stock: int
    lead_time_days: int
    sold_quantity: int


@dataclass(frozen=True)
class ObservationPeriod:
    start: date
    end: date

    @property
    def days(self) -> int:
        return (self.end - self.start).days

    def utc_bounds(self) -> tuple[datetime, datetime]:
        start_utc = datetime.combine(self.start, time.min, ISTANBUL).astimezone(UTC)
        end_utc = datetime.combine(self.end, time.min, ISTANBUL).astimezone(UTC)
        return start_utc.replace(tzinfo=None), end_utc.replace(tzinfo=None)

    @classmethod
    def six_months_before(cls, today: date) -> "ObservationPeriod":
        year, month_index = divmod(today.year * 12 + today.month - 1 - 6, 12)
        month = month_index + 1
        day = min(today.day, monthrange(year, month)[1])
        return cls(date(year, month, day), today)


@dataclass(frozen=True)
class MockProduct:
    product_id: int
    sku: str
    name: str
    stock_qty: int
    critical_stock: int
    supplier_id: int
    unit_price: Decimal
    max_daily_sales: int


@dataclass(frozen=True)
class MockSaleItem:
    sale_id: int
    product_id: int
    quantity: int
    unit_price: Decimal


@dataclass(frozen=True)
class MockSale:
    sale_id: int
    sale_date: datetime
    total_amount: Decimal
    items: tuple[MockSaleItem, ...]


MOCK_SUPPLIERS = {1: 5, 2: 8, 3: 3}
MOCK_PRODUCTS = (
    MockProduct(1, "KHV-001", "Türk Kahvesi", 0, 5, 1, Decimal("89.90"), 8),
    MockProduct(2, "CAY-002", "Siyah Çay", 14, 8, 2, Decimal("134.50"), 9),
    MockProduct(3, "BAL-003", "Çiçek Balı", 27, 6, 2, Decimal("245.00"), 7),
    MockProduct(4, "ZYG-004", "Zeytinyağı", 95, 10, 3, Decimal("329.90"), 5),
    MockProduct(5, "KUP-005", "Seramik Kupa", 23, 4, 3, Decimal("119.00"), 0),
    MockProduct(6, "DML-006", "Cam Demlik", 0, 2, 1, Decimal("399.90"), 0),
)


class DataSourceUnavailable(Exception):
    pass


def read_sql(settings: Settings, period: ObservationPeriod) -> list[ProductHistory]:
    with closing(pyodbc.connect(settings.connection_string(), timeout=5, autocommit=True)) as connection:
        connection.timeout = 5
        with closing(connection.cursor()) as cursor:
            cursor.execute(PRODUCTS_QUERY, *period.utc_bounds())
            return [
                ProductHistory(
                    product_id=row.product_id,
                    sku=row.sku,
                    product_name=row.product_name,
                    stock_qty=row.stock_qty,
                    critical_stock=row.critical_stock,
                    lead_time_days=row.lead_time_days,
                    sold_quantity=row.sold_quantity,
                )
                for row in cursor
            ]


def generate_mock_sales(period: ObservationPeriod) -> list[MockSale]:
    random = Random(period.end.toordinal())
    sales = []
    for day_offset in range(period.days):
        day = period.start + timedelta(days=day_offset)
        if day.weekday() == 6:
            continue
        sale_id = len(sales) + 1
        items = []
        for product in MOCK_PRODUCTS:
            quantity = random.randint(0, product.max_daily_sales)
            if quantity:
                items.append(MockSaleItem(sale_id, product.product_id, quantity, product.unit_price))
        if items:
            local_time = time(0, 30) if day_offset % 4 == 0 else time(14, 30)
            sale_date = datetime.combine(day, local_time, ISTANBUL).astimezone(UTC)
            total_amount = sum((item.quantity * item.unit_price for item in items), Decimal("0.00"))
            sales.append(MockSale(sale_id, sale_date, total_amount, tuple(items)))
    return sales


def read_mock(period: ObservationPeriod) -> list[ProductHistory]:
    totals = dict.fromkeys((product.product_id for product in MOCK_PRODUCTS), 0)
    for sale in generate_mock_sales(period):
        for item in sale.items:
            totals[item.product_id] += item.quantity
    return [
        ProductHistory(
            product.product_id,
            product.sku,
            product.name,
            product.stock_qty,
            product.critical_stock,
            MOCK_SUPPLIERS[product.supplier_id],
            totals[product.product_id],
        )
        for product in MOCK_PRODUCTS
    ]


def load_history(settings: Settings, period: ObservationPeriod) -> list[ProductHistory]:
    if settings.use_mock_data:
        reason = "Örnek veri modu etkin."
    else:
        try:
            products = read_sql(settings, period)
        except pyodbc.Error:
            reason = "SQL Server bağlantısı kurulamadı veya kayıtlar okunamadı."
        else:
            if products:
                logger.info("Veri kaynağı: SQL Server.")
                return products
            reason = "SQL Server'da okunabilir ürün kaydı yok."

    logger.info("Veri kaynağı: örnek veri. %s", reason)
    try:
        return read_mock(period)
    except OSError as error:
        raise DataSourceUnavailable("Veri kaynağına erişilemiyor.") from error
