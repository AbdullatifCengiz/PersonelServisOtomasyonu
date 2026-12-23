using System.ComponentModel;

namespace PersonelServisOtomasyonu
{
    public class Gider : FinansHareketi
    {
        [Browsable(false)]
        public int? AracId { get; set; }

        [DisplayName("Araç")]
        public string AracPlaka { get; set; }

        public override decimal KasaEtkisi => -Tutar;

        public override void Dogrula()
        {
            base.Dogrula();
            if (AracId == null) throw new DogrulamaHatasi("Giderin ait olduğu aracı seçiniz.");
        }
    }
}
