using Kutuphane.Core;
using Kutuphane.Core.Varliklar;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Data;

/// <summary>Veritabanını oluşturur; boşsa tanıtım amaçlı örnek verilerle doldurur.</summary>
public static class VeritabaniHazirlayici
{
    private static readonly (string Kategori, (string Ad, string Yazar, string Ulke, int Yil)[] Kitaplar)[] Katalog =
    [
        ("Roman", [("Kürk Mantolu Madonna", "Sabahattin Ali", "Türkiye", 1943), ("Tutunamayanlar", "Oğuz Atay", "Türkiye", 1972),
            ("İnce Memed", "Yaşar Kemal", "Türkiye", 1955), ("Suç ve Ceza", "Fyodor Dostoyevski", "Rusya", 1866), ("Sefiller", "Victor Hugo", "Fransa", 1862)]),
        ("Bilim Kurgu", [("Vakıf", "Isaac Asimov", "ABD", 1951), ("Dune", "Frank Herbert", "ABD", 1965),
            ("1984", "George Orwell", "İngiltere", 1949), ("Fahrenheit 451", "Ray Bradbury", "ABD", 1953), ("Mülksüzler", "Ursula Le Guin", "ABD", 1974)]),
        ("Tarih", [("Nutuk", "Mustafa Kemal Atatürk", "Türkiye", 1927), ("İmparatorluğun En Uzun Yüzyılı", "İlber Ortaylı", "Türkiye", 1983),
            ("Sapiens", "Yuval Noah Harari", "İsrail", 2011), ("Tüfek, Mikrop ve Çelik", "Jared Diamond", "ABD", 1997), ("Devlet-i Aliyye", "Halil İnalcık", "Türkiye", 2009)]),
        ("Felsefe", [("Denemeler", "Michel de Montaigne", "Fransa", 1580), ("Böyle Buyurdu Zerdüşt", "Friedrich Nietzsche", "Almanya", 1883),
            ("Yabancı", "Albert Camus", "Fransa", 1942), ("Bulantı", "Jean-Paul Sartre", "Fransa", 1938), ("Sofie'nin Dünyası", "Jostein Gaarder", "Norveç", 1991)]),
        ("Yazılım", [("Clean Code", "Robert Martin", "ABD", 2008), ("Refactoring", "Martin Fowler", "İngiltere", 1999),
            ("Code Complete", "Steve McConnell", "ABD", 1993), ("C# in Depth", "Jon Skeet", "İngiltere", 2008), ("Domain-Driven Design", "Eric Evans", "ABD", 2003)]),
        ("Polisiye", [("Doğu Ekspresinde Cinayet", "Agatha Christie", "İngiltere", 1934), ("Beyoğlu Rapsodisi", "Ahmet Ümit", "Türkiye", 2003),
            ("Kızıl Dosya", "Arthur Conan Doyle", "İngiltere", 1887), ("Gülün Adı", "Umberto Eco", "İtalya", 1980), ("Ejderha Dövmeli Kız", "Stieg Larsson", "İsveç", 2005)])
    ];

    // Her üyenin iki favori kategorisi var; ML.NET modeli bu eğilimi geçmişten öğrenir.
    private static readonly (string Ad, string Soyad, bool Akademisyen, int Favori1, int Favori2)[] Kisiler =
    [
        ("Ayşe", "Yılmaz", false, 0, 3), ("Mehmet", "Demir", false, 1, 4), ("Zeynep", "Kaya", false, 0, 5), ("Emre", "Çelik", false, 1, 4),
        ("Elif", "Şahin", false, 2, 3), ("Can", "Aydın", false, 1, 4), ("Selin", "Arslan", false, 0, 5), ("Burak", "Doğan", false, 2, 3),
        ("Deniz", "Koç", false, 1, 4), ("Ece", "Kurt", false, 0, 5), ("Kerem", "Özdemir", false, 2, 3), ("Derya", "Polat", false, 0, 5),
        ("Ahmet", "Erdoğdu", true, 2, 3), ("Fatma", "Güneş", true, 1, 4), ("Hakan", "Aksoy", true, 2, 3), ("Leyla", "Tekin", true, 1, 4)
    ];

