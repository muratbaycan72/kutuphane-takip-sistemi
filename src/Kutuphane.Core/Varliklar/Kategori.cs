namespace Kutuphane.Core.Varliklar;

public class Kategori : Varlik
{
    private string _ad = "";
    public string Ad { get => _ad; set => _ad = Dogrula.Zorunlu(value, "Kategori adı", 50); }
    public string? Aciklama { get; set; }
    public override string ToString() => Ad;
}
