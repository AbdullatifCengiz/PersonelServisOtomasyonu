using System;
using System.Drawing;
using System.Linq;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class PersonelEkleForm : XtraForm
    {
        private readonly PersonelDeposu _personeller = new PersonelDeposu();
        private readonly AracDeposu _araclar = new AracDeposu();
        private readonly Personel _personel;

        public PersonelEkleForm() : this(null) { }

        public PersonelEkleForm(Personel personel)
        {
            InitializeComponent();
            _personel = personel ?? new Personel();

            cmbDepartman.Properties.Items.AddRange(Tanimlar.Departmanlar);
            cmbMahalle.Properties.Items.AddRange(Tanimlar.Mahalleler);
            cmbFabrika.Properties.Items.AddRange(new FabrikaDeposu().Listele());
            cmbArac.Properties.Items.AddRange(_araclar.Listele().Where(arac => arac.BosKoltuk > 0 || arac.Id == _personel.AracId).ToList());

            if (personel != null) BilgileriDoldur();
            cmbMahalle.SelectedIndexChanged += cmbMahalle_SelectedIndexChanged;
        }

        private void BilgileriDoldur()
        {
            Text = "PERSONEL DÜZENLE";
            txtAd.Text = _personel.Ad;
            txtSoyad.Text = _personel.Soyad;
            cmbDepartman.Text = _personel.Departman;
            cmbMahalle.Text = _personel.Mahalle;
            txtKonum.Text = _personel.EvKonumu?.ToString();
            cmbFabrika.SelectedItem = cmbFabrika.Properties.Items.OfType<Fabrika>().FirstOrDefault(f => f.Id == _personel.FabrikaId);
            AracSec(_personel.AracId);
        }

        private void cmbMahalle_SelectedIndexChanged(object sender, EventArgs e)
        {
            Arac onerilen = new AkilliAtama(_araclar).EnUygunAraciBul(cmbMahalle.Text);
            AracSec(onerilen?.Id);
            lblOneri.Text = onerilen == null
                ? "Bu mahalleye giden boş servis bulunamadı."
                : $"Önerilen servis: {onerilen.Plaka} ({onerilen.BosKoltuk} boş koltuk)";
            lblOneri.Appearance.ForeColor = onerilen == null ? Color.IndianRed : Color.MediumSeaGreen;
        }

        private void AracSec(int? aracId) =>
            cmbArac.SelectedItem = cmbArac.Properties.Items.OfType<Arac>().FirstOrDefault(arac => arac.Id == aracId);

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (HataYonetimi.Dene(Kaydet)) Close();
        }

        private void Kaydet()
        {
            _personel.Ad = txtAd.Text;
            _personel.Soyad = txtSoyad.Text;
            _personel.Departman = cmbDepartman.Text;
            _personel.Mahalle = cmbMahalle.Text;
            _personel.EvKonumu = KonumuOku();
            _personel.FabrikaId = (cmbFabrika.SelectedItem as Fabrika)?.Id;
            _personel.AracId = (cmbArac.SelectedItem as Arac)?.Id;

            if (_personel.Id == 0) _personeller.Ekle(_personel);
            else _personeller.Guncelle(_personel);
        }

        private Konum? KonumuOku()
        {
            if (string.IsNullOrWhiteSpace(txtKonum.Text)) return null;
            if (Konum.Coz(txtKonum.Text, out Konum konum)) return konum;
            throw new DogrulamaHatasi("Ev konumu okunamadı. Google Haritalar linkini yapıştırınız.");
        }
    }
}
