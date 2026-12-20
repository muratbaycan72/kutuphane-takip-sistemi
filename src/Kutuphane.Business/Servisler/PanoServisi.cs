using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Business.Servisler;

public record KategoriSayisi(string Kategori, int Adet);

public record PanoOzeti(int KitapSayisi, int AktifUyeSayisi, int OduncteSayisi, int GecikenSayisi,
    decimal BekleyenCeza, List<KategoriSayisi> KategoriDagilimi);

public class PanoServisi(IDepo<Kitap> kitaplar, IDepo<Uye> uyeler, IDepo<Odunc> oduncler, TimeProvider? saat = null)
{
    public PanoOzeti Ozetle()
    {
        var bugun = (saat ?? TimeProvider.System).GetLocalNow().Date;
        var kayitlar = oduncler.Listele();
        return new PanoOzeti(
            kitaplar.Listele().Count,
            uyeler.Listele(u => u.Aktif).Count,
            kayitlar.Count(o => !o.IadeEdildi),
            kayitlar.Count(o => o.GeciktiMi(bugun)),
            kayitlar.Where(o => o.OdenmemisCezaVar).Sum(o => o.CezaTutari),
            kayitlar.GroupBy(o => o.Kitap!.KategoriAdi)
                .Select(g => new KategoriSayisi(g.Key, g.Count()))
                .OrderByDescending(k => k.Adet).ToList());
    }
}
