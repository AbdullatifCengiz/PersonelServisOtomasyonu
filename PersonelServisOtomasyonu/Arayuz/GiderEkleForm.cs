using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class GiderEkleForm : DevExpress.XtraEditors.XtraForm
    {
        // Gelen gider türünü (Yakıt, Bakım vb.) tutacak değişken
        private string _giderTuru;

        // Form açılırken dışarıdan tür istiyoruz
        public GiderEkleForm(string giderTuru)
        {
            InitializeComponent();
            _giderTuru = giderTuru;

            // Tasarımı Kodla Yapalım (Hatasız olsun)
            ArayuzuHazirla();
        }

        // Arayüz Elemanları
        ComboBoxEdit cmbPlaka;
        TextEdit txtTutar;
        DateEdit dateTarih;
        MemoEdit txtAciklama;

        void ArayuzuHazirla()
        {
            this.Text = _giderTuru.ToUpper() + " GİRİŞİ"; // Örn: YAKIT GİRİŞİ
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            int y = 20;

            // 1. Plaka Seçimi
            LabelControl lblPlaka = new LabelControl() { Text = "Araç Plakası:", Location = new Point(20, y) };
            this.Controls.Add(lblPlaka);

            cmbPlaka = new ComboBoxEdit();
            cmbPlaka.Location = new Point(20, y + 20);
            cmbPlaka.Size = new Size(340, 30);
            PlakalariDoldur(); // Veritabanından plakaları çek
            this.Controls.Add(cmbPlaka);

            y += 70;

            // 2. Tutar
            LabelControl lblTutar = new LabelControl() { Text = "Tutar (TL):", Location = new Point(20, y) };
            this.Controls.Add(lblTutar);

            txtTutar = new TextEdit();
            txtTutar.Location = new Point(20, y + 20);
            txtTutar.Size = new Size(340, 30);
            txtTutar.Properties.Mask.EditMask = "c2"; // Para birimi formatı
            txtTutar.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.Controls.Add(txtTutar);

            y += 70;

            // 3. Tarih
            LabelControl lblTarih = new LabelControl() { Text = "İşlem Tarihi:", Location = new Point(20, y) };
            this.Controls.Add(lblTarih);

            dateTarih = new DateEdit();
            dateTarih.Location = new Point(20, y + 20);
            dateTarih.Size = new Size(340, 30);
            dateTarih.DateTime = DateTime.Now; // Bugün seçili gelsin
            this.Controls.Add(dateTarih);

            y += 70;

            // 4. Açıklama
            LabelControl lblAciklama = new LabelControl() { Text = "Açıklama / Not:", Location = new Point(20, y) };
            this.Controls.Add(lblAciklama);

            txtAciklama = new MemoEdit();
            txtAciklama.Location = new Point(20, y + 20);
            txtAciklama.Size = new Size(340, 80);
            this.Controls.Add(txtAciklama);

            y += 100;

            // 5. Kaydet Butonu
            SimpleButton btnKaydet = new SimpleButton();
            btnKaydet.Text = "KAYDET";
            btnKaydet.Size = new Size(340, 45);
            btnKaydet.Location = new Point(20, y);
            btnKaydet.Appearance.BackColor = Color.SteelBlue;
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);
        }

        void PlakalariDoldur()
        {
            cmbPlaka.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbPlaka.Properties.Items.AddRange(new AracDeposu().Listele());
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (HataYonetimi.Dene(Kaydet)) Close();
        }

        private void Kaydet() => new GiderDeposu().Ekle(new Gider
        {
            Tur = _giderTuru,
            Tarih = dateTarih.DateTime,
            Tutar = Convert.ToDecimal(txtTutar.EditValue),
            Aciklama = txtAciklama.Text,
            AracId = (cmbPlaka.SelectedItem as Arac)?.Id
        });
    }
}
