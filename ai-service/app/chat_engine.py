import re
from collections.abc import Sequence
from unicodedata import combining, normalize

from .forecaster import ProductForecast, danger_list


SUPPORTED_TOPICS = (
    "Stok durumu, satış hızı, tahmini tükenme tarihi, tehlike listesi ve sipariş önerisi "
    "hakkında yardımcı olabilirim."
)
PRODUCT_NOT_FOUND = "Belirttiğiniz ürün bulunamadı. Ürün adını veya SKU kodunu kontrol edin."

TOPIC_PATTERNS = {
    "stock": (
        r"stok[a-z]*|envanter[a-z]*|elde (?:kac|ne kadar)|depoda|elimizde|"
        r"kac (?:adet |tane )?(?:kaldi|kalmis|var)"
    ),
    "demand": r"tale[pb][a-z]*|satis hizi[a-z]*|gunluk satis[a-z]*|(?:gunde|gunluk) (?:kac|ne kadar)|satili[a-z]*|satiyor[a-z]*",
    "stockout": (
        r"tuken[a-z]*|ne zaman (?:bit[a-z]*|kalma[a-z]*)|"
        r"kac gun (?:sonra )?(?:bit[a-z]*|kal[a-z]*|yeter[a-z]*|gider[a-z]*|dayan[a-z]*)|"
        r"ne kadar (?:yeter[a-z]*|gider[a-z]*|dayan[a-z]*)"
    ),
    "danger": r"tehlike[a-z]*|risk[a-z]*|kritik[a-z]*|uyari[a-z]*|tukenmek uzere",
    "order": r"siparis[a-z]*|ikmal[a-z]*|yeniden al[a-z]*|kac (?:adet |tane )?almaliyim",
}

CATALOG_REQUEST = re.compile(
    r"\b(?:hangi|tum|butun|urunler[a-z]*)\b"
)
REQUEST_WORDS = re.compile(
    r"\b(?:bana|bize|lutfen|rica etsem|acaba|ver|versene|verir misin(?:iz)?|"
    r"verebilir misin(?:iz)?|gostersene|paylassana|soyle|soyler misin(?:iz)?|"
    r"gosterir misiniz|gosterebilir misiniz)\b"
)
GENERIC_REQUEST = re.compile(
    r"(?:lutfen )?(?:genel )?(?:"
    r"(?:stok|envanter)(?:lar(?:imiz)?| durum[a-z]*| liste[a-z]*| ozet[a-z]*)?|"
    r"stok tahmin[a-z]*|(?:stokta|depoda) ne var|"
    r"(?:gunluk )?talep(?: tahmin[a-z]*| ozet[a-z]*)?|(?:gunluk )?satis hizi(?:ni)?|"
    r"(?:tahmini )?tukenme tarih(?:i(?:ni)?|leri(?:ni)?)|siparis onerisi(?:ni)?(?: liste[a-z]*)?|"
    r"(?:tehlike|risk|kritik(?: stok)?) (?:liste[a-z]*|durum[a-z]*))"
    r"(?: (?:nedir|ne durumda|nasil|ne kadar|var mi|goster|listele|ozetle|paylas|"
    r"gosterir misin|listeleyebilir misin|gosterebilir misin|ozetler misin|paylasir misin))?(?: lutfen)?"
)
STOCK_FORECAST_REQUEST = re.compile(r"\bstok tahmin[a-z]*\b")
SKU_REFERENCE = re.compile(r"\bsku\s+[a-z0-9]+\b")
RISK_LABELS = {"Critical": "kritik", "Warning": "uyarı", "Safe": "güvenli"}
SUMMARY_LIMIT = 5


def normalize_text(value: str) -> str:
    folded = normalize("NFKD", value.casefold().replace("ı", "i"))
    folded = "".join(character for character in folded if not combining(character))
    return " ".join(re.findall(r"[^\W_]+", folded))


def topics_for(message: str) -> set[str]:
    topics = {topic for topic, pattern in TOPIC_PATTERNS.items() if re.search(rf"\b(?:{pattern})\b", message)}
    if STOCK_FORECAST_REQUEST.search(message):
        topics.update(("demand", "stockout"))
    return topics


def format_number(value: float) -> str:
    if 0 < value < 0.001:
        return "0,001'den az"
    return f"{value:.3f}".rstrip("0").rstrip(".").replace(".", ",")


def matches_product(message: str, entry: ProductForecast) -> bool:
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
        if forecast.recommended_order_qty == 0:
            demand = f"Günlük talep tahmini {format_number(forecast.estimated_daily_demand)} adet"
            if forecast.estimated_daily_demand == 0:
                demand += " (gözlem döneminde kayıtlı satış yok)"
            details.extend((
                f"{demand}. {product.lead_time_days} günlük tedarik süresi "
                f"ve 7 günlük güvenlik payının ({entry.order_target_days} gün) talebi, "
                f"yukarı yuvarlandığında {entry.order_target_qty} adetlik sipariş hedefi oluşturuyor",
                f"Mevcut {product.stock_qty} adet stok bu hedefi karşıladığı için ek sipariş önerilmiyor",
                f"{product.critical_stock} adetlik kritik stok eşiği risk uyarısında kullanılır "
                f"(mevcut risk: {RISK_LABELS[forecast.risk_level]})",
            ))
    return f"{product.product_name} — " + ". ".join(details) + "."


