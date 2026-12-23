using System.ComponentModel;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    [DesignerCategory("Code")]
    public class AracListesiForm : ListeFormu<Arac>
    {
        public AracListesiForm() : base("ARAÇ LİSTESİ", new AracDeposu()) { }

        protected override XtraForm DuzenlemeFormu(Arac secili) => new AracEkleForm(secili);

        protected override string SilmeSorusu(Arac secili) =>
            $"{secili.Plaka} plakalı araç silinecek, {secili.DoluKoltuk} yolcusu servissiz kalacak. Emin misiniz?";
    }
}
