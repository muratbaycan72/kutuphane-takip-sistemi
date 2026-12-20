using Kutuphane.Business.Oneri;
using Kutuphane.Business.Servisler;
using Kutuphane.Core;
using Kutuphane.Core.Varliklar;
using Kutuphane.Data;
using Kutuphane.Data.Depolar;
using Microsoft.Data.Sqlite;

namespace Kutuphane.Tests;

public class SahteSaat(DateTime baslangic) : TimeProvider
{
    public DateTime Simdi { get; set; } = baslangic;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(Simdi, DateTimeKind.Utc));
}

/// <summary>Her test için ayrı, bellekte çalışan gerçek bir SQLite veritabanı.</summary>
public sealed class TestOrtami : IDisposable
{
    private readonly SqliteConnection _acikTut;

    public TestOrtami(bool ornekVeri = false)
    {
        var dize = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        _acikTut = new SqliteConnection(dize);
        _acikTut.Open();
        var fabrika = new ContextFabrikasi(dize);
        VeritabaniHazirlayici.Hazirla(fabrika, ornekVeri);

        KitapDepo = new KitapDeposu(fabrika);
        OduncDepo = new OduncDeposu(fabrika);
        var uyeDepo = new Depo<Uye>(fabrika);
        Kategoriler = new KategoriServisi(new Depo<Kategori>(fabrika), KitapDepo);
        Yazarlar = new YazarServisi(new Depo<Yazar>(fabrika), KitapDepo);
        Kitaplar = new KitapServisi(KitapDepo, OduncDepo);
        Uyeler = new UyeServisi(uyeDepo, OduncDepo);
        Oduncler = new OduncServisi(OduncDepo, uyeDepo, KitapDepo, Saat);
        Oneriler = new OneriServisi(KitapDepo, OduncDepo, [new MlNetOneriStratejisi(), new PopulerlikOneriStratejisi()]);
    }

    public SahteSaat Saat { get; } = new(new DateTime(2026, 3, 2, 10, 0, 0));
    public KitapDeposu KitapDepo { get; }
    public OduncDeposu OduncDepo { get; }
    public KategoriServisi Kategoriler { get; }
    public YazarServisi Yazarlar { get; }
    public KitapServisi Kitaplar { get; }
    public UyeServisi Uyeler { get; }
    public OduncServisi Oduncler { get; }
    public OneriServisi Oneriler { get; }

    public static string Isbn(int sira)
    {
        var govde = $"978111{sira:D6}";
        return govde + Dogrula.IsbnKontrolBasamagi(govde);
    }

    public Kitap KitapEkle(int sira, int adet = 1)
    {
        var kategori = Kategoriler.Listele().FirstOrDefault();
        if (kategori == null) Kategoriler.Kaydet(kategori = new Kategori { Ad = "Genel" });
        var yazar = Yazarlar.Listele().FirstOrDefault();
        if (yazar == null) Yazarlar.Kaydet(yazar = new Yazar { Ad = "Test", Soyad = "Yazar", Ulke = "Türkiye" });
        var kitap = new Kitap
        {
            Ad = $"Kitap {sira}", Isbn = Isbn(sira), YayinYili = 2000, ToplamAdet = adet,
            YazarId = yazar.Id, KategoriId = kategori.Id
        };
        Kitaplar.Kaydet(kitap);
        return kitap;
    }

    public T UyeEkle<T>(string numara) where T : Uye, new()
    {
        var uye = new T { Ad = "Test", Soyad = "Üye", Numara = numara, Eposta = "test@example.com", Telefon = "05550000000" };
        Uyeler.Kaydet(uye);
        return uye;
    }

    public void Dispose() => _acikTut.Dispose();
}
