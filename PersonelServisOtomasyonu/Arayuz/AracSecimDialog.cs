using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class AracSecimDialog : DevExpress.XtraEditors.XtraForm
    {
        public Arac SecilenArac { get; private set; }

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

        void AraclariDoldur() => cmbAraclar.Properties.Items.AddRange(new AracDeposu().Listele());

        private void BtnSec_Click(object sender, EventArgs e)
        {
            if (!(cmbAraclar.SelectedItem is Arac arac)) return;

            SecilenArac = arac;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
