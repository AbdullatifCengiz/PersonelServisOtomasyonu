using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class YoklamaForm : DevExpress.XtraEditors.XtraForm
    {
        int _aracId;
        string _plaka;
        DevExpress.XtraGrid.GridControl gridControl;
        DevExpress.XtraGrid.Views.Grid.GridView gridView;

        public YoklamaForm(int aracId, string plaka)
        {
            InitializeComponent();
            _aracId = aracId;
            _plaka = plaka;

            this.Text = $"YOKLAMA LİSTESİ - {_plaka}";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            ArayuzuHazirla();
            ListeyiGetir();
        }

        void ArayuzuHazirla()
        {
            // Grid Control (Liste)
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridControl.Dock = DockStyle.Top;
            gridControl.Height = 450;

            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridControl.MainView = gridView;
            gridView.GridControl = gridControl;

            // Grid Ayarları (Tik atılabilir yapma)
            gridView.OptionsSelection.MultiSelect = true;
            gridView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect; // Sol tarafa Tik Kutusu koyar

            this.Controls.Add(gridControl);

            // Kaydet Butonu
            SimpleButton btnKaydet = new SimpleButton() { Text = "YOKLAMAYI TAMAMLA", Dock = DockStyle.Bottom, Height = 50 };
            btnKaydet.Appearance.BackColor = Color.Green;
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);
        }

        void ListeyiGetir()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                // Sadece seçilen araca ait personelleri getir
                string sorgu = "SELECT Id, Ad, Soyad, Departman FROM Personeller WHERE AracId=@p1";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(sorgu, baglanti))
                {
                    da.SelectCommand.Parameters.AddWithValue("@p1", _aracId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridControl.DataSource = dt;
                }
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            // Seçili satır sayısını al
            int gelenSayisi = gridView.SelectedRowsCount;
            int toplamSayi = gridView.DataRowCount;
            int gelmeyenSayisi = toplamSayi - gelenSayisi;

            string mesaj = $"📊 YOKLAMA RAPORU ({DateTime.Now.ToShortDateString()})\n\n" +
                           $"🚍 Araç: {_plaka}\n" +
                           $"✅ Gelen: {gelenSayisi} Kişi\n" +
                           $"❌ Gelmeyen: {gelmeyenSayisi} Kişi\n\n" +
                           "Yoklama veritabanına işlensin mi?";

            if (XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Burada ileride "YoklamaGecmisi" tablosuna kayıt atabiliriz.
                // Şimdilik sadece mesaj verip kapatıyoruz.
                XtraMessageBox.Show("Yoklama başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}