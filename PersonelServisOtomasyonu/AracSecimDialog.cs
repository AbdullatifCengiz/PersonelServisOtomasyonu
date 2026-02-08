using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class AracSecimDialog : DevExpress.XtraEditors.XtraForm
    {
        public int SecilenAracId { get; private set; } = -1; // Seçilen ID'yi buradan alacağız
        public string SecilenPlaka { get; private set; } = "";

        ComboBoxEdit cmbAraclar;

        public AracSecimDialog()
        {
            InitializeComponent();
            this.Text = "ARAÇ SEÇİMİ";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            LabelControl lbl = new LabelControl() { Text = "İşlem yapılacak aracı seçiniz:", Location = new Point(20, 20) };
            this.Controls.Add(lbl);

            cmbAraclar = new ComboBoxEdit();
            cmbAraclar.Location = new Point(20, 50);
            cmbAraclar.Size = new Size(240, 30);
            cmbAraclar.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor; // Sadece seçim yapılsın
            this.Controls.Add(cmbAraclar);

            SimpleButton btnSec = new SimpleButton() { Text = "DEVAM ET", Location = new Point(20, 90), Size = new Size(240, 40) };
            btnSec.Click += BtnSec_Click;
            this.Controls.Add(btnSec);

            AraclariDoldur();
        }

        void AraclariDoldur()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("SELECT Id, Plaka FROM Araclar", baglanti))
                {
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // ComboBox'a "34ABC123" gibi plakayı ekliyoruz ama ID'yi arkada tutmak için biraz hile yapacağız
                            // Basit olsun diye şimdilik metin olarak ekleyelim, seçilince ID'yi buluruz.
                            cmbAraclar.Properties.Items.Add(dr["Plaka"].ToString());
                        }
                    }
                }
            }
        }

        private void BtnSec_Click(object sender, EventArgs e)
        {
            if (cmbAraclar.Text == "") return;

            SecilenPlaka = cmbAraclar.Text;

            // Plakadan ID bul
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("SELECT Id FROM Araclar WHERE Plaka=@p1", baglanti))
                {
                    cmd.Parameters.AddWithValue("@p1", SecilenPlaka);
                    SecilenAracId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            this.DialogResult = DialogResult.OK; // Pencerenin "Tamam" diyerek kapandığını belirtir
            this.Close();
        }
    }
}