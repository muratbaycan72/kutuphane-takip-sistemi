using Kutuphane.Core.Varliklar;
using Xunit.Abstractions;

namespace Kutuphane.Tests;

public class OneriTestleri(ITestOutputHelper cikti) : IDisposable
{
    private readonly TestOrtami _o = new(ornekVeri: true);
    public void Dispose() => _o.Dispose();

    [Fact]
    public void Ornek_veri_tutarlidir()
    {
        Assert.Equal(30, _o.Kitaplar.Listele().Count);
        Assert.All(_o.Kitaplar.Listele(), k => Assert.InRange(k.MusaitAdet, 0, k.ToplamAdet));
        Assert.Contains(_o.OduncDepo.Listele(), x => x.GeciktiMi(DateTime.Today));
    }

    [Fact]
    public void Yeni_uyeye_populer_kitaplar_onerilir()
    {
        var uye = _o.UyeEkle<OgrenciUye>("YENI");
        var sonuc = _o.Oneriler.Oner(uye.Id);
        Assert.Equal(5, sonuc.Count);
        Assert.All(sonuc, s => Assert.Equal("En çok okunanlar", s.Yontem));
    }

    /// <summary>Öneriler rastgele seçimden belirgin biçimde daha isabetli olmalı.</summary>
    [Fact]
    public void Model_uyenin_sevdigi_kategorileri_rastgeleden_iyi_bulur()
    {
        var gecmis = _o.OduncDepo.Listele();
        var kitaplar = _o.Kitaplar.Listele();
        double model = 0, rastgele = 0;
        var uyeler = _o.Uyeler.Listele();
        foreach (var uye in uyeler)
        {
            var okunan = gecmis.Where(x => x.UyeId == uye.Id).ToList();
            var favoriler = okunan.GroupBy(x => x.Kitap!.KategoriId).OrderByDescending(g => g.Count()).Take(2).Select(g => g.Key).ToHashSet();
            var okunanIdler = okunan.Select(x => x.KitapId).ToHashSet();
            var adaylar = kitaplar.Where(k => k.MusaitAdet > 0 && !okunanIdler.Contains(k.Id)).ToList();

            var oneriler = _o.Oneriler.Oner(uye.Id, 3);
            Assert.All(oneriler, x => Assert.DoesNotContain(x.Kitap.Id, okunanIdler));
            Assert.All(oneriler, x => Assert.Equal("ML.NET matris ayrıştırma", x.Yontem));
            model += oneriler.Count(x => favoriler.Contains(x.Kitap.KategoriId)) / 3.0;
            rastgele += adaylar.Count(k => favoriler.Contains(k.KategoriId)) / (double)adaylar.Count;
        }
        cikti.WriteLine($"Favori kategori isabeti: model %{100 * model / uyeler.Count:F0}, rastgele %{100 * rastgele / uyeler.Count:F0}");
        Assert.True(model > rastgele * 2);
    }
}
