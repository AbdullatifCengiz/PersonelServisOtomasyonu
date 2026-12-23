using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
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
            using (var simge = typeof(Form1).Assembly.GetManifestResourceStream("asistan.svg"))
                btnAsistan.ImageOptions.SvgImage = DevExpress.Utils.Svg.SvgImage.FromStream(simge);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HataYonetimi.Dene(OrnekVeriOner);
            SekmeAc<DashboardForm>();
        }

        private static void OrnekVeriOner()
        {
            if (new AracDeposu().Listele().Count > 0) return;
            if (XtraMessageBox.Show("Veritabanı boş. Örnek veriler yüklensin mi?", "İlk Açılış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                new OrnekVeri().Yukle();
        }

        private void SekmeAc<T>() where T : Form, new()
        {
            Form acik = MdiChildren.OfType<T>().FirstOrDefault();
            if (acik == null)
            {
                acik = new T { MdiParent = this };
                acik.Show();
            }
            acik.Activate();
        }

        private void PencereAc(XtraForm pencere)
        {
            using (pencere) pencere.ShowDialog(this);
            foreach (IYenilenebilir sekme in MdiChildren.OfType<IYenilenebilir>()) sekme.Yenile();
        }

        private bool AracSec(out Arac arac)
        {
            using (var secim = new AracSecimDialog())
            {
                arac = secim.ShowDialog(this) == DialogResult.OK ? secim.SecilenArac : null;
                return arac != null;
            }
        }

        private void btnYonetimPaneli_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => SekmeAc<DashboardForm>();

        private void btnAsistan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => SekmeAc<AsistanForm>();

        private void btnGuzergahOptimize_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (AracSec(out Arac arac)) HataYonetimi.Dene(() => RotayiHaritadaAc(arac));
        }

        private static void RotayiHaritadaAc(Arac arac)
        {
            List<Personel> yolcular = new PersonelDeposu().AracinPersoneli(arac.Id);
            Konum? fabrikaKonumu = new FabrikaDeposu().Listele().FirstOrDefault(f => yolcular.Any(y => y.FabrikaId == f.Id))?.Konum;
            if (fabrikaKonumu == null) throw new DogrulamaHatasi("Bu aracın yolcularına konumu belli bir fabrika atanmamış.");

            string baglanti = new RotaOptimizasyonu(new AracDeposu()).HaritaBaglantisi(yolcular, fabrikaKonumu.Value);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = baglanti, UseShellExecute = true });
        }

        private void btnPersonelEkle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => PencereAc(new PersonelEkleForm());

        private void btnPersonelListesi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => SekmeAc<PersonelListesiForm>();

        private void btnAracEkle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => PencereAc(new AracEkleForm());

        private void btnAracListesi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => SekmeAc<AracListesiForm>();

        private void btnHarita_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Eski tarayıcı kodu yerine artık kendi Takip Sistemimizi açıyoruz
            AracTakipForm takipForm = new AracTakipForm();
            takipForm.Show(); // ShowDialog değil Show yapıyoruz ki ana ekranla aynı anda açık kalsın
        }

        private void btnYoklama_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (AracSec(out Arac arac)) PencereAc(new YoklamaForm(arac));
        }

        private void btnRaporGuzergah_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) => HataYonetimi.Dene(() =>
        {
            List<Arac> araclar = new AracDeposu().Listele();
            if (araclar.Count == 0) throw new DogrulamaHatasi("Listelenecek araç bulunamadı.");

            using (var rapor = new TabloRaporu("Güzergâh ve Araç Listesi"))
            {
                rapor.TabloEkle("Araçlar",
                    new[] { "Plaka", "Bölge", "Sürücü", "Telefon", "Dolu / Kapasite" },
                    araclar.Select(arac => new[] { arac.Plaka, arac.GuzergahBolgesi, arac.SurucuAdi, arac.SurucuTelefon, $"{arac.DoluKoltuk} / {arac.Kapasite}" }));
                rapor.KaydetVeAc("Servis_Arac_Listesi.pdf");
            }
        });

        private void btnRaporMaliyet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Artık mesaj kutusu yok! Profesyonel analiz ekranı var.
            MaliyetAnalizForm analizForm = new MaliyetAnalizForm();
            analizForm.Show(); // ShowDialog() yerine Show() kullandık ki ana ekrana dönüp bakabilsin
        }

        // --- DİĞER BUTONLAR AYNI ---
        private void btnGiderYakit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new GiderEkleForm("Yakıt"));
        }

        private void btnGiderBakim_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new GiderEkleForm("Bakım & Servis"));
        }

        private void btnGiderKaza_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new GiderEkleForm("Kaza Hasarı"));
        }

        private void btnGiderMaas_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new GiderEkleForm("Şoför Maaşı"));
        }

        private void btnGiderCeza_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new GiderEkleForm("Trafik Cezası"));
        }

        private void btnGiderDiger_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new GiderEkleForm("Diğer Gider"));
        }
        private void btnFabrikaListesi_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new FabrikaListesiForm());
        }
        private void btnFabrikaEkle_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new FabrikaEkleForm());
        }

        private void btnGelirHakedis_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Fabrikaya kestiğimiz fatura
            PencereAc(new GelirEkleForm("Servis Hakediş Faturası"));
        }

        private void btnGelirEkstra_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Ekstra işler
            PencereAc(new GelirEkleForm("Ekstra Sefer Ücreti"));
        }

        private void btnGelirReklam_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Pasif gelir :)
            PencereAc(new GelirEkleForm("Araç Reklam/Giydirme Geliri"));
        }

        private void btnGelirDiger_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            PencereAc(new GelirEkleForm("Diğer Gelir"));
        }
    }
}
