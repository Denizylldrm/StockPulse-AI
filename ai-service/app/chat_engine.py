import re
from collections.abc import Sequence
from unicodedata import combining, normalize

from .forecaster import ProductForecast, danger_list


SUPPORTED_TOPICS = (
    "Stok durumu, satış hızı, tahmini tükenme tarihi, tehlike listesi ve sipariş önerisi "
    "hakkında yardımcı olabilirim."
)

TOPIC_PATTERNS = {
    "stock": (
        r"stok[a-z]*|envanter[a-z]*|elde (?:kac|ne kadar)|depoda|elimizde|"
        r"kac (?:adet |tane )?(?:kaldi|kalmis|var)"
    ),
    "demand": r"talep[a-z]*|satis hizi[a-z]*|gunluk satis[a-z]*|(?:gunde|gunluk) (?:kac|ne kadar)|satili[a-z]*|satiyor[a-z]*",
    "stockout": (
        r"tuken[a-z]*|ne zaman (?:bit[a-z]*|kalma[a-z]*)|"
        r"kac gun (?:sonra )?(?:bit[a-z]*|kal[a-z]*|yeter[a-z]*|gider[a-z]*|dayan[a-z]*)|"
        r"ne kadar (?:yeter[a-z]*|gider[a-z]*|dayan[a-z]*)"
    ),
    "danger": r"tehlike[a-z]*|risk[a-z]*|kritik[a-z]*|uyari[a-z]*|tukenmek uzere",
    "order": r"siparis[a-z]*|ikmal[a-z]*|yeniden al[a-z]*|kac (?:adet |tane )?almaliyim",
}

CATALOG_REQUEST = re.compile(
    r"\b(?:hangi|tum|butun|genel|urunler[a-z]*|liste[a-z]*|ozet[a-z]*)\b"
)
GENERIC_REQUEST = re.compile(
    r"^(?:stok(?: durumu)?|(?:gunluk )?talep|satis hizi|(?:tahmini )?tukenme tarihi|"
    r"siparis onerisi)(?: nedir| nasil| ne kadar)?$"
)
DANGER_REQUEST = re.compile(r"\b(?:tehlike|risk|kritik(?: stok)?) liste[a-z]*\b")
ID_PATTERN = re.compile(r"\b(?:urun(?: id| kodu| numarasi)?|id|sku)\s*(\d{1,10})\b")
RISK_LABELS = {"Critical": "kritik", "Warning": "uyarı", "Safe": "güvenli"}


def normalize_text(value: str) -> str:
    folded = normalize("NFKD", value.casefold().replace("ı", "i"))
    folded = "".join(character for character in folded if not combining(character))
    return " ".join(re.findall(r"[^\W_]+", folded))


def topics_for(message: str) -> set[str]:
    return {topic for topic, pattern in TOPIC_PATTERNS.items() if re.search(rf"\b(?:{pattern})\b", message)}


def format_number(value: float) -> str:
    if 0 < value < 0.001:
        return "0,001'den az"
    return f"{value:.3f}".rstrip("0").rstrip(".").replace(".", ",")


def matches_product(message: str, entry: ProductForecast, product_ids: set[int]) -> bool:
    if entry.product.product_id in product_ids:
        return True
    name = normalize_text(entry.product.product_name)
    sku = normalize_text(entry.product.sku)
    return any(
        term and re.search(rf"\b{re.escape(term)}(?:nin|nun|in|un|n[uiae]|d[ae]n|[iu])?\b", message)
        for term in (name, sku)
    )


def describe(entry: ProductForecast, topics: set[str]) -> str:
    product = entry.product
    forecast = entry.forecast
    details = []
    if "stock" in topics or "danger" in topics:
        details.append(f"Mevcut stok {product.stock_qty} adet")
    if "demand" in topics:
        if forecast.estimated_daily_demand > 0:
            details.append(f"Tahmini günlük talep {format_number(forecast.estimated_daily_demand)} adet")
        else:
            details.append("Satış geçmişi pozitif talep tahmini üretmek için yetersiz")
    if "stockout" in topics or "danger" in topics:
        if product.stock_qty == 0:
            details.append("Stok bugün itibarıyla tükenmiş")
        elif forecast.estimated_stockout_date is None or forecast.estimated_days_left is None:
            details.append("Pozitif talep tahmini bulunmadığı için tükenme tarihi belirlenemedi")
        else:
            stockout_date = forecast.estimated_stockout_date.strftime("%d.%m.%Y")
            days = format_number(forecast.estimated_days_left)
            details.append(f"Tahmini tükenme tarihi {stockout_date} ({days} gün)")
    if "danger" in topics:
        details.append(f"Risk düzeyi {RISK_LABELS[forecast.risk_level]}")
    if "order" in topics:
        details.append(f"Önerilen sipariş {forecast.recommended_order_qty} adet")
        if forecast.estimated_daily_demand == 0:
            details.append("Sipariş hesabında kullanılan günlük talep tahmini 0 adet")
    return f"{product.product_name} — " + ". ".join(details) + "."


def answer_question(message: str, topics: set[str], forecasts: Sequence[ProductForecast]) -> str:
    product_ids = {int(match) for match in ID_PATTERN.findall(message)}
    products = [entry for entry in forecasts if matches_product(message, entry, product_ids)]
    if products:
        return "\n".join(describe(entry, topics) for entry in products)

    if product_ids:
        return "Belirttiğiniz ürün bulunamadı. Ürün adını, SKU kodunu veya ürün numarasını kontrol edin."

    if DANGER_REQUEST.search(message) or ("danger" in topics and CATALOG_REQUEST.search(message)):
        products = danger_list(forecasts)
        if not products:
            return "Tehlike listesinde ürün bulunmuyor."
    elif CATALOG_REQUEST.search(message) or GENERIC_REQUEST.fullmatch(message):
        products = list(forecasts)
        if "order" in topics and not ({"demand", "stockout"} & topics) and CATALOG_REQUEST.search(message):
            products = sorted(
                (entry for entry in products if entry.forecast.recommended_order_qty > 0),
                key=lambda entry: (-entry.forecast.recommended_order_qty, entry.product.product_id),
            )
            if not products:
                return "Şu anda sipariş önerilen ürün bulunmuyor."
        if not products:
            return "Kayıtlı ürün bulunmuyor."

    if not products:
        return "Sorudaki ürün bulunamadı. Ürün adını, SKU kodunu veya ürün numarasını belirtebilirsiniz."
    return "\n".join(describe(entry, topics) for entry in products)
