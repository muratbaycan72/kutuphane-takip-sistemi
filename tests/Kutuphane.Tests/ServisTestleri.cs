using Kutuphane.Core.Istisnalar;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Tests;

public class ServisTestleri : IDisposable
{
    private readonly TestOrtami _o = new();
    public void Dispose() => _o.Dispose();

    [Fact]
    public void Kitap_eklenir_guncellenir_silinir()
    {
        var kitap = _o.KitapEkle(1);
        var duzenlenen = _o.Kitaplar.Getir(kitap.Id);
        duzenlenen.Ad = "Yeni Ad";
        _o.Kitaplar.Kaydet(duzenlenen);
        Assert.Equal("Yeni Ad", Assert.Single(_o.Kitaplar.Listele()).Ad);

        _o.Kitaplar.Sil(kitap.Id);
        Assert.Empty(_o.Kitaplar.Listele());
    }

    [Fact]
    public void Ayni_isbn_numara_ve_kategori_reddedilir()
    {
        var kitap = _o.KitapEkle(1);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.KitapEkle(1));
        _o.UyeEkle<OgrenciUye>("O1");
        Assert.Throws<IsKuraliIstisnasi>(() => _o.UyeEkle<AkademisyenUye>("O1"));
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kategoriler.Kaydet(new Kategori { Ad = "GENEL" }));
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kategoriler.Sil(kitap.KategoriId));
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Yazarlar.Sil(kitap.YazarId));
    }

    [Fact]
    public void Uye_turu_veritabanindan_dogru_sinifla_gelir()
    {
        var id = _o.UyeEkle<AkademisyenUye>("A1").Id;
        Assert.IsType<AkademisyenUye>(_o.Uyeler.Getir(id));
    }

    [Fact]
    public void Odunc_ve_iade_stogu_degistirir()
    {
        var kitap = _o.KitapEkle(1);
        var uye = _o.UyeEkle<OgrenciUye>("O1");
        var odunc = _o.Oduncler.OduncVer(uye.Id, kitap.Id);
        Assert.Equal(0, _o.Kitaplar.Listele()[0].MusaitAdet);
        Assert.Equal(new DateTime(2026, 3, 17), odunc.SonTeslimTarihi);

        var digeri = _o.UyeEkle<OgrenciUye>("O2");
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Oduncler.OduncVer(digeri.Id, kitap.Id));

        Assert.Equal(0, _o.Oduncler.IadeAl(odunc.Id).CezaTutari);
        Assert.Equal(1, _o.Kitaplar.Listele()[0].MusaitAdet);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Oduncler.IadeAl(odunc.Id));
    }

    [Fact]
    public void Ogrenci_en_fazla_uc_kitap_alir()
    {
        var uye = _o.UyeEkle<OgrenciUye>("O1");
        for (var i = 1; i <= 3; i++) _o.Oduncler.OduncVer(uye.Id, _o.KitapEkle(i).Id);
        var dorduncu = _o.KitapEkle(4);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Oduncler.OduncVer(uye.Id, dorduncu.Id));
    }

    [Fact]
    public void Gecikme_ve_odenmemis_ceza_yeni_oduncu_engeller()
    {
        var uye = _o.UyeEkle<OgrenciUye>("O1");
        var ilk = _o.Oduncler.OduncVer(uye.Id, _o.KitapEkle(1).Id);
        var ikinci = _o.KitapEkle(2);

        _o.Saat.Simdi = _o.Saat.Simdi.AddDays(20); // 5 gün gecikme
        Assert.Single(_o.Oduncler.Gecikenler());
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Oduncler.OduncVer(uye.Id, ikinci.Id));

        Assert.Equal(10m, _o.Oduncler.IadeAl(ilk.Id).CezaTutari);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Oduncler.OduncVer(uye.Id, ikinci.Id));

        _o.Oduncler.CezaTahsilEt(ilk.Id);
        _o.Oduncler.OduncVer(uye.Id, ikinci.Id);
        Assert.Equal(2, _o.Oduncler.Listele().Count);
    }

    [Fact]
    public void Pasif_uyeye_verilmez_ve_gecmisi_olan_silinmez()
    {
        var kitap = _o.KitapEkle(1, adet: 2);
        var uye = _o.UyeEkle<OgrenciUye>("O1");
        _o.Oduncler.OduncVer(uye.Id, kitap.Id);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Uyeler.Sil(uye.Id));
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kitaplar.Sil(kitap.Id));

        var pasif = _o.UyeEkle<OgrenciUye>("O2");
        pasif.Aktif = false;
        _o.Uyeler.Kaydet(pasif);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Oduncler.OduncVer(pasif.Id, kitap.Id));
    }
}
