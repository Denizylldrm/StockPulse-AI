from datetime import date
from typing import Annotated, Literal

from pydantic import BaseModel, Field, StringConstraints


RiskLevel = Literal["Critical", "Warning", "Safe"]


class Forecast(BaseModel):
    product_id: int
    product_name: str
    estimated_daily_demand: Annotated[float, Field(ge=0)]
    estimated_stockout_date: date | None
    estimated_days_left: Annotated[float, Field(ge=0)] | None
    recommended_order_qty: Annotated[int, Field(ge=0)]
    risk_level: RiskLevel


class HealthResponse(BaseModel):
    status: Literal["ok"]


class ChatRequest(BaseModel):
    message: Annotated[str, StringConstraints(strict=True, strip_whitespace=True, min_length=1)]


class ChatResponse(BaseModel):
    answer: str


class ErrorResponse(BaseModel):
    detail: str
