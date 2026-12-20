using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Istisnalar;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Business.Servisler;

/// <summary>Ödünç verme, iade ve ceza kuralları.</summary>
public class OduncServisi(IDepo<Odunc> oduncler, IDepo<Uye> uyeler, IDepo<Kitap> kitaplar, TimeProvider? saat = null)
{
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;
    private DateTime Bugun => _saat.GetLocalNow().Date;

    public List<Odunc> Listele() => oduncler.Listele().OrderByDescending(o => o.OduncTarihi).ToList();

    public List<Odunc> Gecikenler() =>
        oduncler.Listele(o => o.IadeTarihi == null).Where(o => o.GeciktiMi(Bugun)).OrderBy(o => o.SonTeslimTarihi).ToList();

    public Odunc OduncVer(int uyeId, int kitapId)
    {
        var uye = uyeler.Getir(uyeId) ?? throw new DogrulamaIstisnasi("Üye seçilmelidir.");
        var kitap = kitaplar.Listele(k => k.Id == kitapId).FirstOrDefault()
                    ?? throw new DogrulamaIstisnasi("Kitap seçilmelidir.");
        var kayitlar = oduncler.Listele(o => o.UyeId == uyeId);
        var acik = kayitlar.Where(o => !o.IadeEdildi).ToList();

        if (!uye.Aktif) throw new IsKuraliIstisnasi("Pasif üyeye kitap verilemez.");
        if (acik.Any(o => o.GeciktiMi(Bugun))) throw new IsKuraliIstisnasi("Üyenin gecikmiş kitabı var; önce iade etmeli.");
        if (kayitlar.Any(o => o.OdenmemisCezaVar)) throw new IsKuraliIstisnasi("Üyenin ödenmemiş cezası var.");
        if (acik.Any(o => o.KitapId == kitapId)) throw new IsKuraliIstisnasi("Bu kitap zaten üyede.");
        if (acik.Count >= uye.EnFazlaOdunc)
            throw new IsKuraliIstisnasi($"{uye.UyeTuru} üye en fazla {uye.EnFazlaOdunc} kitap alabilir.");
        if (kitap.MusaitAdet < 1) throw new IsKuraliIstisnasi("Kitabın rafta kopyası yok.");

        var odunc = new Odunc(uye, kitap, Bugun);
        oduncler.Ekle(odunc);
        return odunc;
    }

    /// <summary>Kitabı iade alır; oluşan ceza <see cref="Odunc.CezaTutari"/> içindedir.</summary>
    public Odunc IadeAl(int oduncId)
    {
        var odunc = Bul(oduncId);
        odunc.IadeEt(Bugun);
        oduncler.Guncelle(odunc);
        return odunc;
    }

    public void CezaTahsilEt(int oduncId)
    {
        var odunc = Bul(oduncId);
        odunc.CezayiTahsilEt();
        oduncler.Guncelle(odunc);
    }

    private Odunc Bul(int id) =>
        oduncler.Listele(o => o.Id == id).FirstOrDefault() ?? throw new IsKuraliIstisnasi("Ödünç kaydı bulunamadı.");
}
