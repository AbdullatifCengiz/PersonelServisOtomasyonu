using DevExpress.UserSkins;
using DevExpress.LookAndFeel;
using System;
using System.Globalization;
using DevExpress.XtraEditors.Controls;
using System.Windows.Forms;

namespace PersonelServisOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("tr-TR");
            Localizer.Active = new TurkceYerellestirici();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // --- DEVEXPRESS GÖRSEL MOTORU BAŞLATILIYOR ---

            // 1. Ekstra temaları belleğe yükle
            BonusSkins.Register();

            // 2. TEMA SEÇİMİ (Burası çok önemli!)
            // "WXI" -> En yeni, yuvarlak hatlı modern tema (Tavsiyem)
            // "Office 2019 Black" -> Havalı Karanlık Mod istiyorsan bunu aç
            UserLookAndFeel.Default.SetSkinStyle("Office 2019 Black");

            // ---------------------------------------------

            Application.ThreadException += (gonderen, olay) => HataYonetimi.Goster(olay.Exception);
            if (HataYonetimi.Dene(VeritabaniYoneticisi.VeritabaniKur)) Application.Run(new Form1());
        }
    }
}