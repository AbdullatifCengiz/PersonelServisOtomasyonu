using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace PersonelServisOtomasyonu
{
    public static class VeritabaniYoneticisi
    {
        // Dosya yolu
        public static string DosyaYolu = "ServisOtomasyon.db";
        // Bağlantı cümlesi
        public static string BaglantiCumlesi = $"Data Source={DosyaYolu};Version=3;";

        public static void VeritabaniKur()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                // ---------------------------------------------------------
                // 1. TABLOLARI OLUŞTUR (Sırayla ve Garantili)
                // ---------------------------------------------------------

                // 1. Personel Tablosu
                new SQLiteCommand("CREATE TABLE IF NOT EXISTS Araclar (Id INTEGER PRIMARY KEY AUTOINCREMENT, Plaka TEXT, Kapasite INTEGER, SurucuAdi TEXT, SurucuTelefon TEXT, GuzergahBolgesi TEXT, DoluKoltuk INTEGER DEFAULT 0)", baglanti).ExecuteNonQuery();
                // Personel Tablosunu Oluşturma Komutu (EKSİK OLAN BU)
                // DOĞRU KOD BU (Senin Insert komutuna %100 uyumlu)
                new SQLiteCommand("CREATE TABLE IF NOT EXISTS Personeller (Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT, Soyad TEXT, Departman TEXT, Mahalle TEXT, AracId INTEGER, Enlem TEXT, Boylam TEXT, CalistigiFabrika TEXT)", baglanti).ExecuteNonQuery();                // 2. Araç Tablosu
                new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS Araclar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Plaka TEXT, Kapasite INTEGER, SurucuAdi TEXT, SurucuTelefon TEXT, GuzergahBolgesi TEXT
                )", baglanti).ExecuteNonQuery();

                // 3. Giderler Tablosu
                new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS Giderler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    GiderTuru TEXT,
                    Tutar DECIMAL,
                    Tarih TEXT,
                    AracPlaka TEXT,
                    Aciklama TEXT
                )", baglanti).ExecuteNonQuery();

                // 4. Fabrika Tablosu
                new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS Fabrika (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FabrikaAdi TEXT,
                    Enlem TEXT,
                    Boylam TEXT
                )", baglanti).ExecuteNonQuery();

                // 5. Gelirler Tablosu
                new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS Gelirler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Tarih TEXT,
                    GelirTuru TEXT,
                    Tutar DECIMAL,
                    Aciklama TEXT
                )", baglanti).ExecuteNonQuery();

                // 6. YOKLAMA TABLOSU (Senin kodunda eksik olan buydu!) 
                new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS Yoklama (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PersonelId INTEGER,
                    Tarih TEXT,
                    Durum TEXT
                )", baglanti).ExecuteNonQuery();

                // ---------------------------------------------------------
                // 2. VARSAYILAN VERİLER VE GÜNCELLEMELER
                // ---------------------------------------------------------

                // Varsayılan Fabrika Kaydı (Yoksa ekle)
                new SQLiteCommand("INSERT OR IGNORE INTO Fabrika (Id, FabrikaAdi, Enlem, Boylam) VALUES (1, 'MERKEZ FABRİKA', '', '')", baglanti).ExecuteNonQuery();

                // SONRADAN EKLENEN SÜTUNLAR İÇİN GÜVENLİ GÜNCELLEME (Try-Catch içinde)
                // Eğer tablo eskiden oluşturulmuşsa ve bu sütunlar yoksa ekler, varsa hata vermez geçer.
                try { new SQLiteCommand("ALTER TABLE Personeller ADD COLUMN CalistigiFabrika TEXT", baglanti).ExecuteNonQuery(); } catch { }
                try { new SQLiteCommand("ALTER TABLE Personeller ADD COLUMN Enlem TEXT", baglanti).ExecuteNonQuery(); } catch { }
                try { new SQLiteCommand("ALTER TABLE Personeller ADD COLUMN Boylam TEXT", baglanti).ExecuteNonQuery(); } catch { }
            }
        }
    }
}