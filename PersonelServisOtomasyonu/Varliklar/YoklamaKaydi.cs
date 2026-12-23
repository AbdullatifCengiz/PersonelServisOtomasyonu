using System;

namespace PersonelServisOtomasyonu
{
    public class YoklamaKaydi : IVarlik
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public DateTime Tarih { get; set; }
        public bool Geldi { get; set; }

        public void Dogrula()
        {
            if (Tarih.Date > DateTime.Today) throw new DogrulamaHatasi("İleri tarihli yoklama girilemez.");
        }
    }
}
