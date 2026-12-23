using System.ComponentModel;

namespace PersonelServisOtomasyonu
{
    public class Personel : IVarlik
    {
        private string _ad = "";
        private string _soyad = "";

        [DisplayName("No")]
        public int Id { get; set; }

        public string Ad
        {
            get => _ad;
            set => _ad = (value ?? "").Trim();
        }

        public string Soyad
        {
            get => _soyad;
            set => _soyad = (value ?? "").Trim();
        }

        public string Departman { get; set; }
        public string Mahalle { get; set; }

        [Browsable(false)]
        public int? AracId { get; set; }

        [Browsable(false)]
        public int? FabrikaId { get; set; }

        [Browsable(false)]
        public Konum? EvKonumu { get; set; }

        [DisplayName("Servis Aracı")]
        public string AracPlaka { get; set; }

        [DisplayName("Çalıştığı Fabrika")]
        public string FabrikaAdi { get; set; }

        [Browsable(false)]
        public string AdSoyad => $"{Ad} {Soyad}";

        public void Dogrula()
        {
            if (Ad == "" || Soyad == "") throw new DogrulamaHatasi("Personelin adı ve soyadı boş bırakılamaz.");
            if (string.IsNullOrWhiteSpace(Mahalle)) throw new DogrulamaHatasi("Personelin oturduğu mahalleyi seçiniz.");
        }
    }
}
