using System;
using System.Collections.Generic;

namespace PersonelServisOtomasyonu
{
    public class OrnekVeri
    {
        private const int YoklamaGunSayisi = 10;

        private static readonly (string Ad, Konum Merkez, string Plaka, int Kapasite, string Surucu, int Yolcu)[] Bolgeler =
        {
            ("Çaydaçıra", new Konum(38.6605, 39.1550), "23 PS 101", 9, "Murat Aydın", 8),
            ("Abdullahpaşa", new Konum(38.6790, 39.1710), "23 PS 102", 9, "Hasan Çelik", 7),
            ("Doğukent", new Konum(38.6620, 39.2650), "23 PS 103", 16, "Kemal Arslan", 6),
            ("Sürsürü", new Konum(38.6680, 39.1980), "23 PS 104", 9, "Yusuf Koç", 5),
            ("Cumhuriyet", new Konum(38.6560, 39.1830), "23 PS 105", 16, "İbrahim Şahin", 2),
            ("Ataşehir", new Konum(38.6480, 39.1420), "23 PS 106", 9, "Osman Kurt", 0)
        };

        private static readonly string[] Adlar =
        {
            "Ayşe", "Mehmet", "Zeynep", "Ali", "Elif", "Mustafa", "Fatma", "Emre", "Merve", "Burak",
            "Hatice", "Serkan", "Selin", "Onur", "Büşra", "Kadir", "Derya", "Tolga", "Esra", "Volkan",
            "Gamze", "Ömer", "Sibel", "Cem", "Nur", "Furkan", "Ebru", "Hakan"
        };

        private static readonly string[] Soyadlar =
        {
            "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Öztürk", "Aydın", "Özdemir", "Arslan", "Doğan"
        };

        private readonly Random _rastgele = new Random(23);
        private int _kisiSayaci;

        public void Yukle()
        {
            var fabrikaDeposu = new FabrikaDeposu();
            var fabrikalar = new List<Fabrika>
            {
                new Fabrika { FabrikaAdi = "Merkez Fabrika", Konum = new Konum(38.6035, 39.2790) },
                new Fabrika { FabrikaAdi = "OSB Fabrikası", Konum = new Konum(38.5900, 39.3150) }
            };
            fabrikalar.ForEach(fabrikaDeposu.Ekle);

            var aracDeposu = new AracDeposu();
            foreach (var bolge in Bolgeler)
            {
                var arac = new Arac
                {
                    Plaka = bolge.Plaka,
                    Kapasite = bolge.Kapasite,
                    SurucuAdi = bolge.Surucu,
                    SurucuTelefon = $"(555) 000-00{bolge.Plaka.Substring(7)}",
                    GuzergahBolgesi = bolge.Ad
                };
                aracDeposu.Ekle(arac);
                YolculariEkle(arac, bolge.Merkez, bolge.Yolcu, fabrikalar);
                GiderleriEkle(arac);
            }
            GelirleriEkle();
        }

        private void YolculariEkle(Arac arac, Konum merkez, int adet, List<Fabrika> fabrikalar)
        {
            var personelDeposu = new PersonelDeposu();
            var yoklamaDeposu = new YoklamaDeposu();
            for (int i = 0; i < adet; i++)
            {
                int sira = _kisiSayaci++;
                var personel = new Personel
                {
                    Ad = Adlar[sira % Adlar.Length],
                    Soyad = Soyadlar[sira % Soyadlar.Length],
                    Departman = Tanimlar.Departmanlar[sira % Tanimlar.Departmanlar.Length],
                    Mahalle = arac.GuzergahBolgesi,
                    EvKonumu = new Konum(merkez.Enlem + Sapma(), merkez.Boylam + Sapma()),
                    AracId = arac.Id,
                    FabrikaId = fabrikalar[arac.Id % fabrikalar.Count].Id
                };
                personelDeposu.Ekle(personel);

                for (int gun = 1; gun <= YoklamaGunSayisi; gun++)
                    yoklamaDeposu.Ekle(new YoklamaKaydi
                    {
                        PersonelId = personel.Id,
                        Tarih = DateTime.Today.AddDays(-gun),
                        Geldi = _rastgele.Next(100) >= 12
                    });
            }
        }

        private void GiderleriEkle(Arac arac)
        {
            var giderDeposu = new GiderDeposu();
            void Ekle(string tur, int gunOnce, decimal tutar, string aciklama) => giderDeposu.Ekle(new Gider
            {
                Tur = tur, Tarih = DateTime.Today.AddDays(-gunOnce), Tutar = tutar, Aciklama = aciklama, AracId = arac.Id
            });

            Ekle("Yakıt", 3, _rastgele.Next(2500, 4500), "Haftalık yakıt");
            Ekle("Yakıt", 33, _rastgele.Next(2500, 4500), "Haftalık yakıt");
            Ekle("Şoför Maaşı", 20, 28000, arac.SurucuAdi);
            if (arac.Id % 2 == 0) Ekle("Bakım & Servis", 12, _rastgele.Next(3000, 9000), "Periyodik bakım");
            if (arac.Id % 3 == 0) Ekle("Trafik Cezası", 8, 1500, "Hız ihlali");
        }

        private static void GelirleriEkle()
        {
            var gelirDeposu = new GelirDeposu();
            void Ekle(string tur, int gunOnce, decimal tutar, string aciklama) => gelirDeposu.Ekle(new Gelir
            {
                Tur = tur, Tarih = DateTime.Today.AddDays(-gunOnce), Tutar = tutar, Aciklama = aciklama
            });

            Ekle("Servis Hakediş Faturası", 5, 165000, "Merkez Fabrika hakedişi");
            Ekle("Servis Hakediş Faturası", 35, 120000, "OSB Fabrikası hakedişi");
            Ekle("Ekstra Sefer Ücreti", 10, 7500, "Hafta sonu mesaisi");
            Ekle("Araç Reklam/Giydirme Geliri", 15, 12000, "Aylık araç giydirme");
        }

        private double Sapma() => (_rastgele.NextDouble() - 0.5) * 0.012;
    }
}
