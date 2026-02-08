using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class PersonelListesiForm : DevExpress.XtraEditors.XtraForm
    {
        public PersonelListesiForm()
        {
            InitializeComponent();
            ArayuzuHazirla();
            ListeyiGetir();
        }

        void ArayuzuHazirla()
        {
            // Panel ve Butonlar
            PanelControl panel = new PanelControl();
            panel.Dock = DockStyle.Top;
            panel.Height = 50;
            panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.Controls.Add(panel);

            // 1. YENİLE BUTONU
            SimpleButton btnYenile = new SimpleButton();
            btnYenile.Text = "LİSTEYİ YENİLE";
            btnYenile.Size = new Size(120, 40);
            btnYenile.Location = new Point(5, 5);
            btnYenile.Click += (s, e) => ListeyiGetir();
            panel.Controls.Add(btnYenile);

            // 2. SİL BUTONU (YENİ!)
            SimpleButton btnSil = new SimpleButton();
            btnSil.Text = "SEÇİLİ OLANI SİL";
            btnSil.Size = new Size(140, 40);
            btnSil.Location = new Point(130, 5); // Yenile butonunun hemen sağına
            btnSil.Appearance.BackColor = Color.IndianRed; // Kırmızı renk
            btnSil.Appearance.ForeColor = Color.White;
            btnSil.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;

            btnSil.Click += BtnSil_Click; // Tıklama olayını bağla
            panel.Controls.Add(btnSil);

            // Grid Ayarları
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.BringToFront();
        }

        // --- SİLME İŞLEMİ ---
        private void BtnSil_Click(object sender, EventArgs e)
        {
            // Seçili satır var mı kontrol et
            var seciliSatir = gridView1.GetFocusedDataRow();
            if (seciliSatir == null)
            {
                XtraMessageBox.Show("Lütfen silinecek personeli seçiniz.");
                return;
            }

            // Onay iste
            string ad = seciliSatir["Ad"].ToString();
            DialogResult onay = XtraMessageBox.Show($"{ad} isimli personeli silmek istiyor musunuz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                // Veritabanından Sil
                string id = seciliSatir["Id"].ToString();
                VeritabanindanSil(id);
                ListeyiGetir(); // Listeyi güncelle
            }
        }

        void VeritabanindanSil(string id)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "DELETE FROM Personeller WHERE Id = @p1";
                    using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@p1", id);
                        cmd.ExecuteNonQuery();
                    }
                    XtraMessageBox.Show("Personel silindi.");
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Silinemedi: " + ex.Message);
                }
            }
        }

        void ListeyiGetir()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = @"SELECT p.Id, p.Ad, p.Soyad, p.Departman, p.Mahalle, p.AracId AS 'Atanan Arac No' FROM Personeller p";
                    SQLiteDataAdapter da = new SQLiteDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridControl1.DataSource = dt;

                    gridView1.OptionsView.ShowGroupPanel = false;
                    gridView1.OptionsBehavior.Editable = false;
                    gridView1.OptionsView.ColumnAutoWidth = true;
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
    }
}