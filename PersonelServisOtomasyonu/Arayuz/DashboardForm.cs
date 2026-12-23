using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public partial class DashboardForm : XtraForm, IYenilenebilir
    {
        private readonly LabelControl _personelSayisi;
        private readonly LabelControl _aracSayisi;
        private readonly LabelControl _dolulukOrani;
        private readonly ChartControl _dolulukGrafigi = new ChartControl();

        public DashboardForm()
        {
            InitializeComponent();
            Text = "YÖNETİM PANELİ";

            _personelSayisi = KartOlustur("TOPLAM PERSONEL", Color.FromArgb(0, 122, 204), 30);
            _aracSayisi = KartOlustur("ARAÇ FİLOSU", Color.FromArgb(230, 126, 34), 300);
            _dolulukOrani = KartOlustur("DOLULUK ORANI", Color.FromArgb(39, 174, 96), 570);

            _dolulukGrafigi.Bounds = new Rectangle(30, 200, ClientSize.Width - 60, ClientSize.Height - 230);
            _dolulukGrafigi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _dolulukGrafigi.Titles.Add(new ChartTitle { Text = "Araçlara göre koltuk durumu" });
            Controls.Add(_dolulukGrafigi);

            Yenile();
        }

        public void Yenile() => HataYonetimi.Dene(() =>
        {
            List<Arac> araclar = new AracDeposu().Listele();
            int kapasite = araclar.Sum(arac => arac.Kapasite);
            double doluluk = kapasite == 0 ? 0 : (double)araclar.Sum(arac => arac.DoluKoltuk) / kapasite;

            _personelSayisi.Text = new PersonelDeposu().Listele().Count.ToString();
            _aracSayisi.Text = araclar.Count.ToString();
            _dolulukOrani.Text = $"%{doluluk * 100:0}";

            _dolulukGrafigi.Series.Clear();
            SeriEkle("Dolu", Color.FromArgb(39, 174, 96), araclar, arac => arac.DoluKoltuk);
            SeriEkle("Boş", Color.FromArgb(120, 120, 120), araclar, arac => arac.BosKoltuk);
        });

        private void SeriEkle(string ad, Color renk, List<Arac> araclar, System.Func<Arac, int> deger)
        {
            var seri = new Series(ad, ViewType.StackedBar) { View = { Color = renk } };
            foreach (Arac arac in araclar)
                seri.Points.Add(new SeriesPoint(arac.Plaka, deger(arac)));
            _dolulukGrafigi.Series.Add(seri);
        }

        private LabelControl KartOlustur(string baslik, Color renk, int x)
        {
            var kart = new PanelControl
            {
                Size = new Size(250, 150),
                Location = new Point(x, 30),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            kart.Appearance.BackColor = renk;
            kart.Appearance.Options.UseBackColor = true;

            kart.Controls.Add(EtiketOlustur(baslik, 12, FontStyle.Regular, 20));
            LabelControl deger = EtiketOlustur("0", 36, FontStyle.Bold, 55);
            kart.Controls.Add(deger);
            Controls.Add(kart);
            return deger;
        }

        private static LabelControl EtiketOlustur(string metin, float punto, FontStyle stil, int y)
        {
            var etiket = new LabelControl { Text = metin, Location = new Point(20, y) };
            etiket.Appearance.Font = new Font("Segoe UI", punto, stil);
            etiket.Appearance.ForeColor = Color.White;
            return etiket;
        }
    }
}
