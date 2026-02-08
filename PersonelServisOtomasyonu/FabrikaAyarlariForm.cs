using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Text.RegularExpressions; // Regex için şart
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class FabrikaAyarlariForm : DevExpress.XtraEditors.XtraForm
    {
        public FabrikaAyarlariForm()
        {
            InitializeComponent();
            // Eski kontrollerle çakışmaması için temizleyip yeniden çiziyoruz
            this.Controls.Clear();
            ArayuzuHazirla();
            BilgileriGetir();
        }

        // Değişkenler
        TextEdit _txtAd, _txtEnlem, _txtBoylam, _txtLink;

        void ArayuzuHazirla()
        {
            this.Text = "FABRİKA KONUM AYARLARI";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            int y = 20;

            // 1. Fabrika Adı
            this.Controls.Add(new LabelControl() { Text = "Fabrika / Merkez Adı:", Location = new Point(20, y) });
            _txtAd = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(380, 30) };
            this.Controls.Add(_txtAd);

            y += 60;

            // --- YENİ EKLENEN KISIM: AKILLI KONUM BULUCU ---

            // 2. Link Yapıştırma Kutusu
            this.Controls.Add(new LabelControl() { Text = "📍 Google Maps Linki (URL) Yapıştır:", Location = new Point(20, y) });
            _txtLink = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(270, 30) };
            _txtLink.Properties.NullText = "Harita linkini buraya yapıştır...";
            this.Controls.Add(_txtLink);

            // "Çöz" Butonu
            SimpleButton btnCoz = new SimpleButton() { Text = "KONUMU ÇEK", Size = new Size(100, 30), Location = new Point(300, y + 20) };
            btnCoz.Appearance.BackColor = Color.Orange;
            btnCoz.Click += BtnCoz_Click;
            this.Controls.Add(btnCoz);

            y += 55;

            // Haritayı Aç Linki
            HyperlinkLabelControl linkHarita = new HyperlinkLabelControl();
            linkHarita.Text = "🌍 Tarayıcıda Google Haritaları Açmak İçin Tıklayın";
            linkHarita.Location = new Point(20, y);
            linkHarita.Appearance.Font = new Font("Tahoma", 9, FontStyle.Underline);
            linkHarita.Appearance.ForeColor = Color.Blue;
            linkHarita.Click += LinkHarita_Click;
            this.Controls.Add(linkHarita);

            y += 40;

            // 3. Enlem (Latitude) - Otomatik Dolacak
            this.Controls.Add(new LabelControl() { Text = "Enlem (Latitude):", Location = new Point(20, y) });
            _txtEnlem = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(380, 30) };
            _txtEnlem.Enabled = false; // Elle değiştirmeye kapalı
            this.Controls.Add(_txtEnlem);

            y += 60;

            // 4. Boylam (Longitude) - Otomatik Dolacak
            this.Controls.Add(new LabelControl() { Text = "Boylam (Longitude):", Location = new Point(20, y) });
            _txtBoylam = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(380, 30) };
            _txtBoylam.Enabled = false;
            this.Controls.Add(_txtBoylam);

            y += 80;

            // Kaydet
            SimpleButton btnKaydet = new SimpleButton() { Text = "KONUMU GÜNCELLE", Size = new Size(380, 45), Location = new Point(20, y) };
            btnKaydet.Appearance.BackColor = Color.FromArgb(0, 122, 204);
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);
        }

        // Haritayı Açma
        private void LinkHarita_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://www.google.com/maps/place/Elazığ", // Elazığ merkezli açılır
                UseShellExecute = true
            });
        }

        // Linkten Konum Çekme (Regex)
        private void BtnCoz_Click(object sender, EventArgs e)
        {
            string url = _txtLink.Text;

            if (string.IsNullOrEmpty(url))
            {
                XtraMessageBox.Show("Lütfen önce linki yapıştırın.", "Link Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string desen = @"@(-?\d+\.\d+),(-?\d+\.\d+)";
            Match eslesme = Regex.Match(url, desen);

            if (eslesme.Success)
            {
                _txtEnlem.Text = eslesme.Groups[1].Value;
                _txtBoylam.Text = eslesme.Groups[2].Value;
                XtraMessageBox.Show("✅ Fabrika konumu başarıyla çözüldü!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string desenYedek = @"search/(-?\d+\.\d+),(-?\d+\.\d+)";
                Match eslesmeYedek = Regex.Match(url, desenYedek);

                if (eslesmeYedek.Success)
                {
                    _txtEnlem.Text = eslesmeYedek.Groups[1].Value;
                    _txtBoylam.Text = eslesmeYedek.Groups[2].Value;
                    XtraMessageBox.Show("✅ Fabrika konumu başarıyla çözüldü!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    XtraMessageBox.Show("Linkte koordinat bulunamadı! Tarayıcıdaki uzun linki kopyaladığınızdan emin olun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void BilgileriGetir()
        {
            // Mevcut ayarı veritabanından çek
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                SQLiteCommand cmd = new SQLiteCommand("SELECT * FROM Fabrika WHERE Id = 1", baglanti);
                using (SQLiteDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        _txtAd.Text = dr["FabrikaAdi"].ToString();
                        _txtEnlem.Text = dr["Enlem"].ToString();
                        _txtBoylam.Text = dr["Boylam"].ToString();
                    }
                }
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_txtEnlem.Text))
            {
                XtraMessageBox.Show("Lütfen önce konumu çekin!", "Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                // ID=1 olan kaydı güncelliyoruz (Tek fabrika var varsayıyoruz)
                // Eğer kayıt yoksa önce oluşturup sonra güncelleyecek mantık veritabanı kurulumunda vardı.
                string sorgu = "UPDATE Fabrika SET FabrikaAdi=@p1, Enlem=@p2, Boylam=@p3 WHERE Id=1";
                using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@p1", _txtAd.Text);
                    cmd.Parameters.AddWithValue("@p2", _txtEnlem.Text);
                    cmd.Parameters.AddWithValue("@p3", _txtBoylam.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            XtraMessageBox.Show("Merkez Fabrika konumu güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}