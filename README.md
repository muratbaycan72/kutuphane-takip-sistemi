# Kütüphane Yönetim ve Takip Sistemi

Nesne Tabanlı Programlama dersi dönem projesi. Kitap, yazar, kategori ve üye kayıtlarını yöneten; ödünç, iade ve gecikme cezalarını takip eden; ML.NET ile kitap öneren bir Windows masaüstü uygulaması.

![Genel bakış](docs/ekranlar/genel-bakis.png)

## Özellikler

- Kitap, üye, yazar ve kategori için ekleme, listeleme, güncelleme, silme ve arama
- Üye türüne göre değişen ödünç hakkı, süre ve ceza kuralları
- İade, gecikme takibi ve ceza tahsilatı
- Özet kartları, kategori grafiği ve geciken kitaplar listesi
- Üyenin ödünç geçmişinden yapay zeka ile kitap önerisi (internet ve API anahtarı gerektirmez)
- Listeleri Excel ve PDF olarak dışa aktarma

| Üye türü | En fazla kitap | Süre | Günlük ceza |
|---|---|---|---|
| Öğrenci | 3 | 15 gün | 2 ₺ |
| Akademisyen | 10 | 30 gün | 3 ₺ (ilk 3 gün cezasız) |

## Teknolojiler

C# / .NET 10, Windows Forms, DevExpress 26.1, SQLite, Entity Framework Core 10, ML.NET, xUnit

## Çalıştırma

Gerekenler: Windows, Visual Studio 2026 (.NET masaüstü geliştirme), .NET 10 SDK. DevExpress paketleri NuGet.org'dan iner; lisans yoksa deneme sürümü olarak çalışır.

1. Repoyu klonlayın ve `KutuphaneTakip.slnx` dosyasını Visual Studio ile açın.
2. `Kutuphane.UI` projesini başlangıç projesi yapın ve F5'e basın.

Komut satırından:

```powershell
dotnet run --project src/Kutuphane.UI
dotnet test
```

Veritabanı ilk açılışta uygulamanın çıktı klasöründe `kutuphane.db` adıyla oluşur ve örnek verilerle dolar. Sıfırlamak için uygulamayı kapatıp bu dosyayı silin. Örnek üyeler ve ISBN'ler kurgusaldır.

## Proje yapısı

| Proje | Sorumluluk |
|---|---|
| `Kutuphane.Core` | Varlıklar, arayüzler, doğrulama, özel istisnalar |
| `Kutuphane.Data` | EF Core context, migration, depolar, örnek veri |
| `Kutuphane.Business` | İş kuralları ve öneri algoritmaları |
| `Kutuphane.UI` | DevExpress ekranları |
| `Kutuphane.Tests` | Birim ve veritabanı testleri |

## Veritabanı

![ER şeması](docs/er-semasi.png)

## Rapor ve diyagramlar

- [Proje raporu (PDF)](docs/Proje-Raporu.pdf)
- [UML ve Gantt diyagramları](docs/diyagramlar)

## Kurulum programı

DevExpress deneme lisansı dağıtıma izin vermediği için hazır kurulum dosyası depoda yoktur. Kendi bilgisayarınızda üretmek için (.NET 10 SDK gerekir):

```powershell
powershell -ExecutionPolicy Bypass -File setup-olustur.ps1
```

Sonuç: `teslim/KutuphaneTakip-Setup.exe`

## Yapay zeka kullanımı

- **Uygulama içinde:** ML.NET matris ayrıştırma ile kitap önerisi.
- **Geliştirmede:** Kodun, testlerin ve belgelerin tamamına yakını Claude Code (Anthropic) tarafından yazılmıştır. Konuyu öğrenci belirlemiş; SQLite ve ML.NET, aracın sunduğu seçenekler arasından öğrenci tarafından seçilmiştir.
