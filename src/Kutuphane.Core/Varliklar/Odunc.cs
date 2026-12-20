using Kutuphane.Core.Istisnalar;

namespace Kutuphane.Core.Varliklar;

/// <summary>Bir kitabın bir üyeye verilmesi. Durumu yalnızca kendi metotlarıyla değişir.</summary>
public class Odunc : Varlik
{
    private Odunc() { } // EF Core için

    public Odunc(Uye uye, Kitap kitap, DateTime tarih)
    {
        UyeId = uye.Id;
        KitapId = kitap.Id;
        OduncTarihi = tarih.Date;
        SonTeslimTarihi = tarih.Date.AddDays(uye.OduncGunSayisi);
    }

    public int KitapId { get; private set; }
    public Kitap? Kitap { get; private set; }
    public int UyeId { get; private set; }
    public Uye? Uye { get; private set; }

    public DateTime OduncTarihi { get; private set; }
    public DateTime SonTeslimTarihi { get; private set; }
    public DateTime? IadeTarihi { get; private set; }
    public decimal CezaTutari { get; private set; }
    public bool CezaOdendi { get; private set; }

    public bool IadeEdildi => IadeTarihi.HasValue;
    public bool OdenmemisCezaVar => CezaTutari > 0 && !CezaOdendi;

    public int GecikmeGunu(DateTime bugun) =>
        Math.Max(0, ((IadeTarihi ?? bugun).Date - SonTeslimTarihi).Days);

    public bool GeciktiMi(DateTime bugun) => !IadeEdildi && GecikmeGunu(bugun) > 0;

    /// <summary>İadeyi kaydeder; ceza hesabını üyenin türüne bırakır.</summary>
    public void IadeEt(DateTime tarih)
    {
        if (IadeEdildi) throw new IsKuraliIstisnasi("Bu kitap zaten iade edilmiş.");
        if (tarih.Date < OduncTarihi) throw new DogrulamaIstisnasi("İade tarihi ödünç tarihinden önce olamaz.");
        var uye = Uye ?? throw new InvalidOperationException("Üye bilgisi yüklenmeden iade yapılamaz.");
        IadeTarihi = tarih.Date;
        CezaTutari = uye.CezaHesapla(GecikmeGunu(tarih));
    }

    public void CezayiTahsilEt()
    {
        if (!OdenmemisCezaVar) throw new IsKuraliIstisnasi("Bu kayıtta ödenmemiş ceza yok.");
        CezaOdendi = true;
    }

    public string KitapAdi => Kitap?.Ad ?? "";
    public string UyeAdi => Uye?.TamAd ?? "";
    public string Durum => !IadeEdildi
        ? GeciktiMi(DateTime.Today) ? "Gecikti" : "Üyede"
        : OdenmemisCezaVar ? "Ceza bekliyor" : "İade edildi";
}
