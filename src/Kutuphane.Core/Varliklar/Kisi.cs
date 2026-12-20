namespace Kutuphane.Core.Varliklar;

/// <summary>Yazar ve üyelerin ortak özellikleri.</summary>
public abstract class Kisi : Varlik
{
    private string _ad = "";
    private string _soyad = "";

    public string Ad { get => _ad; set => _ad = Dogrula.Zorunlu(value, "Ad", 50); }
    public string Soyad { get => _soyad; set => _soyad = Dogrula.Zorunlu(value, "Soyad", 50); }

    public virtual string TamAd => $"{Ad} {Soyad}";
    public override string ToString() => TamAd;
}

public class Yazar : Kisi
{
    private string _ulke = "";
    public string Ulke { get => _ulke; set => _ulke = Dogrula.Zorunlu(value, "Ülke", 50); }
}
