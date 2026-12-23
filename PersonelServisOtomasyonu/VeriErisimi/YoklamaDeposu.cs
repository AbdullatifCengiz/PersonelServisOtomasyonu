using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;

namespace PersonelServisOtomasyonu
{
    public class YoklamaDeposu : DepoTemeli<YoklamaKaydi>
    {
        protected override string TabloAdi => "Yoklama";

        protected override string CakismaKurali => "ON CONFLICT (PersonelId, Tarih) DO UPDATE SET Geldi = excluded.Geldi";

        protected override Dictionary<string, object> Degerler(YoklamaKaydi kayit) => new Dictionary<string, object>
        {
            ["PersonelId"] = kayit.PersonelId,
            ["Tarih"] = kayit.Tarih.ToString(TarihBicimi, CultureInfo.InvariantCulture),
            ["Geldi"] = kayit.Geldi ? 1 : 0
        };

        protected override YoklamaKaydi Oku(SQLiteDataReader okuyucu) => new YoklamaKaydi
        {
            Id = Convert.ToInt32(okuyucu["Id"]),
            PersonelId = Convert.ToInt32(okuyucu["PersonelId"]),
            Tarih = DateTime.ParseExact(okuyucu["Tarih"].ToString(), TarihBicimi, CultureInfo.InvariantCulture),
            Geldi = Convert.ToInt32(okuyucu["Geldi"]) == 1
        };
    }
}
