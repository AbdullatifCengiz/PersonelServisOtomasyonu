using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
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
            ToolStripMenuItem silItem = new ToolStripMenuItem("Seçili Kaydı Sil 🗑️");
            silItem.Click += SilItem_Click; // Tıklanınca çalışacak metod
            sagTikMenu.Items.Add(silItem);
        }

        // --- 2. SİLME İŞLEMİ ---
        private void SilItem_Click(object sender, EventArgs e)
        {
            // Hangi tabloya tıklandı? (Odaklanılan görünüm hangisi?)
            string tabloAdi = "";
            string id = "";
            DevExpress.XtraGrid.Views.Grid.GridView aktifView = null;

            if (viewGider.IsFocusedView)
            {
                aktifView = viewGider;
                tabloAdi = "Giderler";
            }
            else if (viewGelir.IsFocusedView)
            {
                aktifView = viewGelir;
                tabloAdi = "Gelirler";
            }

            // Eğer bir satır seçili değilse işlem yapma
            if (aktifView == null || aktifView.FocusedRowHandle < 0) return;

            // Seçilen satırın ID'sini al (Gizli sütun)
            id = aktifView.GetFocusedRowCellValue("Id").ToString();
            string aciklama = aktifView.GetFocusedRowCellValue("Aciklama").ToString();

            // Onay Sorusu
            if (XtraMessageBox.Show($"'{aciklama}' kaydı silinecek.\nEmin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
                {
                    baglanti.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand($"DELETE FROM {tabloAdi} WHERE Id=@p1", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@p1", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                // Listeyi Yenile
                VerileriGetir();
                XtraMessageBox.Show("Kayıt silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
            btnPdf.ImageOptions.SvgImage = DevExpress.Utils.Svg.SvgImage.FromResources("DevExpress.XtraEditors.Images.ExportToPdf", typeof(SimpleButton).Assembly);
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
            LabelControl lblGiderBaslik = BaslikOlustur("📉 DETAYLI GİDER LİSTESİ (Sağ Tıkla Sil)", Color.OrangeRed);
            solTabloSplit.Panel1.Controls.Add(lblGiderBaslik);

            gridGider = GridOlustur(out viewGider);
            // SAĞ TIK MENÜSÜNÜ BAĞLA
            gridGider.ContextMenuStrip = sagTikMenu;
            solTabloSplit.Panel1.Controls.Add(gridGider);
            gridGider.BringToFront();

            // GELİR TABLOSU
            LabelControl lblGelirBaslik = BaslikOlustur("📈 GELİR / TAHSİLAT LİSTESİ (Sağ Tıkla Sil)", Color.SeaGreen);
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

            LabelControl lblGrafikGelir = BaslikOlustur("💰 GELİR DAĞILIMI", Color.SeaGreen);
            sagGrafikSplit.Panel1.Controls.Add(lblGrafikGelir);
            chartGelir = GrafikOlustur();
            sagGrafikSplit.Panel1.Controls.Add(chartGelir);
            chartGelir.BringToFront();

            LabelControl lblGrafikGider = BaslikOlustur("💸 GİDER DAĞILIMI", Color.OrangeRed);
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

        private void BtnPdf_Click(object sender, EventArgs e)
        {
            try
            {
                string masaustu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string dosyaAdi = $"Maliyet_Dashboard_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
                string tamYol = System.IO.Path.Combine(masaustu, dosyaAdi);

                Bitmap ekranGoruntusu = new Bitmap(this.Width, this.Height);
                this.DrawToBitmap(ekranGoruntusu, new Rectangle(0, 0, this.Width, this.Height));

                DevExpress.XtraReports.UI.XtraReport rapor = new DevExpress.XtraReports.UI.XtraReport();
                rapor.Landscape = true;
                rapor.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
                rapor.Margins = new System.Drawing.Printing.Margins(10, 10, 10, 10);

                DevExpress.XtraReports.UI.DetailBand detayAlani = new DevExpress.XtraReports.UI.DetailBand();
                rapor.Bands.Add(detayAlani);

                DevExpress.XtraReports.UI.XRPictureBox resimKutusu = new DevExpress.XtraReports.UI.XRPictureBox();
                resimKutusu.ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource(ekranGoruntusu);
                resimKutusu.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
                resimKutusu.WidthF = rapor.PageWidth - rapor.Margins.Left - rapor.Margins.Right;
                resimKutusu.HeightF = rapor.PageHeight - rapor.Margins.Top - rapor.Margins.Bottom;
                detayAlani.Controls.Add(resimKutusu);

                rapor.ExportToPdf(tamYol);

                if (System.IO.File.Exists(tamYol))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show($"✅ Rapor Hazır: {dosyaAdi}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = tamYol, UseShellExecute = true });
                }
            }
            catch (Exception ex) { DevExpress.XtraEditors.XtraMessageBox.Show("Hata: " + ex.Message); }
        }

        void VerileriGetir()
        {
            decimal toplamGelir = 0;
            decimal toplamGider = 0;

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();

                // 1. GİDER LİSTESİ (ID Sütunu eklendi!)
                using (SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT Id, Tarih, GiderTuru, Tutar, Aciklama FROM Giderler ORDER BY Tarih DESC", baglanti))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridGider.DataSource = dt;
                    viewGider.BestFitColumns();
                    viewGider.Columns["Id"].Visible = false; // ID'yi kullanıcıdan gizle
                    foreach (DataRow row in dt.Rows) toplamGider += Convert.ToDecimal(row["Tutar"]);
                }

                // 2. GELİR LİSTESİ (ID Sütunu eklendi!)
                using (SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT Id, Tarih, GelirTuru, Tutar, Aciklama FROM Gelirler ORDER BY Tarih DESC", baglanti))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridGelir.DataSource = dt;
                    viewGelir.BestFitColumns();
                    viewGelir.Columns["Id"].Visible = false; // ID'yi kullanıcıdan gizle
                    foreach (DataRow row in dt.Rows) toplamGelir += Convert.ToDecimal(row["Tutar"]);
                }

                // 3. GRAFİKLER (Aynı kaldı)
                GrafikDoldur(baglanti, chartGelir, "SELECT GelirTuru, SUM(Tutar) as Toplam FROM Gelirler GROUP BY GelirTuru", "Gelirler");
                GrafikDoldur(baglanti, chartGider, "SELECT GiderTuru, SUM(Tutar) as Toplam FROM Giderler GROUP BY GiderTuru", "Giderler");
            }

            decimal netKar = toplamGelir - toplamGider;
            string ikon = netKar >= 0 ? "✅" : "🔻";
            lblOzetDurum.Text = $"TOPLAM GELİR: {toplamGelir:C2}\nTOPLAM GİDER: {toplamGider:C2}\n----------------------------------\n{ikon} NET DURUM: {netKar:C2}";
            lblOzetDurum.Appearance.ForeColor = netKar >= 0 ? Color.LimeGreen : Color.OrangeRed;
        }

        void GrafikDoldur(SQLiteConnection baglanti, ChartControl chart, string sorgu, string seriAdi)
        {
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(sorgu, baglanti))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                chart.Series.Clear();
                Series seri = new Series(seriAdi, ViewType.Pie3D);
                foreach (DataRow row in dt.Rows) seri.Points.Add(new SeriesPoint(row[0].ToString(), Convert.ToDouble(row[1])));
                seri.Label.TextPattern = "{A} ({VP:P0})";
                ((Pie3DSeriesLabel)seri.Label).Position = PieSeriesLabelPosition.TwoColumns;
                chart.Series.Add(seri);
                if (chart.Diagram is SimpleDiagram3D diyagram) { diyagram.RotationType = RotationType.UseAngles; diyagram.RotationOrder = RotationOrder.XYZ; diyagram.ZoomPercent = 100; }
                chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
                chart.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
                chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            }
        }
    }
}