def answer_question(message: str, topics: set[str], forecasts: Sequence[ProductForecast]) -> str:
    if not topics:
        sku_reference = SKU_REFERENCE.match(message)
        reference = re.sub(r"^sku (?:kodu )?", "", message) if sku_reference else message
        products = [
            entry for entry in forecasts
            if reference in (normalize_text(entry.product.product_name), normalize_text(entry.product.sku))
        ]
        if products:
            return "\n".join(describe(entry, {"stock", "demand", "stockout"}) for entry in products)
        return PRODUCT_NOT_FOUND if sku_reference else SUPPORTED_TOPICS

    catalog_request = CATALOG_REQUEST.search(message)
    request = " ".join(REQUEST_WORDS.sub(" ", message).split())
    if not all(GENERIC_REQUEST.fullmatch(part.strip()) for part in re.split(r"\b(?:ve|ile)\b", request)):
        products = [entry for entry in forecasts if matches_product(message, entry)]
        if products:
            return "\n".join(describe(entry, topics) for entry in products)
        if SKU_REFERENCE.search(message):
            return PRODUCT_NOT_FOUND
        if not catalog_request:
            return PRODUCT_NOT_FOUND + " Genel bilgi için stok durumu, satış hızı veya tükenme tarihi yazabilirsiniz."

    if "order" in topics:
        candidates = danger_list(forecasts) if "danger" in topics else forecasts
        products = sorted(
            (entry for entry in candidates if entry.forecast.recommended_order_qty > 0),
            key=lambda entry: (-entry.forecast.recommended_order_qty, entry.product.product_id),
        )
        if not products:
            return "Şu anda sipariş önerilen ürün bulunmuyor."
        return "\n".join(describe(entry, topics) for entry in products)

    if "danger" in topics:
        products = danger_list(forecasts)
        if not products:
            return "Tehlike listesinde ürün bulunmuyor."
        critical = sum(entry.forecast.risk_level == "Critical" for entry in products)
        summary = f"Tehlike listesi: {critical} kritik, {len(products) - critical} uyarı düzeyinde ürün."
        return summarize(summary, products, topics)

    if not forecasts:
        return "Kayıtlı ürün bulunmuyor."

    if STOCK_FORECAST_REQUEST.search(message):
        products = sorted(
            (entry for entry in forecasts if entry.days_left is not None),
            key=lambda entry: entry.days_left or 0,
        )
        summary = f"Stok tahmini: {len(forecasts)} ürünün {len(products)} tanesi için tükenme tarihi hesaplandı."
        if not products:
            return f"{summary} Pozitif talep tahmini bulunmuyor."
        return summarize(summary, products, topics)

    if topics == {"stock"}:
        total = sum(entry.product.stock_qty for entry in forecasts)
        out_of_stock = sum(entry.product.stock_qty == 0 for entry in forecasts)
        return f"Genel stok durumu: {len(forecasts)} kayıtlı üründe toplam {total} adet stok var. {out_of_stock} ürün stokta yok."

    if topics == {"demand"}:
        total = sum(entry.forecast.estimated_daily_demand for entry in forecasts)
        if total == 0:
            return f"Genel satış hızı: {len(forecasts)} ürün için pozitif günlük talep tahmini bulunmuyor."
        return f"Genel satış hızı: {len(forecasts)} ürünün toplam tahmini günlük talebi {format_number(total)} adet."

    if "stockout" in topics:
        depleted = [entry for entry in forecasts if entry.product.stock_qty == 0]
        dated = sorted(
            (entry for entry in forecasts if entry.product.stock_qty > 0 and entry.days_left is not None),
            key=lambda entry: entry.days_left,
        )
        unknown = len(forecasts) - len(depleted) - len(dated)
        risks = danger_list(forecasts)
        critical = sum(entry.forecast.risk_level == "Critical" for entry in risks)
        summary = (
            f"Tahmini tükenme özeti: {len(depleted)} ürün stokta yok, {len(dated)} ürün için tarih hesaplandı, "
            f"{unknown} ürün için tarih belirlenemedi. {critical} kritik, {len(risks) - critical} uyarı düzeyinde ürün var."
        )
        return summarize(summary, depleted + dated, topics | {"danger"})

    return "\n".join(describe(entry, topics) for entry in forecasts)


def summarize(summary: str, products: Sequence[ProductForecast], topics: set[str]) -> str:
    lines = [summary]
    lines.extend(describe(entry, topics) for entry in products[:SUMMARY_LIMIT])
    if len(products) > SUMMARY_LIMIT:
        lines.append(f"İlk {SUMMARY_LIMIT} ürün gösteriliyor.")
    return "\n".join(lines)