    public static void Hazirla(IDbContextFactory<KutuphaneContext> fabrika, bool ornekVeri = true)
    {
        using var db = fabrika.CreateDbContext();
        db.Database.Migrate();
        if (!ornekVeri || db.Kitaplar.Any() || db.Uyeler.Any() || db.Kategoriler.Any() || db.Yazarlar.Any()) return;

        // Yarıda kalırsa eksik örnek veri bırakmamak için tek transaction.
        using var islem = db.Database.BeginTransaction();
        var kitaplar = KitaplariEkle(db);
        var uyeler = UyeleriEkle(db);
        OduncleriEkle(db, kitaplar, uyeler);
        islem.Commit();
    }

    private static List<List<Kitap>> KitaplariEkle(KutuphaneContext db)
    {
        var sonuc = new List<List<Kitap>>();
        var sira = 0;
        foreach (var (kategoriAdi, liste) in Katalog)
        {
            var kategori = new Kategori { Ad = kategoriAdi };
            db.Add(kategori);
            var grup = new List<Kitap>();
            foreach (var k in liste)
            {
                var bosluk = k.Yazar.LastIndexOf(' ');
                var yazar = new Yazar { Ad = k.Yazar[..bosluk], Soyad = k.Yazar[(bosluk + 1)..], Ulke = k.Ulke };
                db.Add(yazar);
                db.SaveChanges();

                // Örnek ISBN'ler gerçek değildir; yalnızca kontrol basamağı geçerlidir.
                var govde = $"978000{++sira:D6}";
                grup.Add(new Kitap
                {
                    Ad = k.Ad, Isbn = govde + Dogrula.IsbnKontrolBasamagi(govde), YayinYili = k.Yil,
                    ToplamAdet = 2 + sira % 3, YazarId = yazar.Id, KategoriId = kategori.Id
                });
            }
            db.AddRange(grup);
            db.SaveChanges();
            sonuc.Add(grup);
        }
        return sonuc;
    }

    private static List<Uye> UyeleriEkle(KutuphaneContext db)
    {
        var uyeler = Kisiler.Select((k, i) =>
        {
            Uye uye = k.Akademisyen ? new AkademisyenUye() : new OgrenciUye();
            uye.Ad = k.Ad;
            uye.Soyad = k.Soyad;
            uye.Numara = $"{(k.Akademisyen ? "A" : "O")}{1001 + i}";
            uye.Eposta = $"uye{i + 1}@example.com";
            uye.Telefon = $"0555000{i + 1:D4}";
            return uye;
        }).ToList();
        db.AddRange(uyeler);
        db.SaveChanges();
        return uyeler;
    }

    private static void OduncleriEkle(KutuphaneContext db, List<List<Kitap>> kitaplar, List<Uye> uyeler)
    {
        var rastgele = new Random(42); // sabit tohum: her kurulumda aynı örnek veri
        var bugun = DateTime.Today;
        for (var i = 0; i < uyeler.Count; i++)
        {
            var favoriler = kitaplar[Kisiler[i].Favori1].Concat(kitaplar[Kisiler[i].Favori2]).OrderBy(_ => rastgele.Next()).Take(7);
            var digerleri = kitaplar.Where((_, n) => n != Kisiler[i].Favori1 && n != Kisiler[i].Favori2)
                .SelectMany(x => x).OrderBy(_ => rastgele.Next()).Take(1);
            var secilenler = favoriler.Concat(digerleri).OrderBy(_ => rastgele.Next()).ToList();

            // Geçmiş: hepsi iade edilmiş, bazıları gecikmeli.
            for (var n = 0; n < secilenler.Count - 1; n++)
            {
                var odunc = new Odunc(uyeler[i], secilenler[n], bugun.AddDays(-300 + n * 35 + rastgele.Next(5)));
                db.Add(odunc); // EF, Uye ve Kitap bağlantılarını burada kurar
                odunc.IadeEt(odunc.OduncTarihi.AddDays(rastgele.Next(5, uyeler[i].OduncGunSayisi + 4)));
                if (odunc.OdenmemisCezaVar && i % 5 != 0) odunc.CezayiTahsilEt();
            }

            // Şu an üyede olan kitap; her dört üyeden birinde gecikmiş.
            var sonKitap = secilenler[^1];
            if (sonKitap.MusaitAdet < 1) continue;
            var gun = i % 4 == 0 ? uyeler[i].OduncGunSayisi + rastgele.Next(2, 9) : rastgele.Next(1, 12);
            db.Add(new Odunc(uyeler[i], sonKitap, bugun.AddDays(-gun)));
        }
        db.SaveChanges();
    }
}
