using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Istisnalar;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Business.Servisler;

/// <summary>
/// Ortak CRUD akışı (Template Method): sıra burada sabittir, kuralları alt sınıflar belirler.
/// </summary>
public abstract class CrudServisi<T>(IDepo<T> depo) where T : Varlik
{
    protected IDepo<T> Depo { get; } = depo;

    public virtual List<T> Listele() => Depo.Listele();

    public T Getir(int id) => Depo.Getir(id) ?? throw new IsKuraliIstisnasi("Kayıt bulunamadı. Listeyi yenileyin.");

    public void Kaydet(T varlik)
    {
        KaydetmedenOnce(varlik);
        if (varlik.Id == 0) Depo.Ekle(varlik);
        else Depo.Guncelle(varlik);
    }

    public void Sil(int id)
    {
        var varlik = Getir(id);
        SilmedenOnce(varlik);
        Depo.Sil(varlik);
    }

    protected abstract void KaydetmedenOnce(T varlik);
    protected abstract void SilmedenOnce(T varlik);

    protected static void Engelle(bool kosul, string mesaj)
    {
        if (kosul) throw new IsKuraliIstisnasi(mesaj);
    }
}
