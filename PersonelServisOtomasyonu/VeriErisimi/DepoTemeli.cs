using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace PersonelServisOtomasyonu
{
    public abstract class DepoTemeli<T> : IDepo<T> where T : IVarlik
    {
        protected const string TarihBicimi = "yyyy-MM-dd";

        protected abstract string TabloAdi { get; }
        protected virtual string ListeSorgusu => $"SELECT * FROM {TabloAdi}";
        protected virtual string CakismaKurali => "";

        protected abstract Dictionary<string, object> Degerler(T varlik);
        protected abstract T Oku(SQLiteDataReader okuyucu);

        public List<T> Listele() => Sorgula(ListeSorgusu, new Dictionary<string, object>());

        public void Ekle(T varlik)
        {
            varlik.Dogrula();
            Dictionary<string, object> degerler = Degerler(varlik);
            string sutunlar = string.Join(", ", degerler.Keys);
            string parametreler = string.Join(", ", degerler.Keys.Select(ad => "@" + ad));

            using (SQLiteConnection baglanti = VeritabaniYoneticisi.BaglantiAc())
            {
                KomutOlustur(baglanti, $"INSERT INTO {TabloAdi} ({sutunlar}) VALUES ({parametreler}) {CakismaKurali}", degerler).ExecuteNonQuery();
                varlik.Id = (int)baglanti.LastInsertRowId;
            }
        }

        public void Guncelle(T varlik)
        {
            varlik.Dogrula();
            Dictionary<string, object> degerler = Degerler(varlik);
            string atamalar = string.Join(", ", degerler.Keys.Select(ad => $"{ad} = @{ad}"));
            degerler["Id"] = varlik.Id;
            Calistir($"UPDATE {TabloAdi} SET {atamalar} WHERE Id = @Id", degerler);
        }

        public void Sil(int id) =>
            Calistir($"DELETE FROM {TabloAdi} WHERE Id = @Id", new Dictionary<string, object> { ["Id"] = id });

        protected List<T> Sorgula(string sorgu, Dictionary<string, object> parametreler)
        {
            var sonuc = new List<T>();
            using (SQLiteConnection baglanti = VeritabaniYoneticisi.BaglantiAc())
            using (SQLiteCommand komut = KomutOlustur(baglanti, sorgu, parametreler))
            using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                while (okuyucu.Read())
                    sonuc.Add(Oku(okuyucu));
            return sonuc;
        }

        protected static int? SayiOku(object deger) => deger is DBNull ? (int?)null : Convert.ToInt32(deger);

        protected static Konum? KonumOku(SQLiteDataReader okuyucu) =>
            okuyucu["Enlem"] is DBNull || okuyucu["Boylam"] is DBNull
                ? (Konum?)null
                : new Konum(Convert.ToDouble(okuyucu["Enlem"]), Convert.ToDouble(okuyucu["Boylam"]));

        private static void Calistir(string sorgu, Dictionary<string, object> parametreler)
        {
            using (SQLiteConnection baglanti = VeritabaniYoneticisi.BaglantiAc())
            using (SQLiteCommand komut = KomutOlustur(baglanti, sorgu, parametreler))
                komut.ExecuteNonQuery();
        }

        private static SQLiteCommand KomutOlustur(SQLiteConnection baglanti, string sorgu, Dictionary<string, object> parametreler)
        {
            var komut = new SQLiteCommand(sorgu, baglanti);
            foreach (KeyValuePair<string, object> parametre in parametreler)
                komut.Parameters.AddWithValue("@" + parametre.Key, parametre.Value ?? DBNull.Value);
            return komut;
        }
    }
}
