using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class FabrikaListesiForm : DevExpress.XtraEditors.XtraForm
    {
        DevExpress.XtraGrid.GridControl gridControl;
        DevExpress.XtraGrid.Views.Grid.GridView gridView;

        public FabrikaListesiForm()
        {
            InitializeComponent();
            this.Text = "FABRİKA LİSTESİ";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Grid
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridControl.Dock = DockStyle.Top;
            gridControl.Height = 350;

            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridControl.MainView = gridView;
            gridView.GridControl = gridControl;
            gridView.OptionsBehavior.Editable = false; // Sadece okunsun

            this.Controls.Add(gridControl);

            // Alt Panel (Butonlar)
            PanelControl panel = new PanelControl();
            panel.Dock = DockStyle.Bottom;
            panel.Height = 80;
            this.Controls.Add(panel);

            SimpleButton btnEkle = new SimpleButton() { Text = "YENİ FABRİKA EKLE", Location = new Point(20, 20), Size = new Size(150, 40) };
            btnEkle.Appearance.BackColor = Color.SteelBlue;
            btnEkle.Click += (s, e) => {
                FabrikaEkleForm frm = new FabrikaEkleForm();
                frm.ShowDialog();
                ListeyiGetir(); // Ekleme bitince listeyi yenile
            };
            panel.Controls.Add(btnEkle);

            SimpleButton btnSil = new SimpleButton() { Text = "SEÇİLİYİ SİL", Location = new Point(190, 20), Size = new Size(150, 40) };
            btnSil.Appearance.BackColor = Color.Firebrick;
            btnSil.Click += BtnSil_Click;
            panel.Controls.Add(btnSil);

            ListeyiGetir();
        }

        void ListeyiGetir()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Fabrika";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(sorgu, baglanti))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridControl.DataSource = dt;
                }
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int secilenSatir = gridView.FocusedRowHandle;
            if (secilenSatir < 0) return;

            string id = gridView.GetRowCellValue(secilenSatir, "Id").ToString();
            string ad = gridView.GetRowCellValue(secilenSatir, "FabrikaAdi").ToString();

            if (XtraMessageBox.Show($"{ad} silinecek. Emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
                {
                    baglanti.Open();
                    new SQLiteCommand($"DELETE FROM Fabrika WHERE Id={id}", baglanti).ExecuteNonQuery();
                }
                ListeyiGetir();
            }
        }
    }
}