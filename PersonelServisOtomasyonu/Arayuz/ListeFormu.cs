using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace PersonelServisOtomasyonu
{
    [DesignerCategory("Code")]
    public abstract class ListeFormu<T> : XtraForm, IYenilenebilir where T : class, IVarlik
    {
        private readonly IDepo<T> _depo;
        private readonly GridControl _tablo = new GridControl { Dock = DockStyle.Fill };
        private readonly GridView _gorunum = new GridView();

        protected ListeFormu(string baslik, IDepo<T> depo)
        {
            _depo = depo;
            Text = baslik;
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;

            _tablo.MainView = _gorunum;
            _gorunum.GridControl = _tablo;
            _gorunum.OptionsBehavior.Editable = false;
            _gorunum.OptionsView.ShowGroupPanel = false;
            _gorunum.OptionsFind.AlwaysVisible = true;
            _gorunum.OptionsFind.ShowFindButton = false;
            _gorunum.OptionsFind.FindNullPrompt = "Listede ara...";
            _gorunum.DoubleClick += (s, e) => Duzenle();

            var panel = new PanelControl { Dock = DockStyle.Top, Height = 50 };
            ButonEkle(panel, "YENİ EKLE", Color.SeaGreen, () => FormuAc(null));
            ButonEkle(panel, "DÜZENLE", Color.SteelBlue, Duzenle);
            ButonEkle(panel, "SİL", Color.IndianRed, Sil);
            ButonEkle(panel, "YENİLE", Color.DimGray, Yenile);

            Controls.Add(_tablo);
            Controls.Add(panel);
            Yenile();
        }

        protected abstract XtraForm DuzenlemeFormu(T secili);
        protected abstract string SilmeSorusu(T secili);

        public void Yenile() => HataYonetimi.Dene(() => _tablo.DataSource = _depo.Listele());

        private void Duzenle()
        {
            if (Secili(out T secili)) FormuAc(secili);
        }

        private void Sil()
        {
            if (!Secili(out T secili)) return;
            if (XtraMessageBox.Show(SilmeSorusu(secili), "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            HataYonetimi.Dene(() => _depo.Sil(secili.Id));
            Yenile();
        }

        private void FormuAc(T secili)
        {
            using (XtraForm form = DuzenlemeFormu(secili))
                form.ShowDialog(this);
            Yenile();
        }

        private bool Secili(out T secili)
        {
            secili = _gorunum.GetFocusedRow() as T;
            if (secili == null) XtraMessageBox.Show("Önce listeden bir kayıt seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return secili != null;
        }

        private static void ButonEkle(PanelControl panel, string metin, Color renk, System.Action islem)
        {
            var buton = new SimpleButton { Text = metin, Size = new Size(120, 36), Location = new Point(8 + panel.Controls.Count * 128, 7) };
            buton.Appearance.BackColor = renk;
            buton.Appearance.ForeColor = Color.White;
            buton.Click += (s, e) => islem();
            panel.Controls.Add(buton);
        }
    }
}
