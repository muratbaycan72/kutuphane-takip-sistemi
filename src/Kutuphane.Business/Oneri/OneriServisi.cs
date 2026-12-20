using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Business.Oneri;

/// <summary>Üyeye uygun ilk stratejiyi seçer ve rafta olan, okumadığı kitapları önerir.</summary>
public class OneriServisi(IDepo<Kitap> kitaplar, IDepo<Odunc> oduncler, IEnumerable<IOneriStratejisi> stratejiler)
{
    private readonly List<IOneriStratejisi> _stratejiler = stratejiler.ToList();

    public List<KitapOnerisi> Oner(int uyeId, int adet = 5)
    {
        var gecmis = oduncler.Listele();
        var okunanlar = gecmis.Where(o => o.UyeId == uyeId).Select(o => o.KitapId).ToHashSet();
        var adaylar = kitaplar.Listele().Where(k => k.MusaitAdet > 0 && !okunanlar.Contains(k.Id)).ToList();

        foreach (var strateji in _stratejiler.Where(s => s.UygunMu(uyeId, gecmis)))
        {
            var sonuc = strateji.Oner(uyeId, adaylar, gecmis, adet);
            if (sonuc.Count > 0) return sonuc;
        }
        return [];
    }
}
