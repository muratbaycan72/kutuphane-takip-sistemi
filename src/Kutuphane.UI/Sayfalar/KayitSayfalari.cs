using System.ComponentModel;
using DevExpress.XtraEditors;
using Kutuphane.Core.Varliklar;
using Kutuphane.UI.Formlar;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI.Sayfalar;

[DesignerCategory("Code")]
public class KitapSayfasi : CrudSayfasi<Kitap>
{
    private readonly Servisler _s;

    public KitapSayfasi(Servisler s) : base("Kitaplar", s.Kitaplar)
    {
        _s = s;
        View.Kolon(nameof(Kitap.Ad), "Kitap", 220);
        View.Kolon(nameof(Kitap.YazarAdi), "Yazar", 160);
        View.Kolon(nameof(Kitap.KategoriAdi), "Kategori");
        View.Kolon(nameof(Kitap.Isbn), "ISBN", 120);
        View.Kolon(nameof(Kitap.YayinYili), "Yayın yılı", 80);
        View.Kolon(nameof(Kitap.ToplamAdet), "Toplam", 70);
        View.Kolon(nameof(Kitap.MusaitAdet), "Rafta", 70);
    }

    protected override XtraForm FormOlustur(Kitap? kayit) => new KitapFormu(_s, kayit);
}

[DesignerCategory("Code")]
public class UyeSayfasi : CrudSayfasi<Uye>
{
    private readonly Servisler _s;

    public UyeSayfasi(Servisler s) : base("Üyeler", s.Uyeler)
    {
        _s = s;
        View.Kolon(nameof(Uye.Numara), "Üye no", 80);
        View.Kolon(nameof(Uye.TamAd), "Ad soyad", 180);
        View.Kolon(nameof(Uye.UyeTuru), "Tür");
        View.Kolon(nameof(Uye.Eposta), "E-posta", 180);
        View.Kolon(nameof(Uye.Telefon), "Telefon", 120);
        View.Kolon(nameof(Uye.EnFazlaOdunc), "Kitap hakkı", 80);
        View.Kolon(nameof(Uye.Aktif), "Aktif", 60);
    }

    protected override XtraForm FormOlustur(Uye? kayit) => new UyeFormu(_s, kayit);
}

[DesignerCategory("Code")]
public class YazarSayfasi : CrudSayfasi<Yazar>
{
    private readonly Servisler _s;

    public YazarSayfasi(Servisler s) : base("Yazarlar", s.Yazarlar)
    {
        _s = s;
        View.Kolon(nameof(Yazar.Ad), "Ad");
        View.Kolon(nameof(Yazar.Soyad), "Soyad");
        View.Kolon(nameof(Yazar.Ulke), "Ülke");
    }

    protected override XtraForm FormOlustur(Yazar? kayit) => new YazarFormu(_s, kayit);
}

[DesignerCategory("Code")]
public class KategoriSayfasi : CrudSayfasi<Kategori>
{
    private readonly Servisler _s;

    public KategoriSayfasi(Servisler s) : base("Kategoriler", s.Kategoriler)
    {
        _s = s;
        View.Kolon(nameof(Kategori.Ad), "Kategori", 150);
        View.Kolon(nameof(Kategori.Aciklama), "Açıklama", 350);
    }

    protected override XtraForm FormOlustur(Kategori? kayit) => new KategoriFormu(_s, kayit);
}
