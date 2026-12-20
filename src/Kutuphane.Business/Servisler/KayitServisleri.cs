using System.Globalization;
using Kutuphane.Core;
using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Business.Servisler;

public class KategoriServisi(IDepo<Kategori> depo, IDepo<Kitap> kitaplar) : CrudServisi<Kategori>(depo)
{
    private static readonly StringComparer Turkce = StringComparer.Create(new CultureInfo("tr-TR"), ignoreCase: true);

    protected override void KaydetmedenOnce(Kategori k)
    {
        Dogrula.Zorunlu(k.Ad, "Kategori adı", 50);
        Engelle(Depo.Listele().Any(x => x.Id != k.Id && Turkce.Equals(x.Ad, k.Ad)), "Bu adda bir kategori zaten var.");
    }

    protected override void SilmedenOnce(Kategori k) =>
        Engelle(kitaplar.VarMi(x => x.KategoriId == k.Id), "Bu kategoride kitaplar var; önce onları taşıyın.");
}

public class YazarServisi(IDepo<Yazar> depo, IDepo<Kitap> kitaplar) : CrudServisi<Yazar>(depo)
{
    protected override void KaydetmedenOnce(Yazar y)
    {
        Dogrula.Zorunlu(y.Ad, "Ad");
        Dogrula.Zorunlu(y.Soyad, "Soyad");
    }

    protected override void SilmedenOnce(Yazar y) =>
        Engelle(kitaplar.VarMi(x => x.YazarId == y.Id), "Bu yazarın kayıtlı kitapları var; yazar silinemez.");
}

public class KitapServisi(IDepo<Kitap> depo, IDepo<Odunc> oduncler) : CrudServisi<Kitap>(depo)
{
    protected override void KaydetmedenOnce(Kitap k)
    {
        Dogrula.Zorunlu(k.Ad, "Kitap adı");
        Dogrula.Isbn(k.Isbn);
        Dogrula.Secim(k.YazarId, "Yazar");
        Dogrula.Secim(k.KategoriId, "Kategori");
        Engelle(Depo.VarMi(x => x.Isbn == k.Isbn && x.Id != k.Id), "Bu ISBN başka bir kitaba ait.");

        var disarida = oduncler.Listele(o => o.KitapId == k.Id && o.IadeTarihi == null).Count;
        Engelle(k.ToplamAdet < disarida, $"Bu kitabın {disarida} kopyası üyelerde; toplam adet bundan az olamaz.");
    }

    protected override void SilmedenOnce(Kitap k) =>
        Engelle(oduncler.VarMi(o => o.KitapId == k.Id), "Bu kitabın ödünç geçmişi var; kitap silinemez.");
}

public class UyeServisi(IDepo<Uye> depo, IDepo<Odunc> oduncler) : CrudServisi<Uye>(depo)
{
    protected override void KaydetmedenOnce(Uye u)
    {
        Dogrula.Zorunlu(u.Ad, "Ad");
        Dogrula.Zorunlu(u.Soyad, "Soyad");
        Dogrula.Zorunlu(u.Numara, "Üye numarası");
        Dogrula.Eposta(u.Eposta);
        Dogrula.Telefon(u.Telefon);
        Engelle(Depo.VarMi(x => x.Numara == u.Numara && x.Id != u.Id), "Bu üye numarası kullanılıyor.");
    }

    protected override void SilmedenOnce(Uye u) =>
        Engelle(oduncler.VarMi(o => o.UyeId == u.Id), "Üyenin ödünç geçmişi var. Silmek yerine üyeyi pasif yapın.");
}
