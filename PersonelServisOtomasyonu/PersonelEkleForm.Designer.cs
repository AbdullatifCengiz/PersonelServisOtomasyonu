using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SQLite;

namespace PersonelServisOtomasyonu
{
    public partial class PersonelEkleForm : DevExpress.XtraEditors.XtraForm
    {
        // Yapay Zeka sınıfımızı çağırıyoruz
        AkilliAtama akilliRobot = new AkilliAtama();

        public PersonelEkleForm()
        {
            InitializeComponent();
        }

        private LabelControl labelControl1;
        private TextEdit txtAd;
        private LabelControl labelControl2;
        private LabelControl labelControl3;
        private LabelControl labelControl4;
        private TextEdit txtSoyad;
        private ComboBoxEdit cmbDepartman;
        private ComboBoxEdit cmbMahalle;
        private LabelControl lblOneri;
        private SimpleButton btnKaydet;

        // BURAYA BİRAZDAN BUTON VE TETİKLEME KODLARINI EKLEYECEĞİZ
        // ŞİMDİLİK BOŞ KALSIN, ÖNCE TASARIMI YAPALIM.
    }
}