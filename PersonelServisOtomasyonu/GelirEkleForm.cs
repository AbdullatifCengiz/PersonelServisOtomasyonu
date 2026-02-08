using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class GelirEkleForm : DevExpress.XtraEditors.XtraForm
    {
        string _gelirTuru;
        TextEdit txtTutar, txtAciklama;
        DateEdit dateTarih;

        // Yapıcı metod: Form açılırken "Hangi Gelir Türü" olduğunu alıyoruz
        public GelirEkleForm(string gelirTuru)
        {
            InitializeComponent();
            _gelirTuru = gelirTuru;

            this.Text = $"GELİR GİRİŞİ: {_gelirTuru.ToUpper()}";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow; // Boyutlanamaz pencere

            ArayuzuHazirla();
        }

        void ArayuzuHazirla()
        {
            int y = 20;

            // 1. İkon ve Başlık (Yeşil Renkli)
            LabelControl lblBaslik = new LabelControl();
            lblBaslik.Text = "💰 " + _gelirTuru;
            lblBaslik.Appearance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblBaslik.Appearance.ForeColor = Color.SeaGreen; // Deniz Yeşili
            lblBaslik.Location = new Point(20, y);
            this.Controls.Add(lblBaslik);
            y += 50;

            // 2. Tarih Seçimi
            this.Controls.Add(new LabelControl() { Text = "Tarih:", Location = new Point(20, y) });
            dateTarih = new DateEdit() { Location = new Point(20, y + 20), Size = new Size(340, 30) };
            dateTarih.DateTime = DateTime.Now; // Bugünün tarihi otomatik gelsin
            this.Controls.Add(dateTarih);
            y += 60;

            // 3. Tutar Girişi
            this.Controls.Add(new LabelControl() { Text = "Tutar (TL):", Location = new Point(20, y) });
            txtTutar = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(340, 30) };
            // Sadece para girilebilsin diye maske ayarları
            txtTutar.Properties.Mask.EditMask = "c2";
            txtTutar.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.Controls.Add(txtTutar);
            y += 60;

            // 4. Açıklama
            this.Controls.Add(new LabelControl() { Text = "Açıklama / Fatura No:", Location = new Point(20, y) });
            txtAciklama = new TextEdit() { Location = new Point(20, y + 20), Size = new Size(340, 30) };
            this.Controls.Add(txtAciklama);
            y += 70;

            // 5. Kaydet Butonu
            SimpleButton btnKaydet = new SimpleButton() { Text = "GELİRİ KAYDET", Size = new Size(340, 45), Location = new Point(20, y) };
            btnKaydet.Appearance.BackColor = Color.SeaGreen; // Yeşil Buton
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTutar.Text))
            {
                XtraMessageBox.Show("Lütfen tutar giriniz!", "Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                // Veriyi Gelirler tablosuna ekle
                string sorgu = "INSERT INTO Gelirler (Tarih, GelirTuru, Tutar, Aciklama) VALUES (@p1, @p2, @p3, @p4)";
                using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@p1", dateTarih.DateTime.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p2", _gelirTuru);
                    // "₺" işaretini temizleyip sayıya çevir
                    cmd.Parameters.AddWithValue("@p3", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Trim()));
                    cmd.Parameters.AddWithValue("@p4", txtAciklama.Text);
                    cmd.ExecuteNonQuery();
                }
            }
            XtraMessageBox.Show("Gelir başarıyla kasaya işlendi! 🤑", "İşlem Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}