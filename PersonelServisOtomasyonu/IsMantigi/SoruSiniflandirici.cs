using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace PersonelServisOtomasyonu
{
    public enum SoruKonusu
    {
        Bilinmiyor,
        PersonelSayisi,
        AracDolulugu,
        MahalleServisi,
        GiderToplami,
        GelirToplami,
        KarZarar,
        Devamsizlik,
        RotaOnerisi
    }

    public class SoruSiniflandirici
    {
        private const float GuvenEsigi = 0.4f;

        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private static readonly Dictionary<SoruKonusu, string[]> EgitimCumleleri = new Dictionary<SoruKonusu, string[]>
        {
            [SoruKonusu.PersonelSayisi] = new[]
            {
                "kaç personel var", "toplam personel sayısı nedir", "kaç çalışanımız var", "kayıtlı kaç kişi var",
                "personel sayısını söyle", "sistemde kaç çalışan kayıtlı", "servis kullanan kaç kişi var",
                "çalışan sayımız kaç", "kaç yolcu taşıyoruz", "toplam kaç kişi kayıtlı"
            },
            [SoruKonusu.AracDolulugu] = new[]
            {
                "hangi araçta boş koltuk var", "araçların doluluk oranı nedir", "en dolu araç hangisi", "en boş servis hangisi",
                "boş koltuk sayısı kaç", "araçlar ne kadar dolu", "hangi servis dolu", "kaç aracımız var",
                "filodaki araçların kapasitesi", "serviste yer var mı", "boş yer kalan araçlar", "kaç koltuk boş"
            },
            [SoruKonusu.MahalleServisi] = new[]
            {
                "bu mahalleye hangi servis gidiyor", "mahalleden geçen araç hangisi", "mahalleye servis var mı",
                "bu bölgeye hangi araç bakıyor", "mahallede oturan personel hangi servise binsin", "mahallenin şoförü kim",
                "hangi araç bu mahalleden geçiyor", "mahalle için araç öner", "bu semte giden servis", "bölgeye uygun araç hangisi"
            },
            [SoruKonusu.GiderToplami] = new[]
            {
                "yakıta ne kadar harcadık", "toplam gider ne kadar", "bu ay ne kadar masraf yaptık", "bakım masrafı kaç lira",
                "giderlerimiz ne kadar", "ceza için ne kadar ödedik", "şoför maaşlarına ne kadar gitti", "harcamalar toplamı nedir",
                "kaza masrafı ne kadar", "bu ayki yakıt gideri", "ne kadar para harcadık", "yakıt masrafımız ne",
                "yakıta kaç para verdik", "bakıma kaç lira ödedik", "cezalara kaç para gitti"
            },
            [SoruKonusu.GelirToplami] = new[]
            {
                "ne kadar kazandık", "toplam gelir ne kadar", "bu ayki gelirimiz kaç lira", "hakedişten ne kadar aldık",
                "reklam gelirimiz ne kadar", "gelirler toplamı nedir", "kasaya ne kadar para girdi", "bu ay ne kadar tahsil ettik",
                "ekstra seferden kaç lira geldi", "kazancımız ne kadar"
            },
            [SoruKonusu.KarZarar] = new[]
            {
                "kârda mıyız zararda mıyız", "net durum nedir", "net kâr ne kadar", "zarar ediyor muyuz", "kâr ettik mi",
                "gelir gider farkı ne", "kasada ne kadar kaldı", "finansal durumumuz nasıl", "bilanço nasıl", "kâr zarar durumu"
            },
            [SoruKonusu.Devamsizlik] = new[]
            {
                "bugün kim gelmedi", "en çok devamsızlık yapan kim", "devamsızlık durumu nedir", "yoklamada kimler yok",
                "servise binmeyen personel kim", "kimler işe gelmedi", "en çok gelmeyen çalışan", "yoklama sonuçları nasıl",
                "devamsız personeli göster", "gelmeyenlerin listesi"
            },
            [SoruKonusu.RotaOnerisi] = new[]
            {
                "hangi seferi iptal edebiliriz", "hangi araçları birleştirelim", "yakıt tasarrufu için ne yapabiliriz",
                "rota analizi yap", "güzergahları analiz et", "seferleri optimize et", "gereksiz sefer var mı",
                "rota önerisi ver", "tasarruf önerin var mı", "servisleri nasıl daha verimli kullanırız"
            }
        };

        private readonly PredictionEngine<SoruOrnegi, SoruTahmini> _tahminci;

        public SoruSiniflandirici()
        {
            var ml = new MLContext(seed: 1);
            IEnumerable<SoruOrnegi> ornekler = EgitimCumleleri.SelectMany(
                konu => konu.Value.Select(cumle => new SoruOrnegi { Metin = Sadelestir(cumle), Konu = konu.Key.ToString() }));

            var egitimHatti = ml.Transforms.Conversion.MapValueToKey("Label", nameof(SoruOrnegi.Konu))
                .Append(ml.Transforms.Text.FeaturizeText("Features", nameof(SoruOrnegi.Metin)))
                .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            _tahminci = ml.Model.CreatePredictionEngine<SoruOrnegi, SoruTahmini>(
                egitimHatti.Fit(ml.Data.LoadFromEnumerable(ornekler)));
        }

        public static string Sadelestir(string metin) => (metin ?? "").ToLower(Turkce).Replace('â', 'a').Trim();

        public SoruKonusu Siniflandir(string soru, out float guven)
        {
            SoruTahmini tahmin = _tahminci.Predict(new SoruOrnegi { Metin = Sadelestir(soru), Konu = "" });
            guven = tahmin.Olasiliklar.Max();
            return guven < GuvenEsigi
                ? SoruKonusu.Bilinmiyor
                : (SoruKonusu)System.Enum.Parse(typeof(SoruKonusu), tahmin.Konu);
        }

        private class SoruOrnegi
        {
            public string Metin { get; set; }
            public string Konu { get; set; }
        }

        private class SoruTahmini
        {
            [ColumnName("PredictedLabel")]
            public string Konu { get; set; }

            [ColumnName("Score")]
            public float[] Olasiliklar { get; set; }
        }
    }
}
