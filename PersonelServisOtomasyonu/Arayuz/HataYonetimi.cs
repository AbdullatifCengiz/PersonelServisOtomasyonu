using System;
using System.Data.SQLite;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PersonelServisOtomasyonu
{
    public static class HataYonetimi
    {
        public static bool Dene(Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (DogrulamaHatasi hata)
            {
                Uyar(hata.Message);
            }
            catch (SQLiteException hata) when (hata.ResultCode == SQLiteErrorCode.Constraint)
            {
                Uyar("Bu kayıt zaten var ya da bağlı olduğu kayıt silinmiş.");
            }
            catch (Exception hata)
            {
                Goster(hata);
            }
            return false;
        }

        public static void Goster(Exception hata) =>
            XtraMessageBox.Show("İşlem tamamlanamadı:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private static void Uyar(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
