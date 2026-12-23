using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class YoklamaForm : DevExpress.XtraEditors.XtraForm
    {
        readonly Arac _arac;
        readonly YoklamaDeposu _yoklamalar = new YoklamaDeposu();
        List<Personel> _yolcular;
        DevExpress.XtraGrid.GridControl gridControl;
        DevExpress.XtraGrid.Views.Grid.GridView gridView;

        public YoklamaForm(Arac arac)
        {
            InitializeComponent();
            _arac = arac;

            this.Text = $"YOKLAMA LİSTESİ - {_arac.Plaka} - {DateTime.Today:dd.MM.yyyy}";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            ArayuzuHazirla();
            ListeyiGetir();
        }

        void ArayuzuHazirla()
        {
            // Grid Control (Liste)
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridControl.Dock = DockStyle.Top;
            gridControl.Height = 450;

            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridControl.MainView = gridView;
            gridView.GridControl = gridControl;

            // Grid Ayarları (Tik atılabilir yapma)
            gridView.OptionsSelection.MultiSelect = true;
            gridView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect; // Sol tarafa Tik Kutusu koyar

            this.Controls.Add(gridControl);

            // Kaydet Butonu
            SimpleButton btnKaydet = new SimpleButton() { Text = "YOKLAMAYI TAMAMLA", Dock = DockStyle.Bottom, Height = 50 };
            btnKaydet.Appearance.BackColor = Color.Green;
            btnKaydet.Appearance.ForeColor = Color.White;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);
        }

        void ListeyiGetir()
        {
            _yolcular = new PersonelDeposu().AracinPersoneli(_arac.Id);
            gridControl.DataSource = _yolcular;
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsView.ShowGroupPanel = false;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            HashSet<int> gelenler = _yoklamalar.Listele()
                .Where(kayit => kayit.Tarih == DateTime.Today && kayit.Geldi)
                .Select(kayit => kayit.PersonelId)
                .ToHashSet();
            for (int satir = 0; satir < gridView.DataRowCount; satir++)
                if (gelenler.Contains(((Personel)gridView.GetRow(satir)).Id)) gridView.SelectRow(satir);
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            HashSet<int> gelenler = gridView.GetSelectedRows().Select(satir => ((Personel)gridView.GetRow(satir)).Id).ToHashSet();
            string mesaj = $"Gelen: {gelenler.Count} kişi\nGelmeyen: {_yolcular.Count - gelenler.Count} kişi\n\nYoklama kaydedilsin mi?";
            if (XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (HataYonetimi.Dene(() => YoklamayiKaydet(gelenler))) Close();
        }

        private void YoklamayiKaydet(HashSet<int> gelenler)
        {
            foreach (Personel yolcu in _yolcular)
                _yoklamalar.Ekle(new YoklamaKaydi { PersonelId = yolcu.Id, Tarih = DateTime.Today, Geldi = gelenler.Contains(yolcu.Id) });
        }
    }
}
