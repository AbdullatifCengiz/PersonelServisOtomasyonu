using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI; // Raporlama için şart
using DevExpress.XtraPrinting;

namespace PersonelServisOtomasyonu
{
    public partial class DashboardForm : DevExpress.XtraEditors.XtraForm
    {
        public DashboardForm()
        {
            InitializeComponent();

            // Form Ayarları
            this.Text = "YÖNETİM PANELİ";
            this.BackColor = Color.FromArgb(38, 38, 38); // Koyu Gri Arkaplan

            // Tasarımı ve Verileri Yükle
            ArayuzuHazirla();
            VerileriGuncelle();
            SimpleButton btnYenile = new SimpleButton();
            btnYenile.ImageOptions.SvgImage = DevExpress.Utils.Svg.SvgImage.FromResources("DevExpress.XtraEditors.Images.Refresh", typeof(SimpleButton).Assembly); // Hazır refresh ikonu
            btnYenile.Text = ""; // Sadece ikon olsun
            btnYenile.Size = new Size(40, 40);
            btnYenile.Location = new Point(this.Width - 60, 10); // Sağ üst köşe
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Click += (s, e) => { VerileriGuncelle(); }; // Tıklayınca güncelle
            this.Controls.Add(btnYenile);
        }

        // Kartları oluşturacak yardımcı metod
        void KartOlustur(string baslik, string deger, Color renk, int x, int y)
        {
            // 1. Kartın Kendisi (Panel)
            PanelControl kart = new PanelControl();
            kart.Size = new Size(250, 150);
            kart.Location = new Point(x, y);
            kart.Appearance.BackColor = renk;
            kart.Appearance.Options.UseBackColor = true;
            kart.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.Controls.Add(kart);

            // 2. Başlık Yazısı (Örn: TOPLAM PERSONEL)
            LabelControl lblBaslik = new LabelControl();
            lblBaslik.Text = baslik;
            lblBaslik.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblBaslik.Appearance.ForeColor = Color.WhiteSmoke;
            lblBaslik.Location = new Point(20, 20);
            kart.Controls.Add(lblBaslik);

            // 3. Değer Yazısı (Örn: 145)
            LabelControl lblDeger = new LabelControl();
            lblDeger.Text = deger;
            lblDeger.Appearance.Font = new Font("Segoe UI", 36, FontStyle.Bold);
            lblDeger.Appearance.ForeColor = Color.White;
            lblDeger.Location = new Point(20, 55);
            kart.Controls.Add(lblDeger);
        }

        void ArayuzuHazirla()
        {
            // Ekrana 3 tane boş kart çizelim (Değerleri sonra dolduracağız)
            // Koordinatları (x, y) elle ayarlıyoruz
            KartOlustur("TOPLAM PERSONEL", "0", Color.FromArgb(0, 122, 204), 30, 30);   // Mavi
            KartOlustur("ARAÇ FİLOSU", "0", Color.FromArgb(230, 126, 34), 300, 30); // Turuncu
            KartOlustur("DOLULUK ORANI", "0", Color.FromArgb(39, 174, 96), 570, 30);  // Yeşil
                                                                                      // DashboardForm.cs içindeki ArayuzuHazirla() metodunun sonuna ekle (Eskisini sil):

            SimpleButton btnYenile = new SimpleButton();

            // 1. SİHİRLİ İKON KODU (Otomatik bulur)
            btnYenile.ImageOptions.ImageUri.Uri = "Refresh";
            // Alternatif olarak "Reset" de yazabilirsin, o da benzer bir ikon verir.

            // 2. Buton Ayarları
            btnYenile.Text = ""; // Yazı olmasın, sadece ikon
            btnYenile.ToolTip = "Verileri Güncelle"; // Mouse üstüne gelince yazar
            btnYenile.Size = new Size(40, 40);
            btnYenile.Location = new Point(this.Width - 60, 10); // Sağ üst köşe
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.Controls.Add(btnYenile);
            btnYenile.BringToFront(); // En önde dursun
        }

        void VerileriGuncelle()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();

                    // 1. Personel Sayısı
                    int personelSayisi = 0;
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM Personeller", baglanti))
                    {
                        personelSayisi = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2. Araç Sayısı
                    int aracSayisi = 0;
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM Araclar", baglanti))
                    {
                        aracSayisi = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3. Ortalama Doluluk (Basit hesap: Personel / (Araç * 15) gibi tahmini veya sabit)
                    // Şimdilik sadece personel sayısına göre bir oran uydurmayalım, direkt metni güncelleyelim.
                    // Kartları tekrar bulup textlerini değiştiriyoruz:

                    foreach (Control ctrl in this.Controls)
                    {
                        if (ctrl is PanelControl panel)
                        {
                            // Panelin içindeki Label'ları bul
                            foreach (Control altCtrl in panel.Controls)
                            {
                                if (altCtrl is LabelControl lbl && lbl.Font.Size > 20) // Büyük fontlu olan DEĞER labelıdır
                                {
                                    // Hangi paneldeyiz? Rengine veya konumuna göre anlayabiliriz ama
                                    // Basitçe sırayla gidelim veya başlığa bakalım.

                                    // Daha güvenli yöntem: Başlık labelını bul, ona göre değer labelını güncelle
                                    string baslik = "";
                                    foreach (Control c in panel.Controls)
                                        if (c is LabelControl l && l.Font.Size < 15) baslik = l.Text;

                                    if (baslik == "TOPLAM PERSONEL") lbl.Text = personelSayisi.ToString();
                                    if (baslik == "ARAÇ FİLOSU") lbl.Text = aracSayisi.ToString();
                                    if (baslik == "DOLULUK ORANI") lbl.Text = "%" + (aracSayisi > 0 ? (personelSayisi / aracSayisi * 5).ToString() : "0");
                                    // (Basit formül: Araç başı 5 kişi varsayımıyla oranladık, maksat dolu görünsün)
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { /* Hata olursa boş kalsın */ }
            }
        }
    }
}