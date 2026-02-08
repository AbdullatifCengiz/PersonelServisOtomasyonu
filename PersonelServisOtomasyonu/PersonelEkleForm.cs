using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SQLite;

namespace PersonelServisOtomasyonu
{
    public partial class PersonelEkleForm : DevExpress.XtraEditors.XtraForm
    {
        // Sadece Yapay Zeka sınıfını çağırıyoruz. 
        // txtAd, txtSoyad gibi araçları BURADA TANIMLAMIYORUZ, çünkü tasarımda varlar.
        AkilliAtama akilliRobot = new AkilliAtama();

        public PersonelEkleForm()
        {
            InitializeComponent(); // Bu satır, senin tasarımını yükleyen sihirli satırdır.
        }

        // 1. MAHALLE SEÇİLİNCE ÇALIŞACAK KOD (Akıllı Öneri)
        private void cmbMahalle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMahalle.Text == "") return;

            string secilenMahalle = cmbMahalle.Text;
            int onerilenAracId = akilliRobot.EnUygunAraciBul(secilenMahalle);

            if (onerilenAracId != -1)
            {
                lblOneri.Text = $"✅ SİSTEM ÖNERİSİ: {onerilenAracId} Nolu Araç Uygundur.";
                lblOneri.Appearance.ForeColor = Color.Green;
            }
            else
            {
                lblOneri.Text = "⚠️ UYARI: Bu bölgeye uygun araç bulunamadı!";
                lblOneri.Appearance.ForeColor = Color.Red;
            }
        }

        // 2. KAYDET BUTONUNA BASINCA ÇALIŞACAK KOD
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAd.Text) || string.IsNullOrEmpty(cmbMahalle.Text))
            {
                XtraMessageBox.Show("Eksik bilgi girdiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Personeller (Ad, Soyad, Departman, Mahalle, AracId) VALUES (@ad, @soyad, @dep, @mah, @aracId)";

                using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    // Artık txtAd'ı tanıyacak çünkü tasarımda var.
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@dep", cmbDepartman.Text);
                    cmd.Parameters.AddWithValue("@mah", cmbMahalle.Text);

                    // Arka planda tekrar hesaplatıp kaydediyoruz
                    int aracId = akilliRobot.EnUygunAraciBul(cmbMahalle.Text);
                    cmd.Parameters.AddWithValue("@aracId", aracId == -1 ? (object)DBNull.Value : aracId);

                    cmd.ExecuteNonQuery();
                }
            }

            XtraMessageBox.Show("Kayıt Başarılı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close(); // Formu kapat
        }
    }
}