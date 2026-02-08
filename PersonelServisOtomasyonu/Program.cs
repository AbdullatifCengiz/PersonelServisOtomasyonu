using DevExpress.UserSkins;
using DevExpress.LookAndFeel;
using System;
using System.Windows.Forms;

namespace PersonelServisOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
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

            VeritabaniYoneticisi.VeritabaniKur();
            Application.Run(new Form1());
        }
    }
}