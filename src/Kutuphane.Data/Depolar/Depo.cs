using System.Linq.Expressions;
using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Varliklar;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Data.Depolar;

/// <summary>Bütün varlıklar için ortak CRUD (generic repository).</summary>
public class Depo<T>(IDbContextFactory<KutuphaneContext> fabrika) : IDepo<T> where T : Varlik
{
    /// <summary>Alt sınıflar ilişkili tabloları eklemek için override eder.</summary>
    protected virtual IQueryable<T> Sorgu(KutuphaneContext db) => db.Set<T>();

    public List<T> Listele(Expression<Func<T, bool>>? kosul = null)
    {
        using var db = fabrika.CreateDbContext();
        var sorgu = Sorgu(db).AsNoTracking();
        if (kosul != null) sorgu = sorgu.Where(kosul);
        return sorgu.ToList();
    }

    public T? Getir(int id)
    {
        using var db = fabrika.CreateDbContext();
        return db.Set<T>().AsNoTracking().FirstOrDefault(x => x.Id == id);
    }

    public bool VarMi(Expression<Func<T, bool>> kosul)
    {
        using var db = fabrika.CreateDbContext();
        return db.Set<T>().Any(kosul);
    }

    public void Ekle(T varlik) => Kaydet(varlik, EntityState.Added);
    public void Guncelle(T varlik) => Kaydet(varlik, EntityState.Modified);
    public void Sil(T varlik) => Kaydet(varlik, EntityState.Deleted);

    private void Kaydet(T varlik, EntityState durum)
    {
        using var db = fabrika.CreateDbContext();
        // Entry().State yalnızca bu nesneyi işaretler, bağlı nesnelere dokunmaz.
        db.Entry(varlik).State = durum;
        db.SaveChanges();
    }
}

public class KitapDeposu(IDbContextFactory<KutuphaneContext> fabrika) : Depo<Kitap>(fabrika)
{
    protected override IQueryable<Kitap> Sorgu(KutuphaneContext db) =>
        db.Kitaplar.Include(k => k.Yazar).Include(k => k.Kategori).Include(k => k.Oduncler);
}

public class OduncDeposu(IDbContextFactory<KutuphaneContext> fabrika) : Depo<Odunc>(fabrika)
{
    protected override IQueryable<Odunc> Sorgu(KutuphaneContext db) =>
        db.Oduncler.Include(o => o.Uye).Include(o => o.Kitap!).ThenInclude(k => k.Kategori);
}
