using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    [DesignerCategory("Code")]
    public class AsistanForm : XtraForm
    {
        private static readonly string[] OrnekSorular =
        {
            "Bu ay yakıta ne kadar harcadık?",
            "Doğukent'e hangi servis gidiyor?",
            "En çok kim devamsızlık yaptı?",
            "Hangi seferleri birleştirebiliriz?"
        };

        private readonly ServisAsistani _asistan = new ServisAsistani(
            new PersonelDeposu(), new AracDeposu(), new GelirDeposu(), new GiderDeposu(), new YoklamaDeposu());

        private readonly MemoEdit _sohbet = new MemoEdit { Dock = DockStyle.Fill };
        private readonly TextEdit _soru = new TextEdit { Dock = DockStyle.Fill };

        public AsistanForm()
        {
            Text = "YAPAY ZEKÂ ASİSTANI";
            Size = new Size(900, 600);

            _sohbet.Properties.ReadOnly = true;
            _sohbet.Properties.Appearance.Font = new Font("Segoe UI", 11);
            _sohbet.Text = "Servis asistanı: Merhaba! Personel, araç, gelir-gider, devamsızlık ve rota hakkında soru sorabilirsiniz.";

            _soru.Properties.Appearance.Font = new Font("Segoe UI", 12);
            _soru.Properties.NullValuePrompt = "Sorunuzu yazıp Enter'a basın...";
            _soru.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Sor(_soru.Text); };

            var gonder = new SimpleButton { Text = "SOR", Dock = DockStyle.Right, Width = 100 };
            gonder.Click += (s, e) => Sor(_soru.Text);

            var soruPaneli = new PanelControl { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(6) };
            soruPaneli.Controls.Add(_soru);
            soruPaneli.Controls.Add(gonder);

            var ornekPaneli = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(4) };
            foreach (string ornek in OrnekSorular)
            {
                var buton = new SimpleButton { Text = ornek, AutoSize = true, Height = 32 };
                buton.Click += (s, e) => Sor(ornek);
                ornekPaneli.Controls.Add(buton);
            }

            Controls.Add(_sohbet);
            Controls.Add(soruPaneli);
            Controls.Add(ornekPaneli);
        }

        public void Sor(string soru)
        {
            if (string.IsNullOrWhiteSpace(soru)) return;
            HataYonetimi.Dene(() =>
            {
                string cevap = _asistan.Cevapla(soru, out SoruKonusu konu, out float guven);
                _sohbet.Text += $"{Environment.NewLine}{Environment.NewLine}Siz: {soru}{Environment.NewLine}Servis asistanı ({konu}, güven %{guven * 100:0}): {cevap}";
                _sohbet.SelectionStart = _sohbet.Text.Length;
                _sohbet.ScrollToCaret();
                _soru.Text = "";
            });
        }
    }
}
