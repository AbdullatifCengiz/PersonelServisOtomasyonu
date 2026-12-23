using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace PersonelServisOtomasyonu
{
    public class TabloRaporu : XtraReport
    {
        private const float SatirYuksekligi = 24;

        private readonly DetailBand _govde = new DetailBand();
        private float _y;

        public TabloRaporu(string baslik)
        {
            PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
            Margins = new DXMargins(50, 50, 50, 50);
            Bands.Add(_govde);
            MetinEkle(baslik, 18, DXFontStyle.Bold);
            MetinEkle($"Personel Servis Otomasyonu, {DateTime.Now:dd.MM.yyyy HH:mm}", 9, DXFontStyle.Regular);
        }

        private float Genislik => PageWidth - Margins.Left - Margins.Right;

        public void MetinEkle(string metin, float punto, DXFontStyle stil)
        {
            _govde.Controls.Add(new XRLabel
            {
                Text = metin,
                Font = new DXFont("Segoe UI", punto, stil),
                BoundsF = new RectangleF(0, _y, Genislik, punto * 2.4f)
            });
            _y += punto * 2.4f + 4;
        }

        public void TabloEkle(string baslik, string[] sutunlar, IEnumerable<string[]> satirlar)
        {
            MetinEkle(baslik, 12, DXFontStyle.Bold);

            var tablo = new XRTable { Borders = BorderSide.All, BorderColor = Color.Silver };
            tablo.BeginInit();
            tablo.Rows.Add(SatirOlustur(sutunlar, DXFontStyle.Bold, Color.Gainsboro));
            tablo.Rows.AddRange(satirlar.Select(satir => SatirOlustur(satir, DXFontStyle.Regular, Color.White)).ToArray());
            tablo.BoundsF = new RectangleF(0, _y, Genislik, tablo.Rows.Count * SatirYuksekligi);
            tablo.EndInit();

            _govde.Controls.Add(tablo);
            _y += tablo.HeightF + 16;
        }

        public void KaydetVeAc(string dosyaAdi)
        {
            string yol = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), dosyaAdi);
            ExportToPdf(yol);
            Process.Start(new ProcessStartInfo { FileName = yol, UseShellExecute = true });
        }

        private static XRTableRow SatirOlustur(string[] hucreler, DXFontStyle stil, Color zemin)
        {
            var satir = new XRTableRow { HeightF = SatirYuksekligi };
            foreach (string hucre in hucreler)
                satir.Cells.Add(new XRTableCell
                {
                    Text = hucre,
                    Font = new DXFont("Segoe UI", 9, stil),
                    BackColor = zemin,
                    Padding = new PaddingInfo(5, 5, 2, 2),
                    TextAlignment = TextAlignment.MiddleLeft
                });
            return satir;
        }
    }
}
