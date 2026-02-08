using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;

namespace PersonelServisOtomasyonu
{
    public class RotaOptimizasyonu
    {
        // Bu metod, veritabanını tarar ve doluluk durumuna göre akıllı öneriler üretir
        public string RotalariAnalizEt()
        {
            StringBuilder rapor = new StringBuilder();
            rapor.AppendLine("--- GÜNLÜK ROTA OPTİMİZASYON RAPORU ---\n");

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();

                // 1. Tüm araçları çek
                string aracSorgu = "SELECT * FROM Araclar";
                using (SQLiteCommand cmdArac = new SQLiteCommand(aracSorgu, baglanti))
                using (SQLiteDataReader drArac = cmdArac.ExecuteReader())
                {
                    while (drArac.Read())
                    {
                        int aracId = Convert.ToInt32(drArac["Id"]);
                        string plaka = drArac["Plaka"].ToString();
                        string bolge = drArac["GuzergahBolgesi"].ToString();
                        int kapasite = Convert.ToInt32(drArac["Kapasite"]);

                        // 2. Bu araçtaki yolcu sayısını bul
                        int yolcuSayisi = YolcuSayisiniGetir(aracId, baglanti);

                        // --- AKILLI ALGORİTMA MANTIĞI ---

                        // DURUM 1: Araç tamamen boşsa
                        if (yolcuSayisi == 0)
                        {
                            rapor.AppendLine($"🔴 [İPTAL] {plaka} ({bolge}): Bugün bu serviste hiç yolcu yok. Sefer iptal edilmeli.");
                        }
                        // DURUM 2: Araç çok az doluysa (Kapasitenin %20'si altındaysa)
                        else if (yolcuSayisi <= (kapasite * 0.2))
                        {
                            rapor.AppendLine($"⚠️ [BİRLEŞTİRME ÖNERİSİ] {plaka}: Sadece {yolcuSayisi} kişi var. Başka bir araçla birleştirilmesi yakıt tasarrufu sağlar.");
                        }
                        // DURUM 3: Normal
                        else
                        {
                            rapor.AppendLine($"✅ [AKTİF] {plaka}: {yolcuSayisi}/{kapasite} yolcu ile sefere hazır. Güzergah: {bolge} -> Merkez");
                        }
                    }
                }
            }
            return rapor.ToString();
        }

        private int YolcuSayisiniGetir(int aracId, SQLiteConnection baglanti)
        {
            // Bu araçta kaç kişi kayıtlı?
            string sorgu = "SELECT COUNT(*) FROM Personeller WHERE AracId = @id";
            using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
            {
                cmd.Parameters.AddWithValue("@id", aracId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}