using System.ComponentModel;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    [DesignerCategory("Code")]
    public class PersonelListesiForm : ListeFormu<Personel>
    {
        public PersonelListesiForm() : base("PERSONEL LİSTESİ", new PersonelDeposu()) { }

        protected override XtraForm DuzenlemeFormu(Personel secili) => new PersonelEkleForm(secili);

        protected override string SilmeSorusu(Personel secili) =>
            $"{secili.AdSoyad} ve yoklama geçmişi silinecek. Emin misiniz?";
    }
}
