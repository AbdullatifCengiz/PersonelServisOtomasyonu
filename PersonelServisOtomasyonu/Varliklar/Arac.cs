using System.ComponentModel;

namespace PersonelServisOtomasyonu
{
    public class Arac : IVarlik
    {
        private string _plaka = "";

        [DisplayName("No")]
        public int Id { get; set; }

        public string Plaka
        {
            get => _plaka;
            set => _plaka = (value ?? "").Trim().ToUpperInvariant();
        }

        public int Kapasite { get; set; }

        [DisplayName("Dolu Koltuk")]
        public int DoluKoltuk { get; set; }

        [DisplayName("Boş Koltuk")]
        public int BosKoltuk => Kapasite - DoluKoltuk;

        [DisplayName("Sürücü")]
        public string SurucuAdi { get; set; }

        [DisplayName("Telefon")]
        public string SurucuTelefon { get; set; }

        [DisplayName("Güzergâh Bölgesi")]
        public string GuzergahBolgesi { get; set; }

        [Browsable(false)]
        public double DolulukOrani => Kapasite == 0 ? 0 : (double)DoluKoltuk / Kapasite;

        public void Dogrula()
        {
            if (Plaka == "") throw new DogrulamaHatasi("Araç plakası boş bırakılamaz.");
            if (Kapasite < 1 || Kapasite > 60) throw new DogrulamaHatasi("Koltuk kapasitesi 1 ile 60 arasında olmalıdır.");
            if (Kapasite < DoluKoltuk) throw new DogrulamaHatasi($"Araçta {DoluKoltuk} yolcu kayıtlı, kapasite bundan küçük olamaz.");
            if (string.IsNullOrWhiteSpace(GuzergahBolgesi)) throw new DogrulamaHatasi("Aracın hizmet bölgesini seçiniz.");
        }

        public override string ToString() => Plaka;
    }
}
