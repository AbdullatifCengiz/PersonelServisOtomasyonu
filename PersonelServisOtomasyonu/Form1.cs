using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PersonelServisOtomasyonu
{
    public partial class Form1 : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Veritabanını kontrol et
            VeritabaniYoneticisi.VeritabaniKur();

            // Dashboard'ı aç
            DashboardForm frm = new DashboardForm();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnYonetimPaneli_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            foreach (Form cocukForm in this.MdiChildren)
            {
                if (cocukForm is DashboardForm)
                {
                    cocukForm.Activate();
                    return;
                }
            }
            DashboardForm frm = new DashboardForm();
            frm.MdiParent = this;
            frm.Show();
        }

        // --- İŞTE DÜZELTTİĞİMİZ KISIM BURASI (GERÇEK ROTA KODU ARTIK BURADA) ---
        private void btnGuzergahOptimize_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // 1. ÖNCE ARACI SEÇ
            AracSecimDialog dialog = new AracSecimDialog();
            if (dialog.ShowDialog() != DialogResult.OK) return; // Seçim yapmazsa çık

            int secilenAracId = dialog.SecilenAracId;

            // 2. FABRİKA KONUMU (Değişmedi)
            string fabrikaKonum = "";
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                // Id=1 şartını kaldırdık, ilk bulduğu fabrikayı alır.
                var cmd = new SQLiteCommand("SELECT Enlem, Boylam FROM Fabrika LIMIT 1", baglanti);
                var dr = cmd.ExecuteReader();
                if (dr.Read() && !string.IsNullOrEmpty(dr["Enlem"].ToString()))
                    fabrikaKonum = dr["Enlem"].ToString().Replace(",", ".") + "," + dr["Boylam"].ToString().Replace(",", ".");
            }

            if (string.IsNullOrEmpty(fabrikaKonum))
            {
                XtraMessageBox.Show("Fabrika konumu yok!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. PERSONELLERİ GETİR (SADECE SEÇİLEN ARACIN PERSONELİ!)
            System.Collections.Generic.List<string> duraklar = new System.Collections.Generic.List<string>();
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                // Sadece seçilen araca (AracId) ait personeller
                string sorgu = "SELECT Enlem, Boylam FROM Personeller WHERE AracId=@p1 AND Enlem != ''";
                using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@p1", secilenAracId); // Filtre
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                            duraklar.Add(dr["Enlem"].ToString().Replace(",", ".") + "," + dr["Boylam"].ToString().Replace(",", "."));
                    }
                }
            }

            if (duraklar.Count == 0)
            {
                XtraMessageBox.Show("Bu araca atanmış, konumu olan personel bulunamadı!", "Boş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. MAPS LİNKİ (Değişmedi)
            string url = "https://www.google.com/maps/dir/";
            int limit = duraklar.Count > 9 ? 9 : duraklar.Count;
            for (int i = 0; i < limit; i++) url += duraklar[i] + "/";
            url += fabrikaKonum;

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
        }

        private void btnPersonelEkle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PersonelEkleForm frm = new PersonelEkleForm();
            frm.ShowDialog();
        }

        private void btnPersonelListesi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PersonelListesiForm frm = new PersonelListesiForm();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnAracEkle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AracEkleForm frm = new AracEkleForm();
            frm.ShowDialog();
        }

        private void btnAracListesi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AracListesiForm frm = new AracListesiForm();
            frm.MdiParent = this;
            frm.Show();
        }

        private void btnHarita_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Eski tarayıcı kodu yerine artık kendi Takip Sistemimizi açıyoruz
            AracTakipForm takipForm = new AracTakipForm();
            takipForm.Show(); // ShowDialog değil Show yapıyoruz ki ana ekranla aynı anda açık kalsın
        }

        private void btnYoklama_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // 1. Önce Aracı Seç
            AracSecimDialog dialog = new AracSecimDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                // 2. Yoklama Listesi Formunu Aç
                YoklamaForm yoklama = new YoklamaForm(dialog.SecilenAracId, dialog.SecilenPlaka);
                yoklama.ShowDialog();
            }
        }

        // --- BU BUTON PDF RAPORU İÇİNDİ, HARİTA KODUNU BURADAN ALDIK ---
        private void btnRaporGuzergah_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // 1. Dosya Yolu (Masaüstü)
            string masaustuYolu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string dosyaAdi = "Servis_Arac_Listesi.pdf";
            string tamYol = System.IO.Path.Combine(masaustuYolu, dosyaAdi);

            try
            {
                // 2. Verileri Çek
                System.Data.DataTable dt = new System.Data.DataTable();
                using (System.Data.SQLite.SQLiteConnection baglanti = new System.Data.SQLite.SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
                {
                    baglanti.Open();
                    // Araçlar ve kapasitelerini çekelim
                    string sorgu = "SELECT Plaka, Kapasite, SurucuAdi, SurucuTelefon, GuzergahBolgesi FROM Araclar";
                    System.Data.SQLite.SQLiteDataAdapter da = new System.Data.SQLite.SQLiteDataAdapter(sorgu, baglanti);
                    da.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Listelenecek araç bulunamadı!", "Boş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. HAYALET TABLO (GridControl) OLUŞTUR
                // Ekranda görünmeyen geçici bir tablo oluşturup PDF motorunu tetikliyoruz
                DevExpress.XtraGrid.GridControl hayaletGrid = new DevExpress.XtraGrid.GridControl();
                DevExpress.XtraGrid.Views.Grid.GridView hayaletView = new DevExpress.XtraGrid.Views.Grid.GridView();

                hayaletGrid.MainView = hayaletView;
                hayaletView.GridControl = hayaletGrid;
                hayaletGrid.BindingContext = new System.Windows.Forms.BindingContext();

                // Veriyi Bağla
                hayaletGrid.DataSource = dt;
                hayaletGrid.ForceInitialize();
                hayaletView.PopulateColumns();

                // Görsellik Ayarları (PDF güzel çıksın diye)
                hayaletView.OptionsPrint.PrintHeader = true;
                hayaletView.OptionsView.ShowGroupPanel = false;
                hayaletView.BestFitColumns();

                // 4. PDF OLARAK DIŞA AKTAR
                hayaletView.ExportToPdf(tamYol);

                // 5. Dosyayı Otomatik Aç
                if (System.IO.File.Exists(tamYol))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show($"✅ PDF Oluşturuldu!\nKonum: {tamYol}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = tamYol,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("PDF oluşturulurken hata çıktı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRaporMaliyet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Artık mesaj kutusu yok! Profesyonel analiz ekranı var.
            MaliyetAnalizForm analizForm = new MaliyetAnalizForm();
            analizForm.Show(); // ShowDialog() yerine Show() kullandık ki ana ekrana dönüp bakabilsin
        }

        // --- DİĞER BUTONLAR AYNI ---
        private void btnGiderYakit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GiderEkleForm frm = new GiderEkleForm("Yakıt");
            frm.ShowDialog();
        }

        private void btnGiderBakim_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GiderEkleForm frm = new GiderEkleForm("Bakım & Servis");
            frm.ShowDialog();
        }

        private void btnGiderKaza_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GiderEkleForm frm = new GiderEkleForm("Kaza Hasarı");
            frm.ShowDialog();
        }

        private void btnGiderMaas_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GiderEkleForm frm = new GiderEkleForm("Şoför Maaşı");
            frm.ShowDialog();
        }

        private void btnGiderCeza_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GiderEkleForm frm = new GiderEkleForm("Trafik Cezası");
            frm.ShowDialog();
        }

        private void btnGiderDiger_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GiderEkleForm frm = new GiderEkleForm("Diğer Gider");
            frm.ShowDialog();
        }
        private void btnFabrikaListesi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FabrikaListesiForm frm = new FabrikaListesiForm();
            frm.ShowDialog();
        }
        private void btnFabrikaEkle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FabrikaEkleForm frm = new FabrikaEkleForm();
            frm.ShowDialog();
        }

        private void btnGelirHakedis_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Fabrikaya kestiğimiz fatura
            GelirEkleForm frm = new GelirEkleForm("Servis Hakediş Faturası");
            frm.ShowDialog();
        }

        private void btnGelirEkstra_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Ekstra işler
            GelirEkleForm frm = new GelirEkleForm("Ekstra Sefer Ücreti");
            frm.ShowDialog();
        }

        private void btnGelirReklam_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Pasif gelir :)
            GelirEkleForm frm = new GelirEkleForm("Araç Reklam/Giydirme Geliri");
            frm.ShowDialog();
        }

        private void btnGelirDiger_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GelirEkleForm frm = new GelirEkleForm("Diğer Gelir");
            frm.ShowDialog();
        }
    }
    // Bu bir 'Kalıp'tır. Her bir çalışanın kimlik kartı gibi düşün.
    public class Personel
    {
        public string AdSoyad { get; set; }      // Çalışanın Adı
        public string Bolge { get; set; }        // Oturduğu Yer
        public string HedefFabrika { get; set; } // Gideceği Sabit Fabrika (Rastgele olmasın diye buraya yazıyoruz)
        public bool IseGeliyorMu { get; set; }   // Checkbox'ta seçtin mi seçmedin mi?
    }
}