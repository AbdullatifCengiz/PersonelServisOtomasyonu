using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;

namespace PersonelServisOtomasyonu
{
    public partial class MaliyetAnalizForm : DevExpress.XtraEditors.XtraForm
    {
        // Kontroller
        DevExpress.XtraGrid.GridControl gridGider, gridGelir;
        DevExpress.XtraGrid.Views.Grid.GridView viewGider, viewGelir;
        ChartControl chartGider, chartGelir;
        LabelControl lblOzetDurum;
        ContextMenuStrip sagTikMenu; // Sağ tık menüsü

        public MaliyetAnalizForm()
        {
            InitializeComponent();
            this.Text = "FİNANSAL YÖNETİM PANELİ (DASHBOARD)";
            this.Size = new Size(1300, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.LookAndFeel.SkinName = "Office 2019 Black";

            MenuOlustur(); // Sağ tık menüsünü hazırla
            ArayuzuHazirla();
            VerileriGetir();
        }

        // --- 1. SAĞ TIK MENÜSÜNÜ OLUŞTUR ---
        void MenuOlustur()
        {
            sagTikMenu = new ContextMenuStrip();
            ToolStripMenuItem silItem = new ToolStripMenuItem("Seçili Kaydı Sil ");
            silItem.Click += SilItem_Click; // Tıklanınca çalışacak metod
            sagTikMenu.Items.Add(silItem);
        }

        // --- 2. SİLME İŞLEMİ ---
        private void SilItem_Click(object sender, EventArgs e)
        {
            if (viewGider.IsFocusedView) KaydiSil(viewGider, new GiderDeposu());
            else KaydiSil(viewGelir, new GelirDeposu());
        }

        void KaydiSil<T>(DevExpress.XtraGrid.Views.Grid.GridView gorunum, IDepo<T> depo) where T : FinansHareketi
        {
            if (!(gorunum.GetFocusedRow() is T hareket)) return;
            if (XtraMessageBox.Show($"{hareket.Tur}, {hareket.Tutar:C2} kaydı silinecek.\nEmin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            HataYonetimi.Dene(() => depo.Sil(hareket.Id));
            VerileriGetir();
        }

        void ArayuzuHazirla()
        {
            SplitContainerControl anaSplit = new SplitContainerControl();
            anaSplit.Dock = DockStyle.Fill;
            anaSplit.SplitterPosition = 700;
            this.Controls.Add(anaSplit);

            // SOL PANEL (Tablolar)
            PanelControl pnlSolAlt = new PanelControl();
            pnlSolAlt.Dock = DockStyle.Bottom;
            pnlSolAlt.Height = 100;
            pnlSolAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            anaSplit.Panel1.Controls.Add(pnlSolAlt);

            SimpleButton btnPdf = new SimpleButton();
            btnPdf.Text = "PDF RAPOR AL";
            btnPdf.Appearance.BackColor = Color.Firebrick;
            btnPdf.Size = new Size(150, 50);
            btnPdf.Location = new Point(pnlSolAlt.Width - 160, 25);
            btnPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPdf.Click += BtnPdf_Click;
            pnlSolAlt.Controls.Add(btnPdf);

            lblOzetDurum = new LabelControl();
            lblOzetDurum.Text = "Hesaplanıyor...";
            lblOzetDurum.Appearance.Font = new Font("Consolas", 12, FontStyle.Bold);
            lblOzetDurum.Appearance.ForeColor = Color.White;
            lblOzetDurum.AutoSizeMode = LabelAutoSizeMode.None;
            lblOzetDurum.Dock = DockStyle.Left;
            lblOzetDurum.Width = 500;
            lblOzetDurum.Padding = new Padding(10, 0, 0, 0);
            lblOzetDurum.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            pnlSolAlt.Controls.Add(lblOzetDurum);

            SplitContainerControl solTabloSplit = new SplitContainerControl();
            solTabloSplit.Dock = DockStyle.Fill;
            solTabloSplit.Horizontal = false;
            solTabloSplit.SplitterPosition = anaSplit.Height / 2 - 50;
            anaSplit.Panel1.Controls.Add(solTabloSplit);
            solTabloSplit.BringToFront();

            // GİDER TABLOSU
            LabelControl lblGiderBaslik = BaslikOlustur("DETAYLI GİDER LİSTESİ (Sağ Tıkla Sil)", Color.OrangeRed);
            solTabloSplit.Panel1.Controls.Add(lblGiderBaslik);

            gridGider = GridOlustur(out viewGider);
            // SAĞ TIK MENÜSÜNÜ BAĞLA
            gridGider.ContextMenuStrip = sagTikMenu;
            solTabloSplit.Panel1.Controls.Add(gridGider);
            gridGider.BringToFront();

            // GELİR TABLOSU
            LabelControl lblGelirBaslik = BaslikOlustur("GELİR / TAHSİLAT LİSTESİ (Sağ Tıkla Sil)", Color.SeaGreen);
            solTabloSplit.Panel2.Controls.Add(lblGelirBaslik);

            gridGelir = GridOlustur(out viewGelir);
            // SAĞ TIK MENÜSÜNÜ BAĞLA
            gridGelir.ContextMenuStrip = sagTikMenu;
            solTabloSplit.Panel2.Controls.Add(gridGelir);
            gridGelir.BringToFront();

            // SAĞ PANEL (Grafikler)
            SplitContainerControl sagGrafikSplit = new SplitContainerControl();
            sagGrafikSplit.Dock = DockStyle.Fill;
            sagGrafikSplit.Horizontal = false;
            sagGrafikSplit.SplitterPosition = anaSplit.Height / 2;
            anaSplit.Panel2.Controls.Add(sagGrafikSplit);

            LabelControl lblGrafikGelir = BaslikOlustur("GELİR DAĞILIMI", Color.SeaGreen);
            sagGrafikSplit.Panel1.Controls.Add(lblGrafikGelir);
            chartGelir = GrafikOlustur();
            sagGrafikSplit.Panel1.Controls.Add(chartGelir);
            chartGelir.BringToFront();

            LabelControl lblGrafikGider = BaslikOlustur("GİDER DAĞILIMI", Color.OrangeRed);
            sagGrafikSplit.Panel2.Controls.Add(lblGrafikGider);
            chartGider = GrafikOlustur();
            sagGrafikSplit.Panel2.Controls.Add(chartGider);
            chartGider.BringToFront();
        }

        DevExpress.XtraGrid.GridControl GridOlustur(out DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            var grid = new DevExpress.XtraGrid.GridControl();
            grid.Dock = DockStyle.Fill;
            view = new DevExpress.XtraGrid.Views.Grid.GridView();
            grid.MainView = view;
            view.GridControl = grid;
            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            return grid;
        }

        ChartControl GrafikOlustur()
        {
            var chart = new ChartControl();
            chart.Dock = DockStyle.Fill;
            chart.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chart.AutoLayout = true;
            chart.Padding.All = 0;
            return chart;
        }

        LabelControl BaslikOlustur(string metin, Color renk)
        {
            var lbl = new LabelControl();
            lbl.Text = metin;
            lbl.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.Appearance.ForeColor = renk;
            lbl.Dock = DockStyle.Top;
            lbl.Padding = new Padding(10, 5, 0, 5);
            return lbl;
        }

        private void BtnPdf_Click(object sender, EventArgs e) => HataYonetimi.Dene(() =>
        {
            using (var rapor = new TabloRaporu("Maliyet Raporu"))
            {
                rapor.MetinEkle(lblOzetDurum.Text.Replace("\n", "   "), 10, DevExpress.Drawing.DXFontStyle.Bold);
                rapor.TabloEkle("Gelirler", new[] { "Tarih", "Tür", "Tutar", "Açıklama" }, new GelirDeposu().Listele().Select(RaporSatiri));
                rapor.TabloEkle("Giderler", new[] { "Tarih", "Tür", "Tutar", "Açıklama" }, new GiderDeposu().Listele().Select(RaporSatiri));
                rapor.KaydetVeAc($"Maliyet_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
            }
        });

        static string[] RaporSatiri(FinansHareketi hareket) =>
            new[] { hareket.Tarih.ToString("dd.MM.yyyy"), hareket.Tur, hareket.Tutar.ToString("C2"), hareket.Aciklama };

        void VerileriGetir()
        {
            List<Gider> giderler = new GiderDeposu().Listele();
            List<Gelir> gelirler = new GelirDeposu().Listele();

            gridGider.DataSource = giderler;
            gridGelir.DataSource = gelirler;
            foreach (var gorunum in new[] { viewGider, viewGelir })
            {
                gorunum.Columns["Tutar"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gorunum.Columns["Tutar"].DisplayFormat.FormatString = "n2";
            }
            viewGider.BestFitColumns();
            viewGelir.BestFitColumns();
            GrafikDoldur(chartGelir, gelirler, "Gelirler");
            GrafikDoldur(chartGider, giderler, "Giderler");

            decimal netKar = gelirler.Cast<FinansHareketi>().Concat(giderler).Sum(hareket => hareket.KasaEtkisi);
            lblOzetDurum.Text = $"TOPLAM GELİR: {gelirler.Sum(g => g.Tutar):C2}\nTOPLAM GİDER: {giderler.Sum(g => g.Tutar):C2}\nNET DURUM: {netKar:C2}";
            lblOzetDurum.Appearance.ForeColor = netKar >= 0 ? Color.LimeGreen : Color.OrangeRed;
        }

        void GrafikDoldur(ChartControl chart, IEnumerable<FinansHareketi> hareketler, string seriAdi)
        {
            chart.Series.Clear();
            var seri = new Series(seriAdi, ViewType.Doughnut);
            foreach (var grup in hareketler.GroupBy(hareket => hareket.Tur))
                seri.Points.Add(new SeriesPoint(grup.Key, (double)grup.Sum(hareket => hareket.Tutar)));
            seri.Label.TextPattern = "{VP:P0}";
            seri.LegendTextPattern = "{A}";
            chart.Series.Add(seri);
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
        }
    }
}
