using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace PersonelServisOtomasyonu
{
    public class PersonelDeposu : DepoTemeli<Personel>
    {
        protected override string TabloAdi => "Personeller";

        protected override string ListeSorgusu => @"
            SELECT P.*, A.Plaka, F.FabrikaAdi
            FROM Personeller P
            LEFT JOIN Araclar A ON A.Id = P.AracId
            LEFT JOIN Fabrika F ON F.Id = P.FabrikaId";

        public List<Personel> AracinPersoneli(int aracId) =>
            Sorgula(ListeSorgusu + " WHERE P.AracId = @AracId", new Dictionary<string, object> { ["AracId"] = aracId });

        protected override Dictionary<string, object> Degerler(Personel personel) => new Dictionary<string, object>
        {
            ["Ad"] = personel.Ad,
            ["Soyad"] = personel.Soyad,
            ["Departman"] = personel.Departman,
            ["Mahalle"] = personel.Mahalle,
            ["Enlem"] = personel.EvKonumu?.Enlem,
            ["Boylam"] = personel.EvKonumu?.Boylam,
            ["AracId"] = personel.AracId,
            ["FabrikaId"] = personel.FabrikaId
        };

        protected override Personel Oku(SQLiteDataReader okuyucu) => new Personel
        {
            Id = Convert.ToInt32(okuyucu["Id"]),
            Ad = okuyucu["Ad"].ToString(),
            Soyad = okuyucu["Soyad"].ToString(),
            Departman = okuyucu["Departman"].ToString(),
            Mahalle = okuyucu["Mahalle"].ToString(),
            EvKonumu = KonumOku(okuyucu),
            AracId = SayiOku(okuyucu["AracId"]),
            FabrikaId = SayiOku(okuyucu["FabrikaId"]),
            AracPlaka = okuyucu["Plaka"].ToString(),
            FabrikaAdi = okuyucu["FabrikaAdi"].ToString()
        };
    }
}
