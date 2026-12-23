using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace PersonelServisOtomasyonu
{
    public class FabrikaDeposu : DepoTemeli<Fabrika>
    {
        protected override string TabloAdi => "Fabrika";

        protected override Dictionary<string, object> Degerler(Fabrika fabrika) => new Dictionary<string, object>
        {
            ["FabrikaAdi"] = fabrika.FabrikaAdi,
            ["Enlem"] = fabrika.Konum?.Enlem,
            ["Boylam"] = fabrika.Konum?.Boylam
        };

        protected override Fabrika Oku(SQLiteDataReader okuyucu) => new Fabrika
        {
            Id = Convert.ToInt32(okuyucu["Id"]),
            FabrikaAdi = okuyucu["FabrikaAdi"].ToString(),
            Konum = KonumOku(okuyucu)
        };
    }
}
