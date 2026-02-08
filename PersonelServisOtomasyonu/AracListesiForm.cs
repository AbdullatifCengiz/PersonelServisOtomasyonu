using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace PersonelServisOtomasyonu
{
    public partial class AracListesiForm : DevExpress.XtraEditors.XtraForm
    {
        public AracListesiForm()
        {
            InitializeComponent();
            this.Controls.Clear(); // Temizlik
            ArayuzuHazirla();
            ListeyiGetir();
        }

        void ArayuzuHazirla()
        {
            PanelControl panel = new PanelControl();
            panel.Dock = DockStyle.Top;
            panel.Height = 50;
            panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.Controls.Add(panel);

            // YENİLE
            SimpleButton btnYenile = new SimpleButton();
            btnYenile.Text = "LİSTEYİ YENİLE";
            btnYenile.Size = new Size(120, 40);
            btnYenile.Location = new Point(5, 5);
            btnYenile.Click += (s, e) => ListeyiGetir();
            panel.Controls.Add(btnYenile);

            // SİL (Kırmızı Buton)
            SimpleButton btnSil = new SimpleButton();
            btnSil.Text = "SEÇİLİ ARACI SİL";
            btnSil.Size = new Size(140, 40);
            btnSil.Location = new Point(130, 5);
            btnSil.Appearance.BackColor = Color.IndianRed;
            btnSil.Appearance.ForeColor = Color.White;
            btnSil.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            btnSil.Click += BtnSil_Click;
            panel.Controls.Add(btnSil);

            // GRID (Designer çakışmasını önlemek için kodla oluşturuyoruz)
            gridControl1 = new GridControl();
            gridControl1.Dock = DockStyle.Fill;
            this.Controls.Add(gridControl1);
            gridControl1.BringToFront();

            gridView1 = new GridView();
            gridControl1.MainView = gridView1;
            gridView1.GridControl = gridControl1;
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            var seciliSatir = gridView1.GetFocusedDataRow();
            if (seciliSatir == null)
            {
                XtraMessageBox.Show("Silinecek aracı seçiniz.");
                return;
            }

            string plaka = seciliSatir["Plaka"].ToString();
            DialogResult onay = XtraMessageBox.Show($"{plaka} plakalı aracı silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "DELETE FROM Araclar WHERE Id = @p1";
                    using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@p1", seciliSatir["Id"].ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                ListeyiGetir();
            }
        }

        void ListeyiGetir()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "SELECT * FROM Araclar";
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