using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class GiderEkleForm : DevExpress.XtraEditors.XtraForm
    {
        // Gelen gider türünü (Yakıt, Bakım vb.) tutacak değişken
        private string _giderTuru;

        // Form açılırken dışarıdan tür istiyoruz
        public GiderEkleForm(string giderTuru)
        {
            InitializeComponent();
            _giderTuru = giderTuru;

            // Tasarımı Kodla Yapalım (Hatasız olsun)
            ArayuzuHazirla();
        }

        // Arayüz Elemanları
        ComboBoxEdit cmbPlaka;
        TextEdit txtTutar;
        DateEdit dateTarih;
        MemoEdit txtAciklama;

        void ArayuzuHazirla()
        {
            this.Text = _giderTuru.ToUpper() + " GİRİŞİ"; // Örn: YAKIT GİRİŞİ
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            int y = 20;

            // 1. Plaka Seçimi
            LabelControl lblPlaka = new LabelControl() { Text = "Araç Plakası:", Location = new Point(20, y) };
            this.Controls.Add(lblPlaka);

            cmbPlaka = new ComboBoxEdit();
            cmbPlaka.Location = new Point(20, y + 20);
            cmbPlaka.Size = new Size(340, 30);
            PlakalariDoldur(); // Veritabanından plakaları çek
            this.Controls.Add(cmbPlaka);

            y += 70;

            // 2. Tutar
            LabelControl lblTutar = new LabelControl() { Text = "Tutar (TL):", Location = new Point(20, y) };
            this.Controls.Add(lblTutar);

            txtTutar = new TextEdit();
            txtTutar.Location = new Point(20, y + 20);
            txtTutar.Size = new Size(340, 30);
            txtTutar.Properties.Mask.EditMask = "c2"; // Para birimi formatı
            txtTutar.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.Controls.Add(txtTutar);

            y += 70;

            // 3. Tarih
            LabelControl lblTarih = new LabelControl() { Text = "İşlem Tarihi:", Location = new Point(20, y) };
            this.Controls.Add(lblTarih);

            dateTarih = new DateEdit();
            dateTarih.Location = new Point(20, y + 20);
            dateTarih.Size = new Size(340, 30);
            dateTarih.DateTime = DateTime.Now; // Bugün seçili gelsin
            this.Controls.Add(dateTarih);

            y += 70;

            // 4. Açıklama
            LabelControl lblAciklama = new LabelControl() { Text = "Açıklama / Not:", Location = new Point(20, y) };
            this.Controls.Add(lblAciklama);

            txtAciklama = new MemoEdit();
            txtAciklama.Location = new Point(20, y + 20);
            txtAciklama.Size = new Size(340, 80);
            this.Controls.Add(txtAciklama);

            y += 100;

            // 5. Kaydet Butonu
            SimpleButton btnKaydet = new SimpleButton();
            btnKaydet.Text = "KAYDET";
            btnKaydet.Size = new Size(340, 45);
            btnKaydet.Location = new Point(20, y);
            btnKaydet.Appearance.BackColor = Color.SteelBlue;
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);
        }

        void PlakalariDoldur()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("SELECT Plaka FROM Araclar", baglanti))
                {
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            cmbPlaka.Properties.Items.Add(dr["Plaka"].ToString());
                        }
                    }
                }
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbPlaka.Text == "" || txtTutar.Text == "")
            {
                XtraMessageBox.Show("Lütfen plaka ve tutar giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = @"INSERT INTO Giderler (GiderTuru, AracPlaka, Tutar, Tarih, Aciklama) 
                                     VALUES (@p1, @p2, @p3, @p4, @p5)";

                    using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@p1", _giderTuru); // Yakıt, Bakım vb.
                        cmd.Parameters.AddWithValue("@p2", cmbPlaka.Text);
                        cmd.Parameters.AddWithValue("@p3", decimal.Parse(txtTutar.Text));
                        cmd.Parameters.AddWithValue("@p4", dateTarih.DateTime.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@p5", txtAciklama.Text);

                        cmd.ExecuteNonQuery();
                    }

                    XtraMessageBox.Show($"{_giderTuru} kaydı başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}