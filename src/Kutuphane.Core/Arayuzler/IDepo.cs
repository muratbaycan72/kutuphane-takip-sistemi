using System.Linq.Expressions;
using Kutuphane.Core.Varliklar;

namespace Kutuphane.Core.Arayuzler;

/// <summary>Veri erişim sözleşmesi. İş katmanı EF Core'u değil yalnızca bu arayüzü bilir.</summary>
public interface IDepo<T> where T : Varlik
{
    /// <summary>Kayıtları ilişkili verileriyle birlikte, izlenmeden (no-tracking) getirir.</summary>
    List<T> Listele(Expression<Func<T, bool>>? kosul = null);

    /// <summary>Düzenlenecek tek kaydı ilişkileri olmadan getirir.</summary>
    T? Getir(int id);

    bool VarMi(Expression<Func<T, bool>> kosul);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);
}
