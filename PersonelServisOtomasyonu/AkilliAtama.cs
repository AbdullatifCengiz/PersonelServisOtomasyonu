using System;
using System.Data.SQLite;

namespace PersonelServisOtomasyonu
{
    public class AkilliAtama
    {
        // Personelin mahallesine giden en boş servisi bulur
        public int EnUygunAraciBul(string personelMahalle)
        {
            int onerilenAracId = -1;
            int enYuksekBosKoltuk = -1;

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYoneticisi.BaglantiCumlesi))
            {
                baglanti.Open();

                // Mahalleye uyan araçları bul
                string sorgu = @"
                    SELECT A.Id, A.Kapasite, 
                           (A.Kapasite - (SELECT COUNT(*) FROM Personeller P WHERE P.AracId = A.Id)) AS BosKoltuk
                    FROM Araclar A
                    WHERE A.GuzergahBolgesi LIKE @Mahalle";

                using (SQLiteCommand cmd = new SQLiteCommand(sorgu, baglanti))
                {
                    cmd.Parameters.AddWithValue("@Mahalle", "%" + personelMahalle + "%");

                    using (SQLiteDataReader oku = cmd.ExecuteReader())
                    {
                        while (oku.Read())
                        {
                            int id = Convert.ToInt32(oku["Id"]);
                            int bosKoltuk = Convert.ToInt32(oku["BosKoltuk"]);

                            if (bosKoltuk > 0 && bosKoltuk > enYuksekBosKoltuk)
                            {
                                enYuksekBosKoltuk = bosKoltuk;
                                onerilenAracId = id;
                            }
                        }
                    }
                }
            }
            return onerilenAracId;
        }
    }
}