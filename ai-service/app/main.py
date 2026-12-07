from datetime import datetime

from fastapi import FastAPI, Request
from fastapi.exceptions import RequestValidationError
from fastapi.responses import JSONResponse
from starlette.exceptions import HTTPException

from .chat_engine import SUPPORTED_TOPICS, answer_question, normalize_text, topics_for
from .config import ISTANBUL, Settings
from .data_provider import DataSourceUnavailable, ObservationPeriod, load_history
from .forecaster import ProductForecast, calculate_forecast, danger_list
from .models import ChatRequest, ChatResponse, ErrorResponse, Forecast, HealthResponse


app = FastAPI(title="StockPulse Stok Tahmin Servisi")
DATA_ERRORS = {503: {"model": ErrorResponse}, 500: {"model": ErrorResponse}}


@app.exception_handler(RequestValidationError)
async def invalid_request(_: Request, __: RequestValidationError) -> JSONResponse:
    return JSONResponse(status_code=422, content={"detail": "message alanı boş olmayan bir metin olmalıdır."})


@app.exception_handler(HTTPException)
async def http_error(_: Request, error: HTTPException) -> JSONResponse:
    return JSONResponse(
        status_code=error.status_code,
        content={"detail": str(error.detail)},
        headers=error.headers,
    )


@app.exception_handler(DataSourceUnavailable)
async def data_unavailable(_: Request, error: DataSourceUnavailable) -> JSONResponse:
    return JSONResponse(status_code=503, content={"detail": str(error)})


@app.exception_handler(Exception)
async def unexpected_error(_: Request, __: Exception) -> JSONResponse:
    return JSONResponse(status_code=500, content={"detail": "Beklenmeyen bir sunucu hatası oluştu."})


def current_forecasts() -> list[ProductForecast]:
    period = ObservationPeriod.six_months_before(datetime.now(ISTANBUL).date())
    products = load_history(Settings.from_environment(), period)
    return [calculate_forecast(product, period) for product in products]


@app.get("/health")
def health() -> HealthResponse:
    return HealthResponse(status="ok")


@app.get("/api/v1/forecasts", responses=DATA_ERRORS)
def forecasts() -> list[Forecast]:
    return [entry.forecast for entry in current_forecasts()]


@app.get("/api/v1/forecasts/danger-list", responses=DATA_ERRORS)
def forecasts_danger_list() -> list[Forecast]:
    return [entry.forecast for entry in danger_list(current_forecasts())]


@app.post("/api/v1/chat", responses={422: {"model": ErrorResponse}, **DATA_ERRORS})
def chat(request: ChatRequest) -> ChatResponse:
    message = normalize_text(request.message)
    topics = topics_for(message)
    try:
        forecasts = current_forecasts()
    except DataSourceUnavailable:
        if topics:
            raise
        return ChatResponse(answer=SUPPORTED_TOPICS)
    return ChatResponse(answer=answer_question(message, topics, forecasts))
