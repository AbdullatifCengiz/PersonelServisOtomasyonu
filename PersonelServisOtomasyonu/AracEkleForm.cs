using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SQLite;

namespace PersonelServisOtomasyonu
{
    public partial class AracEkleForm : DevExpress.XtraEditors.XtraForm
    {
        public AracEkleForm()
        {
            InitializeComponent();
            ModernTasarimiUygula(); // Form açılınca tasarımı giydir
        }

        private void ModernTasarimiUygula()
        {
            // 1. FORM AYARLARI
            this.Text = "YENİ ARAÇ TANIMLAMA";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Size = new Size(400, 600); // Biraz daha uzun
            this.StartPosition = FormStartPosition.CenterScreen;

            // 2. GRUP KUTUSU AYARLARI
            grpAracBilgileri.Dock = DockStyle.Fill;
            grpAracBilgileri.ShowCaption = false; // Başlığı gizle
            grpAracBilgileri.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            // --- TEMİZLİK (Eski Etiketleri Sil) ---
            for (int i = grpAracBilgileri.Controls.Count - 1; i >= 0; i--)
            {
                Control ctrl = grpAracBilgileri.Controls[i];
                if (ctrl is LabelControl) ctrl.Dispose();
            }

            // Kutuların içini temizle (İkon vb. varsa sil)
            Temizle(txtPlaka);
            Temizle(txtKapasite);
            Temizle(txtSurucu);
            Temizle(txtTelefon);
            Temizle(cmbBolge);

            // --- YENİ DÜZEN (KOORDİNATLAR) ---
            int sol = 40;
            int genislik = 300;
            int yukseklik = 35;
            int araBosluk = 75;
            int y = 40; // Başlangıç Yüksekliği

            // 1. PLAKA
            EkleEtiket("Araç Plakası:", sol, y);
            txtPlaka.Location = new Point(sol, y + 25);
            txtPlaka.Size = new Size(genislik, yukseklik);

            // 2. KAPASİTE
            EkleEtiket("Koltuk Kapasitesi:", sol, y + araBosluk);
            txtKapasite.Location = new Point(sol, y + araBosluk + 25);
            txtKapasite.Size = new Size(genislik, yukseklik);
            // Sadece sayı girilsin diye maskeleyelim (İsteğe bağlı)
            txtKapasite.Properties.Mask.EditMask = "d";
            txtKapasite.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;

            // 3. SÜRÜCÜ ADI
            EkleEtiket("Sürücü Adı Soyadı:", sol, y + (araBosluk * 2));
            txtSurucu.Location = new Point(sol, y + (araBosluk * 2) + 25);
            txtSurucu.Size = new Size(genislik, yukseklik);

            // 4. TELEFON
            EkleEtiket("Sürücü Telefon:", sol, y + (araBosluk * 3));
            txtTelefon.Location = new Point(sol, y + (araBosluk * 3) + 25);
            txtTelefon.Size = new Size(genislik, yukseklik);
            // Telefon maskesi (Görünüm: (5XX) XXX XX XX)
            txtTelefon.Properties.Mask.EditMask = "(999) 000-0000";
            txtTelefon.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Simple;

            // 5. BÖLGE (Güzergah)
            EkleEtiket("Hizmet Bölgesi (Mahalle):", sol, y + (araBosluk * 4));
            cmbBolge.Location = new Point(sol, y + (araBosluk * 4) + 25);
            cmbBolge.Size = new Size(genislik, yukseklik);
            // Mahaleleri kodla dolduralım (Kolaylık olsun)
            cmbBolge.Properties.Items.AddRange(new string[] { "Çaydaçıra", "Abdullahpaşa", "Doğukent", "Sürsürü", "Cumhuriyet", "Ataşehir" });

            // 6. KAYDET BUTONU
            btnKaydet.Dock = DockStyle.None;
            btnKaydet.Size = new Size(200, 50);
            // Ortala ve en alta koy
            btnKaydet.Location = new Point((this.ClientSize.Width - btnKaydet.Width) / 2, 480);

            btnKaydet.Text = "ARACI KAYDET";
            btnKaydet.Appearance.BackColor = Color.FromArgb(230, 126, 34); // Turuncu (Farklı olsun)
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnKaydet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            btnKaydet.Cursor = Cursors.Hand;

            // Olayı Bağla (Tasarım ekranında çift tıklamadıysan buradan bağlarız)
            btnKaydet.Click += new EventHandler(btnKaydet_Click);
        }

        // --- YARDIMCI METODLAR ---
        private void EkleEtiket(string metin, int x, int y)
        {
            LabelControl lbl = new LabelControl();
            lbl.Text = metin;
            lbl.Location = new Point(x, y);
            lbl.Appearance.Font = new Font("Segoe UI Semibold", 10);
            lbl.Appearance.ForeColor = Color.Gray;
            grpAracBilgileri.Controls.Add(lbl);
        }

        private void Temizle(TextEdit arac)
        {
            arac.Properties.NullValuePrompt = "";
            arac.Properties.ContextImageOptions.SvgImage = null;
            arac.Properties.ContextImage = null;
        }

        // --- KAYDETME İŞLEMİ ---
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPlaka.Text) || string.IsNullOrEmpty(txtKapasite.Text) || string.IsNullOrEmpty(cmbBolge.Text))
            {
                XtraMessageBox.Show("Lütfen Plaka, Kapasite ve Bölge alanlarını doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Araclar (Plaka, Kapasite, SurucuAdi, SurucuTelefon, GuzergahBolgesi, DoluKoltuk) VALUES (@p1, @p2, @p3, @p4, @p5, 0)";

                    using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@p1", txtPlaka.Text);
                        cmd.Parameters.AddWithValue("@p2", int.Parse(txtKapasite.Text)); // Sayıya çevir
                        cmd.Parameters.AddWithValue("@p3", txtSurucu.Text);
                        cmd.Parameters.AddWithValue("@p4", txtTelefon.Text);
                        cmd.Parameters.AddWithValue("@p5", cmbBolge.Text);

                        cmd.ExecuteNonQuery();
                    }

                    XtraMessageBox.Show("Yeni araç filoya eklendi! 🚌", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}