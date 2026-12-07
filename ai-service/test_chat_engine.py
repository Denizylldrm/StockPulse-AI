import unittest
from datetime import date

from app.chat_engine import PRODUCT_NOT_FOUND, SUPPORTED_TOPICS, answer_question, normalize_text, topics_for
from app.data_provider import ObservationPeriod, ProductHistory
from app.forecaster import calculate_forecast


class ChatTests(unittest.TestCase):
    def setUp(self):
        period = ObservationPeriod(date(2026, 1, 1), date(2026, 1, 11))
        self.entries = [
            calculate_forecast(ProductHistory(1, "ABC-1", "Optik Mouse", 12, 2, 6, 20), period),
            calculate_forecast(ProductHistory(2, "ABC-2", "Klavye", 30, 2, 6, 0), period),
        ]

    def ask(self, text):
        message = normalize_text(text)
        return answer_question(message, topics_for(message), self.entries)

    def test_summaries(self):
        for question, expected in [
            ("stok durumunu verir misin?", "Genel stok durumu: 2 kayıtlı üründe toplam 42 adet"),
            ("bana stok durumunu versene", "Genel stok durumu"),
            ("stok tahmini versene bana", "Stok tahmini: 2 ürünün 1 tanesi"),
            ("stok tahmini", "Stok tahmini:"),
            ("tehlike listesi", "Tehlike listesi: 1 kritik, 0 uyarı"),
        ]:
            with self.subTest(question=question):
                self.assertTrue(self.ask(question).startswith(expected))

    def test_product_and_scope(self):
        for question in ("ABC-1", "Optik Mouse", "Bana ABC-1 stok tahmini versene"):
            answer = self.ask(question)
            self.assertIn("Optik Mouse", answer)
            self.assertNotIn("Klavye", answer)
        self.assertEqual(self.ask("SKU XYZ stok durumu"), PRODUCT_NOT_FOUND)
        self.assertEqual(self.ask("Satış raporu"), SUPPORTED_TOPICS)

    def test_sales_velocity_summary(self):
        for question in ("satış hızını verir misin", "satış hızı", "tüm ürünlerin günlük satış hızı"):
            with self.subTest(question=question):
                self.assertEqual(
                    self.ask(question),
                    "Genel satış hızı: 2 ürünün toplam tahmini günlük talebi 2 adet.",
                )

    def test_stockout_summary(self):
        period = ObservationPeriod(date(2026, 1, 1), date(2026, 1, 11))
        self.entries.append(calculate_forecast(ProductHistory(3, "ABC-3", "Ekran", 0, 2, 6, 0), period))
        for question in ("tahmini tükenme tarihini verir misin", "tükenme tarihi"):
            with self.subTest(question=question):
                answer = self.ask(question)
                self.assertIn("1 ürün stokta yok, 1 ürün için tarih hesaplandı, 1 ürün için tarih belirlenemedi", answer)
                self.assertIn("2 kritik, 0 uyarı", answer)
                self.assertIn("Stok bugün itibarıyla tükenmiş", answer)
                self.assertIn("17.01.2026", answer)

    def test_product_reference_uses_requested_topic(self):
        for question, expected in (
            ("Optik Mouse satış hızını verir misin", "Tahmini günlük talep 2 adet"),
            ("ABC-1 tahmini tükenme tarihini verir misin", "Tahmini tükenme tarihi 17.01.2026"),
        ):
            with self.subTest(question=question):
                answer = self.ask(question)
                self.assertTrue(answer.startswith("Optik Mouse"))
                self.assertIn(expected, answer)
                self.assertNotIn("Klavye", answer)
        self.assertTrue(self.ask("Bilinmeyen ürünün satış hızı").startswith(PRODUCT_NOT_FOUND))
        self.assertTrue(self.ask("Ürün numarası 1 satış hızı").startswith(PRODUCT_NOT_FOUND))

    def test_order_recommendations(self):
        for question in ("Sipariş önerisi", "Sipariş önerisini göster", "Hangi ürünlerden sipariş vermeliyim?"):
            with self.subTest(question=question):
                self.assertEqual(self.ask(question), "Optik Mouse — Önerilen sipariş 14 adet.")
        self.assertIn("Önerilen sipariş 0 adet", self.ask("Klavye sipariş önerisi"))

    def test_zero_order_explains_target_and_critical_threshold(self):
        period = ObservationPeriod(date(2026, 1, 1), date(2026, 1, 11))
        self.entries.extend([
            calculate_forecast(ProductHistory(3, "ABC-3", "Ekran", 26, 30, 6, 20), period),
            calculate_forecast(ProductHistory(4, "ABC-4", "Kulaklık", 0, 2, 6, 0), period),
        ])

        covered = self.ask("ABC-3 için kaç adet sipariş vermeliyim?")
        for detail in ("Önerilen sipariş 0 adet", "Günlük talep tahmini 2 adet", "7 günlük güvenlik payı",
                       "26 adetlik sipariş hedefi", "Mevcut 26 adet stok", "30 adetlik kritik stok eşiği",
                       "mevcut risk: kritik"):
            self.assertIn(detail, covered)

        no_demand = self.ask("Kulaklık sipariş önerisi")
        for detail in ("gözlem döneminde kayıtlı satış yok", "0 adetlik sipariş hedefi", "Mevcut 0 adet stok",
                       "mevcut risk: kritik"):
            self.assertIn(detail, no_demand)

        for question in ("Tüm ürünlerin günlük talebi ve sipariş önerisi", "Sipariş önerisi ve günlük talep"):
            combined = self.ask(question)
            self.assertIn("Optik Mouse", combined)
            self.assertIn("Tahmini günlük talep 2 adet", combined)
            self.assertNotIn("Önerilen sipariş 0 adet", combined)
