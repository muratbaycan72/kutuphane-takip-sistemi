namespace Kutuphane.Core.Varliklar;

public class Kitap : Varlik
{
    private readonly List<Odunc> _oduncler = [];
    private string _ad = "";
    private string _isbn = "";
    private int _yayinYili;
    private int _toplamAdet = 1;
    private int _yazarId;
    private int _kategoriId;

    public string Ad { get => _ad; set => _ad = Dogrula.Zorunlu(value, "Kitap adı"); }
    public string Isbn { get => _isbn; set => _isbn = Dogrula.Isbn(value); }
    public int YayinYili { get => _yayinYili; set => _yayinYili = Dogrula.Aralik(value, 1000, DateTime.Today.Year, "Yayın yılı"); }
    public int ToplamAdet { get => _toplamAdet; set => _toplamAdet = Dogrula.Aralik(value, 1, 1000, "Adet"); }

    public int YazarId { get => _yazarId; set => _yazarId = Dogrula.Secim(value, "Yazar"); }
    public Yazar? Yazar { get; private set; }
    public int KategoriId { get => _kategoriId; set => _kategoriId = Dogrula.Secim(value, "Kategori"); }
    public Kategori? Kategori { get; private set; }

    /// <summary>Dışarıya salt okunur açılır; ödünç kaydı yalnızca OduncServisi üzerinden eklenir.</summary>
    public IReadOnlyCollection<Odunc> Oduncler => _oduncler;

    // Saklanmaz, hesaplanır: ayrı bir stok sayacının ödünç kayıtlarıyla çelişmesi önlenir.
    public int OduncAdet => _oduncler.Count(o => !o.IadeEdildi);
    public int MusaitAdet => ToplamAdet - OduncAdet;

    public string YazarAdi => Yazar?.TamAd ?? "";
    public string KategoriAdi => Kategori?.Ad ?? "";
    public override string ToString() => Ad;
}
