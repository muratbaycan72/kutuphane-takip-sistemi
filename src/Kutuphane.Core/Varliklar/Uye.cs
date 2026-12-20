namespace Kutuphane.Core.Varliklar;

/// <summary>
/// Kütüphane üyesi. Ödünç kuralları üye türüne göre değiştiği için soyuttur;
/// her tür kendi kurallarını override eder (çok biçimlilik).
/// </summary>
public abstract class Uye : Kisi
{
    private string _numara = "";
    private string _eposta = "";
    private string _telefon = "";

    public string Numara { get => _numara; set => _numara = Dogrula.Zorunlu(value, "Üye numarası", 20); }
    public string Eposta { get => _eposta; set => _eposta = Dogrula.Eposta(value); }
    public string Telefon { get => _telefon; set => _telefon = Dogrula.Telefon(value); }
    public bool Aktif { get; set; } = true;

    public abstract string UyeTuru { get; }
    public abstract int EnFazlaOdunc { get; }
    public abstract int OduncGunSayisi { get; }
    public abstract decimal GunlukCeza { get; }

    public virtual decimal CezaHesapla(int gecikmeGunu) => Math.Max(0, gecikmeGunu) * GunlukCeza;
}

public class OgrenciUye : Uye
{
    public override string UyeTuru => "Öğrenci";
    public override int EnFazlaOdunc => 3;
    public override int OduncGunSayisi => 15;
    public override decimal GunlukCeza => 2m;
}

public class AkademisyenUye : Uye
{
    public const int HosgoruGunu = 3;

    public override string UyeTuru => "Akademisyen";
    public override int EnFazlaOdunc => 10;
    public override int OduncGunSayisi => 30;
    public override decimal GunlukCeza => 3m;

    /// <summary>Akademisyenlerde ilk 3 gecikme günü cezasızdır.</summary>
    public override decimal CezaHesapla(int gecikmeGunu) => base.CezaHesapla(gecikmeGunu - HosgoruGunu);
}
