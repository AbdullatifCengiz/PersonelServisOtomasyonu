# Personel Servis Otomasyonu

Bir kurumun personel servis ağını yöneten Windows masaüstü uygulaması. Personel, araç ve fabrika kayıtlarını tutar, personele uygun servisi önerir, yoklama alır, gelir ve giderleri izler. Veriler hakkında Türkçe sorulan soruları yapay zekâ asistanı cevaplar.

## Özellikler

- Personel, araç ve fabrika için ekleme, listeleme, arama, güncelleme ve silme
- Mahalleye göre en çok boş koltuğu olan servisi önerme
- Araç bazında günlük yoklama
- En yakın komşu yöntemiyle durak sıralama ve rotayı Google Haritalar'da açma
- Gelir ve gider takibi, dağılım grafikleri
- Araç listesi ve maliyet raporu için PDF çıktısı
- ML.NET ile çalışan, internet gerektirmeyen soru-cevap asistanı
- Araç takip ekranı (rastgele veriyle çalışan simülasyon)

## Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C#, .NET 8, Windows Forms |
| Arayüz | DevExpress WinForms 25.2 (GridControl, Ribbon, ChartControl, XtraReport) |
| Veritabanı | SQLite, ADO.NET |
| Yapay zekâ | ML.NET, çok sınıflı metin sınıflandırma |
| Kurulum | NSIS |

## Mimari

| Klasör | Görev |
|---|---|
| `Varliklar` | Varlık sınıfları ve doğrulama kuralları |
| `VeriErisimi` | `IDepo<T>` arayüzü, `DepoTemeli<T>` soyut sınıfı ve tablo depoları |
| `IsMantigi` | Servis önerisi, rota sıralama, yapay zekâ asistanı |
| `Arayuz` | DevExpress formları ve PDF raporu |

## Çalıştırma

1. Depoyu klonlayın.
2. `PersonelServisOtomasyonu.sln` dosyasını .NET masaüstü iş yükü kurulu Visual Studio ile açın.
3. NuGet paketleri ilk derlemede indirilir. DevExpress deneme lisansı için [devexpress.com/products/try](https://www.devexpress.com/products/try/) adresini kullanın.
4. F5 ile çalıştırın. İlk açılışta örnek veri yüklemek isteyip istemediğiniz sorulur.

Veritabanı `%LocalAppData%\PersonelServisOtomasyonu\ServisOtomasyon.db` dosyasında tutulur. Dosyayı silmek uygulamayı ilk hâline döndürür.

## Kurulum dosyası üretme

```bash
dotnet publish PersonelServisOtomasyonu -c Release -r win-x64 --self-contained -o publish
makensis kurulum/kurulum.nsi
```

---

Geliştiren: [Abdüllatif Cengiz](https://abdullatifcengiz.com/)
