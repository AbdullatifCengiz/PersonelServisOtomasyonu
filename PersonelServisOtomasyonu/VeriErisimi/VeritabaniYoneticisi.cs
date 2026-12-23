using System;
using System.Data.SQLite;
using System.IO;

namespace PersonelServisOtomasyonu
{
    public static class VeritabaniYoneticisi
    {
        public static string DosyaYolu { get; set; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PersonelServisOtomasyonu",
            "ServisOtomasyon.db");

        private const string Sema = @"
            CREATE TABLE IF NOT EXISTS Fabrika (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FabrikaAdi TEXT NOT NULL,
                Enlem REAL,
                Boylam REAL
            );
            CREATE TABLE IF NOT EXISTS Araclar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Plaka TEXT NOT NULL UNIQUE,
                Kapasite INTEGER NOT NULL CHECK (Kapasite > 0),
                SurucuAdi TEXT,
                SurucuTelefon TEXT,
                GuzergahBolgesi TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Personeller (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Ad TEXT NOT NULL,
                Soyad TEXT NOT NULL,
                Departman TEXT,
                Mahalle TEXT NOT NULL,
                Enlem REAL,
                Boylam REAL,
                AracId INTEGER REFERENCES Araclar(Id) ON DELETE SET NULL,
                FabrikaId INTEGER REFERENCES Fabrika(Id) ON DELETE SET NULL
            );
            CREATE TABLE IF NOT EXISTS Yoklama (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PersonelId INTEGER NOT NULL REFERENCES Personeller(Id) ON DELETE CASCADE,
                Tarih TEXT NOT NULL,
                Geldi INTEGER NOT NULL,
                UNIQUE (PersonelId, Tarih)
            );
            CREATE TABLE IF NOT EXISTS Giderler (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Tarih TEXT NOT NULL,
                Tur TEXT NOT NULL,
                Tutar DECIMAL NOT NULL,
                Aciklama TEXT,
                AracId INTEGER REFERENCES Araclar(Id) ON DELETE SET NULL
            );
            CREATE TABLE IF NOT EXISTS Gelirler (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Tarih TEXT NOT NULL,
                Tur TEXT NOT NULL,
                Tutar DECIMAL NOT NULL,
                Aciklama TEXT
            );";

        public static SQLiteConnection BaglantiAc()
        {
            var ayar = new SQLiteConnectionStringBuilder { DataSource = DosyaYolu, ForeignKeys = true };
            var baglanti = new SQLiteConnection(ayar.ConnectionString);
            baglanti.Open();
            return baglanti;
        }

        public static void VeritabaniKur()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu));
            using (SQLiteConnection baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand(Sema, baglanti))
                komut.ExecuteNonQuery();
        }
    }
}
