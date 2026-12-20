using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Kutuphane.Core.Varliklar;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI.Formlar;

[DesignerCategory("Code")]
public class KategoriFormu : DuzenlemeFormu
{
    private readonly Servisler _s;
    private readonly Kategori _kayit;
    private readonly TextEdit _ad, _aciklama;

    public KategoriFormu(Servisler s, Kategori? kayit) : base(kayit == null ? "Yeni kategori" : "Kategoriyi düzenle")
    {
        _s = s;
        _kayit = kayit ?? new Kategori();
        _ad = AlanEkle("Ad", new TextEdit { Text = _kayit.Ad });
        _aciklama = AlanEkle("Açıklama", new TextEdit { Text = _kayit.Aciklama });
    }

    protected override void Kaydet()
    {
        _kayit.Ad = _ad.Text;
        _kayit.Aciklama = string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text.Trim();
        _s.Kategoriler.Kaydet(_kayit);
    }
}

[DesignerCategory("Code")]
public class YazarFormu : DuzenlemeFormu
{
    private readonly Servisler _s;
    private readonly Yazar _kayit;
    private readonly TextEdit _ad, _soyad, _ulke;

    public YazarFormu(Servisler s, Yazar? kayit) : base(kayit == null ? "Yeni yazar" : "Yazarı düzenle")
    {
        _s = s;
        _kayit = kayit ?? new Yazar();
        _ad = AlanEkle("Ad", new TextEdit { Text = _kayit.Ad });
        _soyad = AlanEkle("Soyad", new TextEdit { Text = _kayit.Soyad });
        _ulke = AlanEkle("Ülke", new TextEdit { Text = _kayit.Ulke });
    }

    protected override void Kaydet()
    {
        _kayit.Ad = _ad.Text;
        _kayit.Soyad = _soyad.Text;
        _kayit.Ulke = _ulke.Text;
        _s.Yazarlar.Kaydet(_kayit);
    }
}

[DesignerCategory("Code")]
public class KitapFormu : DuzenlemeFormu
{
    private readonly Servisler _s;
    private readonly Kitap _kayit;
    private readonly TextEdit _ad, _isbn;
    private readonly LookUpEdit _yazar, _kategori;
    private readonly SpinEdit _yil, _adet;

    public KitapFormu(Servisler s, Kitap? kayit) : base(kayit == null ? "Yeni kitap" : "Kitabı düzenle")
    {
        _s = s;
        _kayit = kayit ?? new Kitap();
        _ad = AlanEkle("Kitap adı", new TextEdit { Text = _kayit.Ad });
        _isbn = AlanEkle("ISBN (13 hane)", new TextEdit { Text = _kayit.Isbn });
        _yazar = AlanEkle("Yazar", Bilesenler.Secim(s.Yazarlar.Listele(), nameof(Yazar.TamAd), (nameof(Yazar.TamAd), "Yazar"), (nameof(Yazar.Ulke), "Ülke")));
        _kategori = AlanEkle("Kategori", Bilesenler.Secim(s.Kategoriler.Listele(), nameof(Kategori.Ad), (nameof(Kategori.Ad), "Kategori")));
        _yil = AlanEkle("Yayın yılı", SayiAlani(kayit?.YayinYili ?? DateTime.Today.Year));
        _adet = AlanEkle("Toplam adet", SayiAlani(_kayit.ToplamAdet));
        if (kayit == null) return;
        _yazar.EditValue = kayit.YazarId;
        _kategori.EditValue = kayit.KategoriId;
    }

    protected override void Kaydet()
    {
        _kayit.Ad = _ad.Text;
        _kayit.Isbn = _isbn.Text;
        _kayit.YazarId = _yazar.SeciliId();
        _kayit.KategoriId = _kategori.SeciliId();
        _kayit.YayinYili = (int)_yil.Value;
        _kayit.ToplamAdet = (int)_adet.Value;
        _s.Kitaplar.Kaydet(_kayit);
    }

    private static SpinEdit SayiAlani(int deger)
    {
        var alan = new SpinEdit();
        alan.Properties.IsFloatValue = false;
        alan.Properties.MinValue = 0;
        alan.Properties.MaxValue = 9999;
        alan.EditValue = deger;
        return alan;
    }
}

[DesignerCategory("Code")]
public class UyeFormu : DuzenlemeFormu
{
    private readonly Servisler _s;
    private readonly Uye? _kayit;
    private readonly ComboBoxEdit _tur = new();
    private readonly TextEdit _numara, _ad, _soyad, _eposta, _telefon;
    private readonly CheckEdit _aktif;

    public UyeFormu(Servisler s, Uye? kayit) : base(kayit == null ? "Yeni üye" : "Üyeyi düzenle")
    {
        _s = s;
        _kayit = kayit;
        _tur.Properties.Items.AddRange(new[] { "Öğrenci", "Akademisyen" });
        _tur.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _tur.EditValue = kayit?.UyeTuru ?? "Öğrenci";
        _tur.Enabled = kayit == null; // tür, nesnenin sınıfını belirler; sonradan değişmez
        AlanEkle("Üye türü", _tur);
        _numara = AlanEkle("Üye numarası", new TextEdit { Text = kayit?.Numara });
        _ad = AlanEkle("Ad", new TextEdit { Text = kayit?.Ad });
        _soyad = AlanEkle("Soyad", new TextEdit { Text = kayit?.Soyad });
        _eposta = AlanEkle("E-posta", new TextEdit { Text = kayit?.Eposta });
        _telefon = AlanEkle("Telefon", new TextEdit { Text = kayit?.Telefon });
        _aktif = AlanEkle(" ", new CheckEdit { Text = "Aktif üye", Checked = kayit?.Aktif ?? true });
    }

    protected override void Kaydet()
    {
        Uye uye = _kayit ?? (_tur.Text == "Akademisyen" ? new AkademisyenUye() : new OgrenciUye());
        uye.Numara = _numara.Text;
        uye.Ad = _ad.Text;
        uye.Soyad = _soyad.Text;
        uye.Eposta = _eposta.Text;
        uye.Telefon = _telefon.Text;
        uye.Aktif = _aktif.Checked;
        _s.Uyeler.Kaydet(uye);
    }
}

[DesignerCategory("Code")]
public class OduncFormu : DuzenlemeFormu
{
    private readonly Servisler _s;
    private readonly LookUpEdit _uye, _kitap;

    public OduncFormu(Servisler s) : base("Ödünç ver", "Ödünç ver")
    {
        _s = s;
        _uye = AlanEkle("Üye", Bilesenler.Secim(s.Uyeler.Listele().Where(u => u.Aktif).ToList(), nameof(Uye.TamAd),
            (nameof(Uye.TamAd), "Ad soyad"), (nameof(Uye.Numara), "Üye no"), (nameof(Uye.UyeTuru), "Tür")));
        _kitap = AlanEkle("Kitap", Bilesenler.Secim(s.Kitaplar.Listele().Where(k => k.MusaitAdet > 0).ToList(), nameof(Kitap.Ad),
            (nameof(Kitap.Ad), "Kitap"), (nameof(Kitap.YazarAdi), "Yazar"), (nameof(Kitap.MusaitAdet), "Rafta")));
    }

    protected override void Kaydet() => _s.Oduncler.OduncVer(_uye.SeciliId(), _kitap.SeciliId());
}
