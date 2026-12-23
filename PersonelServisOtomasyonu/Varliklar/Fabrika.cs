using System.ComponentModel;

namespace PersonelServisOtomasyonu
{
    public class Fabrika : IVarlik
    {
        [DisplayName("No")]
        public int Id { get; set; }

        [DisplayName("Fabrika Adı")]
        public string FabrikaAdi { get; set; }

        [DisplayName("Konum")]
        public Konum? Konum { get; set; }

        public void Dogrula()
        {
            if (string.IsNullOrWhiteSpace(FabrikaAdi)) throw new DogrulamaHatasi("Fabrika adı boş bırakılamaz.");
            if (Konum == null) throw new DogrulamaHatasi("Fabrika konumunu harita linkinden alınız.");
        }

        public override string ToString() => FabrikaAdi;
    }
}
