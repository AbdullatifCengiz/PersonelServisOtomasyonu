using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;

namespace PersonelServisOtomasyonu
{
    public abstract class FinansDeposu<T> : DepoTemeli<T> where T : FinansHareketi, new()
    {
        protected override string ListeSorgusu => $"SELECT * FROM {TabloAdi} ORDER BY Tarih DESC";

        protected override Dictionary<string, object> Degerler(T hareket) => new Dictionary<string, object>
        {
            ["Tarih"] = hareket.Tarih.ToString(TarihBicimi, CultureInfo.InvariantCulture),
            ["Tur"] = hareket.Tur,
            ["Tutar"] = hareket.Tutar,
            ["Aciklama"] = hareket.Aciklama
        };

        protected override T Oku(SQLiteDataReader okuyucu) => new T
        {
            Id = Convert.ToInt32(okuyucu["Id"]),
            Tarih = DateTime.ParseExact(okuyucu["Tarih"].ToString(), TarihBicimi, CultureInfo.InvariantCulture),
            Tur = okuyucu["Tur"].ToString(),
            Tutar = Convert.ToDecimal(okuyucu["Tutar"], CultureInfo.InvariantCulture),
            Aciklama = okuyucu["Aciklama"].ToString()
        };
    }

    public class GelirDeposu : FinansDeposu<Gelir>
    {
        protected override string TabloAdi => "Gelirler";
    }

    public class GiderDeposu : FinansDeposu<Gider>
    {
        protected override string TabloAdi => "Giderler";

        protected override string ListeSorgusu => @"
            SELECT G.*, A.Plaka
            FROM Giderler G
            LEFT JOIN Araclar A ON A.Id = G.AracId
            ORDER BY G.Tarih DESC";

        protected override Dictionary<string, object> Degerler(Gider gider)
        {
            Dictionary<string, object> degerler = base.Degerler(gider);
            degerler["AracId"] = gider.AracId;
            return degerler;
        }

        protected override Gider Oku(SQLiteDataReader okuyucu)
        {
            Gider gider = base.Oku(okuyucu);
            gider.AracId = SayiOku(okuyucu["AracId"]);
            gider.AracPlaka = okuyucu["Plaka"].ToString();
            return gider;
        }
    }
}
