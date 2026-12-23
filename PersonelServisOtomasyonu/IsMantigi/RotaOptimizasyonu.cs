using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersonelServisOtomasyonu
{
    public class RotaOptimizasyonu
    {
        private const double AzDoluSiniri = 0.2;
        private const int HaritaDurakSiniri = 9;

        private readonly IDepo<Arac> _araclar;

        public RotaOptimizasyonu(IDepo<Arac> araclar)
        {
            _araclar = araclar;
        }

        public string RotalariAnalizEt()
        {
            var rapor = new StringBuilder();
            foreach (Arac arac in _araclar.Listele())
            {
                if (arac.DoluKoltuk == 0)
                    rapor.AppendLine($"{arac.Plaka} ({arac.GuzergahBolgesi}): Yolcusu yok, sefer iptal edilebilir.");
                else if (arac.DolulukOrani <= AzDoluSiniri)
                    rapor.AppendLine($"{arac.Plaka} ({arac.GuzergahBolgesi}): Sadece {arac.DoluKoltuk} yolcu var, başka araçla birleştirilebilir.");
                else
                    rapor.AppendLine($"{arac.Plaka} ({arac.GuzergahBolgesi}): {arac.DoluKoltuk}/{arac.Kapasite} yolcuyla sefere hazır.");
            }
            return rapor.ToString();
        }

        public List<Konum> DuraklariSirala(IEnumerable<Konum> duraklar, Konum fabrika)
        {
            var kalan = duraklar.OrderByDescending(durak => durak.UzaklikKm(fabrika)).ToList();
            var sirali = new List<Konum>();
            while (kalan.Count > 0)
            {
                Konum siradaki = sirali.Count == 0
                    ? kalan[0]
                    : kalan.OrderBy(durak => durak.UzaklikKm(sirali[sirali.Count - 1])).First();
                sirali.Add(siradaki);
                kalan.Remove(siradaki);
            }
            return sirali;
        }

        public string HaritaBaglantisi(IEnumerable<Personel> yolcular, Konum fabrika)
        {
            var duraklar = yolcular.Where(yolcu => yolcu.EvKonumu != null).Select(yolcu => yolcu.EvKonumu.Value).ToList();
            if (duraklar.Count == 0) throw new DogrulamaHatasi("Bu araçta konumu girilmiş personel yok.");
            if (duraklar.Count > HaritaDurakSiniri) throw new DogrulamaHatasi($"Google Haritalar en fazla {HaritaDurakSiniri} durak destekliyor, bu araçta {duraklar.Count} durak var.");

            return "https://www.google.com/maps/dir/" + string.Join("/", DuraklariSirala(duraklar, fabrika).Append(fabrika));
        }
    }
}
