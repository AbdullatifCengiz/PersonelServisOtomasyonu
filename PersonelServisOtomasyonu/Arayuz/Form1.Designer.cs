namespace PersonelServisOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnYoklama = new DevExpress.XtraBars.BarButtonItem();
            btnGuzergah = new DevExpress.XtraBars.BarButtonItem();
            btnHarita = new DevExpress.XtraBars.BarButtonItem();
            btnPersonelEkle = new DevExpress.XtraBars.BarButtonItem();
            btnPersonelListesi = new DevExpress.XtraBars.BarButtonItem();
            btnAracEkle = new DevExpress.XtraBars.BarButtonItem();
            btnAracListesi = new DevExpress.XtraBars.BarButtonItem();
            btnRaporGuzergah = new DevExpress.XtraBars.BarButtonItem();
            btnRaporMaliyet = new DevExpress.XtraBars.BarButtonItem();
            btnYonetimPaneli = new DevExpress.XtraBars.BarButtonItem();
            btnGiderYakit = new DevExpress.XtraBars.BarButtonItem();
            btnGiderBakim = new DevExpress.XtraBars.BarButtonItem();
            btnGiderKaza = new DevExpress.XtraBars.BarButtonItem();
            btnGiderCeza = new DevExpress.XtraBars.BarButtonItem();
            btnGiderMaas = new DevExpress.XtraBars.BarButtonItem();
            btnGiderDiger = new DevExpress.XtraBars.BarButtonItem();
            btnFabrikaAyarlari = new DevExpress.XtraBars.BarButtonItem();
            btnFabrikaListesi = new DevExpress.XtraBars.BarButtonItem();
            btnFabrikaEkle = new DevExpress.XtraBars.BarButtonItem();
            btnGelirHakedis = new DevExpress.XtraBars.BarButtonItem();
            btnGelirEkstra = new DevExpress.XtraBars.BarButtonItem();
            btnGelirReklam = new DevExpress.XtraBars.BarButtonItem();
            btnGelirDiger = new DevExpress.XtraBars.BarButtonItem();
            btnAsistan = new DevExpress.XtraBars.BarButtonItem();
            tabYonetim = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpOperasyon = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            tabKayitIslemleri = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpPersonelIslemleri = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpAracFilosu = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            tabRaporlar = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpCiktilar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            xtraTabbedMdiManager1 = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(components);
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)xtraTabbedMdiManager1).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.EmptyAreaImageOptions.ImagePadding = new System.Windows.Forms.Padding(35, 37, 35, 37);
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, btnYoklama, btnGuzergah, btnHarita, btnPersonelEkle, btnPersonelListesi, btnAracEkle, btnAracListesi, btnRaporGuzergah, btnRaporMaliyet, btnYonetimPaneli, btnGiderYakit, btnGiderBakim, btnGiderKaza, btnGiderCeza, btnGiderMaas, btnGiderDiger, btnFabrikaAyarlari, btnFabrikaListesi, btnFabrikaEkle, btnGelirHakedis, btnGelirEkstra, btnGelirReklam, btnGelirDiger, btnAsistan });
            ribbonControl1.Location = new System.Drawing.Point(0, 0);
            ribbonControl1.Margin = new System.Windows.Forms.Padding(4);
            ribbonControl1.MaxItemId = 25;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.OptionsMenuMinWidth = 385;
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { tabYonetim, tabKayitIslemleri, tabRaporlar, ribbonPage1 });
            ribbonControl1.Size = new System.Drawing.Size(884, 193);
            // 
            // btnYoklama
            // 
            btnYoklama.Caption = "Yoklama Al";
            btnYoklama.Id = 1;
            btnYoklama.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnYoklama.ImageOptions.Image");
            btnYoklama.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnYoklama.ImageOptions.LargeImage");
            btnYoklama.Name = "btnYoklama";
            btnYoklama.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYoklama.ItemClick += btnYoklama_ItemClick;
            // 
            // btnGuzergah
            // 
            btnGuzergah.Caption = "Güzergahı Optimize Et";
            btnGuzergah.Id = 2;
            btnGuzergah.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnGuzergah.ImageOptions.Image");
            btnGuzergah.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnGuzergah.ImageOptions.LargeImage");
            btnGuzergah.Name = "btnGuzergah";
            btnGuzergah.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGuzergah.ItemClick += btnGuzergahOptimize_ItemClick;
            // 
            // btnHarita
            // 
            btnHarita.Caption = "Canlı Harita";
            btnHarita.Id = 3;
            btnHarita.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnHarita.ImageOptions.Image");
            btnHarita.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnHarita.ImageOptions.LargeImage");
            btnHarita.Name = "btnHarita";
            btnHarita.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnHarita.ItemClick += btnHarita_ItemClick;
            // 
            // btnPersonelEkle
            // 
            btnPersonelEkle.Caption = "Yeni Personel";
            btnPersonelEkle.Id = 4;
            btnPersonelEkle.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnPersonelEkle.ImageOptions.Image");
            btnPersonelEkle.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnPersonelEkle.ImageOptions.LargeImage");
            btnPersonelEkle.Name = "btnPersonelEkle";
            btnPersonelEkle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPersonelEkle.ItemClick += btnPersonelEkle_ItemClick;
            // 
            // btnPersonelListesi
            // 
            btnPersonelListesi.Caption = "Personel Listesi";
            btnPersonelListesi.Id = 5;
            btnPersonelListesi.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnPersonelListesi.ImageOptions.Image");
            btnPersonelListesi.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnPersonelListesi.ImageOptions.LargeImage");
            btnPersonelListesi.Name = "btnPersonelListesi";
            btnPersonelListesi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPersonelListesi.ItemClick += btnPersonelListesi_ItemClick;
            // 
            // btnAracEkle
            // 
            btnAracEkle.Caption = "Yeni Araç";
            btnAracEkle.Id = 6;
            btnAracEkle.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnAracEkle.ImageOptions.Image");
            btnAracEkle.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnAracEkle.ImageOptions.LargeImage");
            btnAracEkle.Name = "btnAracEkle";
            btnAracEkle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAracEkle.ItemClick += btnAracEkle_ItemClick;
            // 
            // btnAracListesi
            // 
            btnAracListesi.Caption = "Araç Listesi";
            btnAracListesi.Id = 7;
            btnAracListesi.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnAracListesi.ImageOptions.Image");
            btnAracListesi.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnAracListesi.ImageOptions.LargeImage");
            btnAracListesi.Name = "btnAracListesi";
            btnAracListesi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAracListesi.ItemClick += btnAracListesi_ItemClick;
            // 
            // btnRaporGuzergah
            // 
            btnRaporGuzergah.Caption = "Güzergah Listesi (PDF)";
            btnRaporGuzergah.Id = 8;
            btnRaporGuzergah.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnRaporGuzergah.ImageOptions.Image");
            btnRaporGuzergah.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnRaporGuzergah.ImageOptions.LargeImage");
            btnRaporGuzergah.Name = "btnRaporGuzergah";
            btnRaporGuzergah.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRaporGuzergah.ItemClick += btnRaporGuzergah_ItemClick;
            // 
            // btnRaporMaliyet
            // 
            btnRaporMaliyet.Caption = "Maliyet Analizi";
            btnRaporMaliyet.Id = 9;
            btnRaporMaliyet.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnRaporMaliyet.ImageOptions.Image");
            btnRaporMaliyet.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnRaporMaliyet.ImageOptions.LargeImage");
            btnRaporMaliyet.Name = "btnRaporMaliyet";
            btnRaporMaliyet.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRaporMaliyet.ItemClick += btnRaporMaliyet_ItemClick;
            // 
            // btnYonetimPaneli
            // 
            btnYonetimPaneli.Caption = "ANA PANEL";
            btnYonetimPaneli.Id = 10;
            btnYonetimPaneli.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnYonetimPaneli.ImageOptions.Image");
            btnYonetimPaneli.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnYonetimPaneli.ImageOptions.LargeImage");
            btnYonetimPaneli.Name = "btnYonetimPaneli";
            btnYonetimPaneli.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYonetimPaneli.ItemClick += btnYonetimPaneli_ItemClick;
            // 
            // btnGiderYakit
            // 
            btnGiderYakit.Caption = "Yakıt Fişi Gir";
            btnGiderYakit.Id = 11;
            btnGiderYakit.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnGiderYakit.ImageOptions.Image");
            btnGiderYakit.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnGiderYakit.ImageOptions.LargeImage");
            btnGiderYakit.Name = "btnGiderYakit";
            btnGiderYakit.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGiderYakit.ItemClick += btnGiderYakit_ItemClick;
            // 
            // btnGiderBakim
            // 
            btnGiderBakim.Caption = "Servis & Bakım";
            btnGiderBakim.Id = 12;
            btnGiderBakim.ImageOptions.Image = (System.Drawing.Image)resources.GetObject("btnGiderBakim.ImageOptions.Image");
            btnGiderBakim.ImageOptions.LargeImage = (System.Drawing.Image)resources.GetObject("btnGiderBakim.ImageOptions.LargeImage");
            btnGiderBakim.Name = "btnGiderBakim";
            btnGiderBakim.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGiderBakim.ItemClick += btnGiderBakim_ItemClick;
            // 
            // btnGiderKaza
            // 
            btnGiderKaza.Caption = "Kaza Kaydı";
            btnGiderKaza.Id = 13;
            btnGiderKaza.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGiderKaza.ImageOptions.SvgImage");
            btnGiderKaza.Name = "btnGiderKaza";
            btnGiderKaza.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGiderKaza.ItemClick += btnGiderKaza_ItemClick;
            // 
            // btnGiderCeza
            // 
            btnGiderCeza.Caption = "Trafik Cezası";
            btnGiderCeza.Id = 14;
            btnGiderCeza.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGiderCeza.ImageOptions.SvgImage");
            btnGiderCeza.Name = "btnGiderCeza";
            btnGiderCeza.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGiderCeza.ItemClick += btnGiderCeza_ItemClick;
            // 
            // btnGiderMaas
            // 
            btnGiderMaas.Caption = "Şoför Maaşları";
            btnGiderMaas.Id = 15;
            btnGiderMaas.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGiderMaas.ImageOptions.SvgImage");
            btnGiderMaas.Name = "btnGiderMaas";
            btnGiderMaas.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGiderMaas.ItemClick += btnGiderMaas_ItemClick;
            // 
            // btnGiderDiger
            // 
            btnGiderDiger.Caption = "Diğer Giderler";
            btnGiderDiger.Id = 16;
            btnGiderDiger.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGiderDiger.ImageOptions.SvgImage");
            btnGiderDiger.Name = "btnGiderDiger";
            btnGiderDiger.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGiderDiger.ItemClick += btnGiderDiger_ItemClick;
            // 
            // btnFabrikaAyarlari
            // 
            btnFabrikaAyarlari.Caption = "Fabrika Konumu";
            btnFabrikaAyarlari.Id = 17;
            btnFabrikaAyarlari.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnFabrikaAyarlari.ImageOptions.SvgImage");
            btnFabrikaAyarlari.Name = "btnFabrikaAyarlari";
            btnFabrikaAyarlari.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnFabrikaListesi
            // 
            btnFabrikaListesi.Caption = "FABRİKA LİSTESİ";
            btnFabrikaListesi.Id = 18;
            btnFabrikaListesi.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnFabrikaListesi.ImageOptions.SvgImage");
            btnFabrikaListesi.Name = "btnFabrikaListesi";
            btnFabrikaListesi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnFabrikaListesi.ItemClick += btnFabrikaListesi_ItemClick;
            // 
            // btnFabrikaEkle
            // 
            btnFabrikaEkle.Caption = "YENİ FABRİKA EKLE";
            btnFabrikaEkle.Id = 19;
            btnFabrikaEkle.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnFabrikaEkle.ImageOptions.SvgImage");
            btnFabrikaEkle.Name = "btnFabrikaEkle";
            btnFabrikaEkle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnFabrikaEkle.ItemClick += btnFabrikaEkle_ItemClick;
            // 
            // btnGelirHakedis
            // 
            btnGelirHakedis.Caption = "SERVİS HAKEDİŞİ";
            btnGelirHakedis.Id = 20;
            btnGelirHakedis.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGelirHakedis.ImageOptions.SvgImage");
            btnGelirHakedis.Name = "btnGelirHakedis";
            btnGelirHakedis.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGelirHakedis.ItemClick += btnGelirHakedis_ItemClick;
            // 
            // btnGelirEkstra
            // 
            btnGelirEkstra.Caption = "EKSTRA SERVİS";
            btnGelirEkstra.Id = 21;
            btnGelirEkstra.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGelirEkstra.ImageOptions.SvgImage");
            btnGelirEkstra.Name = "btnGelirEkstra";
            btnGelirEkstra.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGelirEkstra.ItemClick += btnGelirEkstra_ItemClick;
            // 
            // btnGelirReklam
            // 
            btnGelirReklam.Caption = "ARAÇ REKLAMI";
            btnGelirReklam.Id = 22;
            btnGelirReklam.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGelirReklam.ImageOptions.SvgImage");
            btnGelirReklam.Name = "btnGelirReklam";
            btnGelirReklam.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGelirReklam.ItemClick += btnGelirReklam_ItemClick;
            // 
            // btnGelirDiger
            // 
            btnGelirDiger.Caption = "DİĞER GELİR";
            btnGelirDiger.Id = 23;
            btnGelirDiger.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnGelirDiger.ImageOptions.SvgImage");
            btnGelirDiger.Name = "btnGelirDiger";
            btnGelirDiger.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnGelirDiger.ItemClick += btnGelirDiger_ItemClick;
            // 
            // btnAsistan
            // 
            btnAsistan.Caption = "Yapay Zekâ Asistanı";
            btnAsistan.Id = 24;
            btnAsistan.Name = "btnAsistan";
            btnAsistan.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAsistan.ItemClick += btnAsistan_ItemClick;
            // 
            // tabYonetim
            // 
            tabYonetim.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpOperasyon });
            tabYonetim.Name = "tabYonetim";
            tabYonetim.Text = "YÖNETİM PANELİ";
            // 
            // grpOperasyon
            // 
            grpOperasyon.ItemLinks.Add(btnYonetimPaneli);
            grpOperasyon.ItemLinks.Add(btnYoklama);
            grpOperasyon.ItemLinks.Add(btnGuzergah);
            grpOperasyon.ItemLinks.Add(btnHarita);
            grpOperasyon.ItemLinks.Add(btnAsistan);
            grpOperasyon.Name = "grpOperasyon";
            grpOperasyon.Text = "Operasyon";
            // 
            // tabKayitIslemleri
            // 
            tabKayitIslemleri.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpPersonelIslemleri, grpAracFilosu, ribbonPageGroup2 });
            tabKayitIslemleri.Name = "tabKayitIslemleri";
            tabKayitIslemleri.Text = "KAYIT İŞLEMLERİ";
            // 
            // grpPersonelIslemleri
            // 
            grpPersonelIslemleri.ItemLinks.Add(btnPersonelEkle);
            grpPersonelIslemleri.ItemLinks.Add(btnPersonelListesi);
            grpPersonelIslemleri.Name = "grpPersonelIslemleri";
            grpPersonelIslemleri.Text = "Personel";
            // 
            // grpAracFilosu
            // 
            grpAracFilosu.ItemLinks.Add(btnAracEkle);
            grpAracFilosu.ItemLinks.Add(btnAracListesi);
            grpAracFilosu.Name = "grpAracFilosu";
            grpAracFilosu.Text = "Araç Filosu";
            // 
            // ribbonPageGroup2
            // 
            ribbonPageGroup2.ItemLinks.Add(btnFabrikaListesi);
            ribbonPageGroup2.ItemLinks.Add(btnFabrikaEkle);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = "FABRİKA YÖNETİMİ";
            // 
            // tabRaporlar
            // 
            tabRaporlar.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpCiktilar });
            tabRaporlar.Name = "tabRaporlar";
            tabRaporlar.Text = "RAPORLAR";
            // 
            // grpCiktilar
            // 
            grpCiktilar.ItemLinks.Add(btnRaporGuzergah);
            grpCiktilar.ItemLinks.Add(btnRaporMaliyet);
            grpCiktilar.Name = "grpCiktilar";
            grpCiktilar.Text = "Çıktılar";
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup3 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "MALİYET YÖNETİMİ";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnGiderYakit);
            ribbonPageGroup1.ItemLinks.Add(btnGiderBakim);
            ribbonPageGroup1.ItemLinks.Add(btnGiderKaza);
            ribbonPageGroup1.ItemLinks.Add(btnGiderCeza);
            ribbonPageGroup1.ItemLinks.Add(btnGiderMaas);
            ribbonPageGroup1.ItemLinks.Add(btnGiderDiger);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "Gider İşlemleri";
            // 
            // ribbonPageGroup3
            // 
            ribbonPageGroup3.ItemLinks.Add(btnGelirHakedis);
            ribbonPageGroup3.ItemLinks.Add(btnGelirEkstra);
            ribbonPageGroup3.ItemLinks.Add(btnGelirReklam);
            ribbonPageGroup3.ItemLinks.Add(btnGelirDiger);
            ribbonPageGroup3.Name = "ribbonPageGroup3";
            ribbonPageGroup3.Text = "GELİR YÖNETİMİ";
            // 
            // xtraTabbedMdiManager1
            // 
            xtraTabbedMdiManager1.MdiParent = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(884, 443);
            Controls.Add(ribbonControl1);
            IsMdiContainer = true;
            Margin = new System.Windows.Forms.Padding(4);
            Name = "Form1";
            Ribbon = ribbonControl1;
            Text = "Personel Servis Otomasyonu";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)xtraTabbedMdiManager1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage tabYonetim;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpOperasyon;
        private DevExpress.XtraBars.BarButtonItem btnYoklama;
        private DevExpress.XtraBars.BarButtonItem btnGuzergah;
        private DevExpress.XtraBars.BarButtonItem btnHarita;
        private DevExpress.XtraBars.Ribbon.RibbonPage tabKayitIslemleri;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpPersonelIslemleri;
        private DevExpress.XtraBars.Ribbon.RibbonPage tabRaporlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpCiktilar;
        private DevExpress.XtraBars.BarButtonItem btnPersonelEkle;
        private DevExpress.XtraBars.BarButtonItem btnPersonelListesi;
        private DevExpress.XtraBars.BarButtonItem btnAracEkle;
        private DevExpress.XtraBars.BarButtonItem btnAracListesi;
        private DevExpress.XtraBars.BarButtonItem btnRaporGuzergah;
        private DevExpress.XtraBars.BarButtonItem btnRaporMaliyet;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpAracFilosu;
        private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager xtraTabbedMdiManager1;
        private DevExpress.XtraBars.BarButtonItem btnYonetimPaneli;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem btnGiderYakit;
        private DevExpress.XtraBars.BarButtonItem btnGiderBakim;
        private DevExpress.XtraBars.BarButtonItem btnGiderKaza;
        private DevExpress.XtraBars.BarButtonItem btnGiderCeza;
        private DevExpress.XtraBars.BarButtonItem btnGiderMaas;
        private DevExpress.XtraBars.BarButtonItem btnGiderDiger;
        private DevExpress.XtraBars.BarButtonItem btnFabrikaAyarlari;
        private DevExpress.XtraBars.BarButtonItem btnFabrikaListesi;
        private DevExpress.XtraBars.BarButtonItem btnFabrikaEkle;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem btnGelirHakedis;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.BarButtonItem btnGelirEkstra;
        private DevExpress.XtraBars.BarButtonItem btnGelirReklam;
        private DevExpress.XtraBars.BarButtonItem btnGelirDiger;
        private DevExpress.XtraBars.BarButtonItem btnAsistan;
    }
}

