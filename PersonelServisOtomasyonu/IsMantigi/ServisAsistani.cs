using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace PersonelServisOtomasyonu
{
    public class ServisAsistani
    {
        private const int ListeSiniri = 5;

        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private static readonly string[] TurAnahtarlari =
            { "yakıt", "bakım", "kaza", "maaş", "ceza", "hakediş", "ekstra", "reklam" };

        private readonly SoruSiniflandirici _siniflandirici = new SoruSiniflandirici();
        private readonly IDepo<Personel> _personeller;
        private readonly IDepo<Arac> _araclar;
        private readonly IDepo<Gelir> _gelirler;
        private readonly IDepo<Gider> _giderler;
        private readonly IDepo<YoklamaKaydi> _yoklamalar;
        private readonly Dictionary<SoruKonusu, Func<string, string>> _cevaplayicilar;

        public ServisAsistani(IDepo<Personel> personeller, IDepo<Arac> araclar, IDepo<Gelir> gelirler,
            IDepo<Gider> giderler, IDepo<YoklamaKaydi> yoklamalar)
        {
            _personeller = personeller;
            _araclar = araclar;
            _gelirler = gelirler;
            _giderler = giderler;
            _yoklamalar = yoklamalar;
            _cevaplayicilar = new Dictionary<SoruKonusu, Func<string, string>>
            {
                [SoruKonusu.PersonelSayisi] = PersonelSayisi,
                [SoruKonusu.AracDolulugu] = AracDolulugu,
                [SoruKonusu.MahalleServisi] = MahalleServisi,
                [SoruKonusu.GiderToplami] = soru => FinansToplami(soru, _giderler.Listele(), "gider"),
                [SoruKonusu.GelirToplami] = soru => FinansToplami(soru, _gelirler.Listele(), "gelir"),
                [SoruKonusu.KarZarar] = KarZarar,
                [SoruKonusu.Devamsizlik] = Devamsizlik,
                [SoruKonusu.RotaOnerisi] = soru => new RotaOptimizasyonu(_araclar).RotalariAnalizEt(),
                [SoruKonusu.Bilinmiyor] = soru => "Bu soruyu anlayamadım. Personel, araç doluluğu, mahalle servisi, gelir-gider, devamsızlık ya da rota hakkında sorabilirsiniz."
            };
        }

        public string Cevapla(string soru, out SoruKonusu konu, out float guven)
        {
            konu = _siniflandirici.Siniflandir(soru, out guven);
            return _cevaplayicilar[konu](SoruSiniflandirici.Sadelestir(soru));
        }

        private string PersonelSayisi(string soru)
        {
            List<Personel> personeller = _personeller.Listele();
            return $"Sistemde {personeller.Count} personel kayıtlı, {personeller.Count(p => p.AracId != null)} personel bir servise atanmış.";
        }

        private string AracDolulugu(string soru)
        {
            IEnumerable<string> satirlar = _araclar.Listele()
                .OrderByDescending(arac => arac.DolulukOrani)
                .Select(arac => $"{arac.Plaka}: {arac.DoluKoltuk}/{arac.Kapasite} dolu, {arac.BosKoltuk} boş koltuk");
            return "Araçlar doludan boşa doğru:" + Environment.NewLine + string.Join(Environment.NewLine, satirlar);
        }

        private string MahalleServisi(string soru)
        {
            List<Arac> araclar = _araclar.Listele();
            string bolge = araclar.Select(arac => arac.GuzergahBolgesi).FirstOrDefault(ad => soru.Contains(ad.ToLower(Turkce)));
            if (bolge == null)
                return "Hangi mahalle? Servis olan bölgeler: " + string.Join(", ", araclar.Select(arac => arac.GuzergahBolgesi).Distinct());

            Arac uygun = new AkilliAtama(_araclar).EnUygunAraciBul(bolge);
            return uygun == null
                ? $"{bolge} bölgesindeki servislerin hepsi dolu."
                : $"{bolge} için en uygun servis {uygun.Plaka}, sürücü {uygun.SurucuAdi}, {uygun.BosKoltuk} boş koltuk var.";
        }

        private static string FinansToplami(string soru, IEnumerable<FinansHareketi> hareketler, string ad)
        {
            string donem = "Bugüne kadar";
            if (soru.Contains("bu ay"))
            {
                donem = "Bu ay";
                hareketler = hareketler.Where(h => h.Tarih.Year == DateTime.Today.Year && h.Tarih.Month == DateTime.Today.Month);
            }

            string tur = TurAnahtarlari.FirstOrDefault(soru.Contains);
            if (tur != null) hareketler = hareketler.Where(h => h.Tur.ToLower(Turkce).Contains(tur));

            return $"{donem} toplam {tur ?? ad} tutarı {hareketler.Sum(h => h.Tutar).ToString("C2", Turkce)}, {hareketler.Count()} kayıt.";
        }

        private string KarZarar(string soru)
        {
            decimal net = _gelirler.Listele().Cast<FinansHareketi>().Concat(_giderler.Listele()).Sum(hareket => hareket.KasaEtkisi);
            return $"Net durum {net.ToString("C2", Turkce)}, {(net >= 0 ? "kârdayız" : "zarardayız")}.";
        }

        private string Devamsizlik(string soru)
        {
            IEnumerable<YoklamaKaydi> gelmeyenler = _yoklamalar.Listele().Where(kayit => !kayit.Geldi);
            string baslik = "En çok devamsızlık yapanlar:";
            if (soru.Contains("bugün"))
            {
                baslik = "Bugün gelmeyenler:";
                gelmeyenler = gelmeyenler.Where(kayit => kayit.Tarih == DateTime.Today);
            }

            Dictionary<int, string> adlar = _personeller.Listele().ToDictionary(p => p.Id, p => p.AdSoyad);
            List<string> satirlar = gelmeyenler
                .GroupBy(kayit => kayit.PersonelId)
                .OrderByDescending(grup => grup.Count())
                .Take(ListeSiniri)
                .Select(grup => $"{adlar[grup.Key]}: {grup.Count()} gün")
                .ToList();

            return satirlar.Count == 0
                ? "Devamsızlık kaydı bulunmuyor."
                : baslik + Environment.NewLine + string.Join(Environment.NewLine, satirlar);
        }
    }
}
