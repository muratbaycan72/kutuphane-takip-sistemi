using Kutuphane.Core.Varliklar;

namespace Kutuphane.Core.Arayuzler;

public record KitapOnerisi(Kitap Kitap, float Puan, string Yontem)
{
    public string KitapAdi => Kitap.Ad;
    public string YazarAdi => Kitap.YazarAdi;
    public string KategoriAdi => Kitap.KategoriAdi;
    public int MusaitAdet => Kitap.MusaitAdet;
}

/// <summary>Kitap öneren algoritmaların ortak arayüzü (Strategy deseni).</summary>
public interface IOneriStratejisi
{
    string Ad { get; }

    /// <summary>Bu üye için yeterli veri var mı?</summary>
    bool UygunMu(int uyeId, IReadOnlyList<Odunc> gecmis);

    List<KitapOnerisi> Oner(int uyeId, IReadOnlyList<Kitap> adaylar, IReadOnlyList<Odunc> gecmis, int adet);
}
