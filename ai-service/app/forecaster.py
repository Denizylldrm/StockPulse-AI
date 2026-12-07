from collections.abc import Iterable
from dataclasses import dataclass
from datetime import timedelta
from fractions import Fraction
from math import ceil

from .data_provider import ObservationPeriod, ProductHistory
from .models import Forecast


@dataclass(frozen=True)
class ProductForecast:
    product: ProductHistory
    forecast: Forecast
    days_left: Fraction | None
    order_target_days: int
    order_target_qty: int


def calculate_forecast(product: ProductHistory, period: ObservationPeriod) -> ProductForecast:
    daily_demand = Fraction(product.sold_quantity, period.days) if period.days > 0 else Fraction(0)
    days_left = product.stock_qty / daily_demand if daily_demand > 0 else None
    stockout_date = period.end + timedelta(days=ceil(days_left)) if days_left is not None else None
    target_days = product.lead_time_days + 7
    order_target_qty = ceil(daily_demand * target_days)

    if product.stock_qty <= product.critical_stock or (
        days_left is not None and days_left <= product.lead_time_days
    ):
        risk_level = "Critical"
    elif days_left is not None and days_left <= target_days:
        risk_level = "Warning"
    else:
        risk_level = "Safe"

    forecast = Forecast(
        product_id=product.product_id,
        product_name=product.product_name,
        estimated_daily_demand=float(daily_demand),
        estimated_stockout_date=stockout_date,
        estimated_days_left=float(days_left) if days_left is not None else None,
        recommended_order_qty=max(0, order_target_qty - product.stock_qty),
        risk_level=risk_level,
    )
    return ProductForecast(product, forecast, days_left, target_days, order_target_qty)


def danger_list(forecasts: Iterable[ProductForecast]) -> list[ProductForecast]:
    return sorted(
        (entry for entry in forecasts if entry.forecast.risk_level != "Safe"),
        key=lambda entry: (
            entry.days_left is None,
            entry.days_left if entry.days_left is not None else 0,
            entry.forecast.risk_level != "Critical",
            entry.product.product_id,
        ),
    )
