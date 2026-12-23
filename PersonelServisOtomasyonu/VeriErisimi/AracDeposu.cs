using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace PersonelServisOtomasyonu
{
    public class AracDeposu : DepoTemeli<Arac>
    {
        protected override string TabloAdi => "Araclar";

        protected override string ListeSorgusu => @"
            SELECT A.*, (SELECT COUNT(*) FROM Personeller P WHERE P.AracId = A.Id) AS DoluKoltuk
            FROM Araclar A";

        protected override Dictionary<string, object> Degerler(Arac arac) => new Dictionary<string, object>
        {
            ["Plaka"] = arac.Plaka,
            ["Kapasite"] = arac.Kapasite,
            ["SurucuAdi"] = arac.SurucuAdi,
            ["SurucuTelefon"] = arac.SurucuTelefon,
            ["GuzergahBolgesi"] = arac.GuzergahBolgesi
        };

        protected override Arac Oku(SQLiteDataReader okuyucu) => new Arac
        {
            Id = Convert.ToInt32(okuyucu["Id"]),
            Plaka = okuyucu["Plaka"].ToString(),
            Kapasite = Convert.ToInt32(okuyucu["Kapasite"]),
            DoluKoltuk = Convert.ToInt32(okuyucu["DoluKoltuk"]),
            SurucuAdi = okuyucu["SurucuAdi"].ToString(),
            SurucuTelefon = okuyucu["SurucuTelefon"].ToString(),
            GuzergahBolgesi = okuyucu["GuzergahBolgesi"].ToString()
        };
    }
}
