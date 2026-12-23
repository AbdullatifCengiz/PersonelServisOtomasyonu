using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class FabrikaEkleForm : DevExpress.XtraEditors.XtraForm
    {
        private readonly Fabrika _fabrika;

        public FabrikaEkleForm() : this(null) { }

        public FabrikaEkleForm(Fabrika fabrika)
        {
            InitializeComponent();
            this.Controls.Clear();
            ArayuzuHazirla();
            _fabrika = fabrika ?? new Fabrika();
            if (fabrika != null)
            {
                Text = "FABRİKA DÜZENLE";
                _txtAd.Text = fabrika.FabrikaAdi;
                KonumuGoster(fabrika.Konum);
            }
        }

        private void KonumuGoster(Konum? konum)
        {
            _txtEnlem.Text = konum?.Enlem.ToString();
            _txtBoylam.Text = konum?.Boylam.ToString();
        }

        TextEdit _txtAd, _txtEnlem, _txtBoylam, _txtLink;

        void ArayuzuHazirla()
        {
            this.Text = "YENİ FABRİKA / ŞUBE EKLE";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            int y = 20;

            // 1. Fabrika Adı
            this.Controls.Add(new LabelControl() { Text = "Fabrika / Şube Adı:", Location = new Point(20, y) });
            _txtAd = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(380, 30) };
            this.Controls.Add(_txtAd);

            y += 60;

            // 2. Link Yapıştırma
            this.Controls.Add(new LabelControl() { Text = "Google Maps Linki:", Location = new Point(20, y) });
            _txtLink = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(270, 30) };
            _txtLink.Properties.NullText = "Harita linkini yapıştır...";
            this.Controls.Add(_txtLink);

            SimpleButton btnCoz = new SimpleButton() { Text = "ÇEK", Size = new Size(100, 30), Location = new Point(300, y + 20) };
            btnCoz.Appearance.BackColor = Color.Orange;
            btnCoz.Click += BtnCoz_Click;
            this.Controls.Add(btnCoz);

            y += 55;

            // Link
            HyperlinkLabelControl linkHarita = new HyperlinkLabelControl();
            linkHarita.Text = "Haritayı Açmak İçin Tıkla";
            linkHarita.Location = new Point(20, y);
            linkHarita.Click += (s, e) => { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = "https://www.google.com/maps/place/Elazığ", UseShellExecute = true }); };
            this.Controls.Add(linkHarita);

            y += 40;

            // 3. Enlem / Boylam
            this.Controls.Add(new LabelControl() { Text = "Enlem:", Location = new Point(20, y) });
            _txtEnlem = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(380, 30) };
            _txtEnlem.Enabled = false;
            this.Controls.Add(_txtEnlem);

            y += 60;

            this.Controls.Add(new LabelControl() { Text = "Boylam:", Location = new Point(20, y) });
            _txtBoylam = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(380, 30) };
            _txtBoylam.Enabled = false;
            this.Controls.Add(_txtBoylam);

            y += 80;

            // Kaydet
            SimpleButton btnKaydet = new SimpleButton() { Text = "FABRİKAYI KAYDET", Size = new Size(380, 45), Location = new Point(20, y) };
            btnKaydet.Appearance.BackColor = Color.Green;
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);
        }

        private void BtnCoz_Click(object sender, EventArgs e) => HataYonetimi.Dene(() =>
        {
            if (!Konum.Coz(_txtLink.Text, out Konum konum))
                throw new DogrulamaHatasi("Linkte koordinat bulunamadı. Tarayıcıdaki uzun linki kopyalayınız.");
            _fabrika.Konum = konum;
            KonumuGoster(konum);
        });

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (HataYonetimi.Dene(Kaydet)) Close();
        }

        private void Kaydet()
        {
            _fabrika.FabrikaAdi = _txtAd.Text;

            var depo = new FabrikaDeposu();
            if (_fabrika.Id == 0) depo.Ekle(_fabrika);
            else depo.Guncelle(_fabrika);
        }
    }
}
