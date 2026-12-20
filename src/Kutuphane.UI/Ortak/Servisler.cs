using Kutuphane.Business.Oneri;
using Kutuphane.Business.Servisler;
using Kutuphane.Core.Varliklar;
using Kutuphane.Data;
using Kutuphane.Data.Depolar;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.UI.Ortak;

/// <summary>
/// Composition root: somut sınıflar yalnızca burada birbirine bağlanır.
/// Formlar veri katmanını değil, buradaki servisleri kullanır.
/// </summary>
public class Servisler
{
    public Servisler(IDbContextFactory<KutuphaneContext> fabrika)
    {
        var kitaplar = new KitapDeposu(fabrika);
        var oduncler = new OduncDeposu(fabrika);
        var uyeler = new Depo<Uye>(fabrika);

        Kategoriler = new KategoriServisi(new Depo<Kategori>(fabrika), kitaplar);
        Yazarlar = new YazarServisi(new Depo<Yazar>(fabrika), kitaplar);
        Kitaplar = new KitapServisi(kitaplar, oduncler);
        Uyeler = new UyeServisi(uyeler, oduncler);
        Oduncler = new OduncServisi(oduncler, uyeler, kitaplar);
        Pano = new PanoServisi(kitaplar, uyeler, oduncler);
        Oneriler = new OneriServisi(kitaplar, oduncler, [new MlNetOneriStratejisi(), new PopulerlikOneriStratejisi()]);
    }

    public KategoriServisi Kategoriler { get; }
    public YazarServisi Yazarlar { get; }
    public KitapServisi Kitaplar { get; }
    public UyeServisi Uyeler { get; }
    public OduncServisi Oduncler { get; }
    public PanoServisi Pano { get; }
    public OneriServisi Oneriler { get; }
}
