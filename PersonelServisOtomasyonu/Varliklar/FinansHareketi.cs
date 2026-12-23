using System;
using System.ComponentModel;

namespace PersonelServisOtomasyonu
{
    public abstract class FinansHareketi : IVarlik
    {
        [Browsable(false)]
        public int Id { get; set; }

        public DateTime Tarih { get; set; }

        [DisplayName("Tür")]
        public string Tur { get; set; }

        public decimal Tutar { get; set; }

        [DisplayName("Açıklama")]
        public string Aciklama { get; set; }

        [Browsable(false)]
        public abstract decimal KasaEtkisi { get; }

        public virtual void Dogrula()
        {
            if (Tutar <= 0) throw new DogrulamaHatasi("Tutar sıfırdan büyük olmalıdır.");
            if (Tarih.Date > DateTime.Today) throw new DogrulamaHatasi("İleri tarihli kayıt girilemez.");
        }
    }
}
