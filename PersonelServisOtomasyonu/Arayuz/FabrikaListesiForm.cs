using System.ComponentModel;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    [DesignerCategory("Code")]
    public class FabrikaListesiForm : ListeFormu<Fabrika>
    {
        public FabrikaListesiForm() : base("FABRİKA LİSTESİ", new FabrikaDeposu()) { }

        protected override XtraForm DuzenlemeFormu(Fabrika secili) => new FabrikaEkleForm(secili);

        protected override string SilmeSorusu(Fabrika secili) => $"{secili.FabrikaAdi} silinecek. Emin misiniz?";
    }
}
