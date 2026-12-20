using Kutuphane.Core.Istisnalar;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Tests;

public class VarlikTestleri
{
    [Theory]
    [InlineData("9780306406157", true)]
    [InlineData("978-0-306-40615-7", true)]
    [InlineData("9780306406158", false)]
    [InlineData("123", false)]
    [InlineData(null, false)]
    public void Isbn_kontrol_basamagi_dogrulanir(string? isbn, bool gecerli)
    {
        var hata = Record.Exception(() => new Kitap { Isbn = isbn! });
        if (gecerli) Assert.Null(hata); else Assert.IsType<DogrulamaIstisnasi>(hata);
    }

    [Fact]
    public void Gecersiz_degerler_property_tarafindan_reddedilir()
    {
        Assert.Throws<DogrulamaIstisnasi>(() => new Kategori { Ad = "  " });
        Assert.Throws<DogrulamaIstisnasi>(() => new OgrenciUye { Eposta = "gecersiz" });
        Assert.Throws<DogrulamaIstisnasi>(() => new OgrenciUye { Telefon = "123" });
        Assert.Throws<DogrulamaIstisnasi>(() => new Kitap { YayinYili = DateTime.Today.Year + 1 });
        Assert.Throws<DogrulamaIstisnasi>(() => new Kitap { ToplamAdet = 0 });
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(3, 6, 0)]
    [InlineData(5, 10, 6)]
    public void Ceza_uye_turune_gore_hesaplanir(int gun, int ogrenci, int akademisyen)
    {
        Uye o = new OgrenciUye(), a = new AkademisyenUye();
        Assert.Equal(ogrenci, o.CezaHesapla(gun));
        Assert.Equal(akademisyen, a.CezaHesapla(gun));
    }
}
