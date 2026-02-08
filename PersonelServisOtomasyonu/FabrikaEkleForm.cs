using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class FabrikaEkleForm : DevExpress.XtraEditors.XtraForm
    {
        public FabrikaEkleForm()
        {
            InitializeComponent();
            this.Controls.Clear();
            ArayuzuHazirla();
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
            this.Controls.Add(new LabelControl() { Text = "📍 Google Maps Linki:", Location = new Point(20, y) });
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
            linkHarita.Text = "🌍 Haritayı Açmak İçin Tıkla";
            linkHarita.Location = new Point(20, y);
            linkHarita.Click += (s, e) => { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = "https://www.google.com/maps/place/Elazığ", UseShellExecute = true }); };
            this.Controls.Add(linkHarita);

            y += 40;

            // 3. Enlem / Boylam
            this.Controls.Add(new LabelControl() { Text = "Enlem (Auto):", Location = new Point(20, y) });
            _txtEnlem = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(380, 30) };
            _txtEnlem.Enabled = false;
            this.Controls.Add(_txtEnlem);

            y += 60;

            this.Controls.Add(new LabelControl() { Text = "Boylam (Auto):", Location = new Point(20, y) });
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

        private void BtnCoz_Click(object sender, EventArgs e)
        {
            string url = _txtLink.Text;
            string desen = @"@(-?\d+\.\d+),(-?\d+\.\d+)";
            Match eslesme = Regex.Match(url, desen);

            if (eslesme.Success)
            {
                _txtEnlem.Text = eslesme.Groups[1].Value;
                _txtBoylam.Text = eslesme.Groups[2].Value;
                XtraMessageBox.Show("Konum alındı!", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else XtraMessageBox.Show("Linkte koordinat bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_txtAd.Text) || string.IsNullOrEmpty(_txtEnlem.Text))
            {
                XtraMessageBox.Show("Lütfen ad ve konum giriniz!", "Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                // INSERT işlemi yapıyoruz (Yeni kayıt)
                string sorgu = "INSERT INTO Fabrika (FabrikaAdi, Enlem, Boylam) VALUES (@p1, @p2, @p3)";
                using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@p1", _txtAd.Text);
                    cmd.Parameters.AddWithValue("@p2", _txtEnlem.Text);
                    cmd.Parameters.AddWithValue("@p3", _txtBoylam.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            XtraMessageBox.Show("Yeni Fabrika Eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}