using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class AracTakipForm : DevExpress.XtraEditors.XtraForm
    {
        DevExpress.XtraGrid.GridControl gridControl;
        DevExpress.XtraGrid.Views.Grid.GridView gridView;
        Timer simulasyonZamanlayici;
        Random rastgele = new Random();
        DataTable dtAraclar;

        public AracTakipForm()
        {
            InitializeComponent();
            this.Text = "UYDU BAĞLANTILI CANLI ARAÇ TAKİP SİSTEMİ (SİMÜLASYON)";
            this.Size = new Size(900, 600); // Ekranı biraz büyüttük
            this.StartPosition = FormStartPosition.CenterScreen;
            this.LookAndFeel.SkinName = "Office 2019 Black";

            ArayuzuHazirla();
            VerileriGetir();

            simulasyonZamanlayici = new Timer();
            simulasyonZamanlayici.Interval = 1000;
            simulasyonZamanlayici.Tick += SimulasyonZamanlayici_Tick;
            simulasyonZamanlayici.Start();
        }

        void ArayuzuHazirla()
        {
            // 1. ÜST PANEL (Sabit Başlık Alanı)
            PanelControl pnlUst = new PanelControl();
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 60;
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.BackColor = Color.FromArgb(30, 30, 30);
            this.Controls.Add(pnlUst);

            // Başlık Etiketi
            LabelControl lblBaslik = new LabelControl();
            lblBaslik.Text = "📡 CANLI GPS VERİ AKIŞI";
            lblBaslik.Appearance.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBaslik.Appearance.ForeColor = Color.LimeGreen;
            lblBaslik.Location = new Point(20, 15);
            pnlUst.Controls.Add(lblBaslik);

            // 2. GRİD KONTROL (Tablo)
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridControl.Dock = DockStyle.Fill; // Kalan alanı doldur

            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridControl.MainView = gridView;
            gridView.GridControl = gridControl;

            // Görsel Ayarlar
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.EnableAppearanceEvenRow = true;

            gridView.Appearance.Row.Font = new Font("Consolas", 11);
            gridView.Appearance.Row.BackColor = Color.FromArgb(40, 40, 40);
            gridView.Appearance.Row.ForeColor = Color.White;

            gridView.Appearance.HeaderPanel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            gridView.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            this.Controls.Add(gridControl);

            // --- DÜZELTME BURADA ---
            // Tabloyu "En Öne" getiriyoruz. WinForms mantığında bu, 
            // "Diğerleri yerleştikten sonra kalan boşluğa yerleş" demektir.
            gridControl.BringToFront();
        }

        void VerileriGetir()
        {
            dtAraclar = new DataTable();
            dtAraclar.Columns.Add("Plaka");
            dtAraclar.Columns.Add("Surucu");
            dtAraclar.Columns.Add("Hiz", typeof(int));
            dtAraclar.Columns.Add("Konum");
            dtAraclar.Columns.Add("Durum");
            dtAraclar.Columns.Add("SonGuncelleme");

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("SELECT Plaka, SurucuAdi FROM Araclar", baglanti))
                {
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dtAraclar.Rows.Add(dr["Plaka"], dr["SurucuAdi"], 0, "MERKEZ", "BEKLİYOR", DateTime.Now.ToLongTimeString());
                        }
                    }
                }
            }
            gridControl.DataSource = dtAraclar;

            // Sütun genişliklerini ayarla (Veri geldikten sonra)
            gridView.BestFitColumns();
        }

        private void SimulasyonZamanlayici_Tick(object sender, EventArgs e)
        {
            string[] mahalleler = { "Çaydaçıra", "Abdullahpaşa", "Ataşehir", "Doğukent", "Ulukent", "Merkez", "OSB Yolu", "Keban Yolu", "Havalimanı Yolu" };

            foreach (DataRow satir in dtAraclar.Rows)
            {
                if (rastgele.Next(1, 100) < 30)
                {
                    int yeniHiz = rastgele.Next(0, 110);
                    satir["Hiz"] = yeniHiz;

                    if (yeniHiz == 0)
                    {
                        satir["Durum"] = "🔴 DURUYOR";
                    }
                    else
                    {
                        satir["Durum"] = "🟢 HAREKETLİ";
                        satir["Konum"] = mahalleler[rastgele.Next(mahalleler.Length)] + " Mevkii";
                    }
                    satir["SonGuncelleme"] = DateTime.Now.ToLongTimeString();
                }
            }
            gridControl.RefreshDataSource();
        }
    }
}