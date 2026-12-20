namespace Kutuphane.Core.Varliklar;

/// <summary>Veritabanında saklanan her nesnenin ortak atası.</summary>
public abstract class Varlik
{
    // private set: kimliği yalnızca EF Core atar, dışarıdan değiştirilemez.
    public int Id { get; private set; }
    public DateTime OlusturmaTarihi { get; private set; } = DateTime.Now;
}
