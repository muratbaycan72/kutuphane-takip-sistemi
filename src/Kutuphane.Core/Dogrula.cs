using System.Net.Mail;
using Kutuphane.Core.Istisnalar;

namespace Kutuphane.Core;

/// <summary>Varlık property'lerinin ortak doğrulama kuralları.</summary>
public static class Dogrula
{
    public static string Zorunlu(string? deger, string alan, int enFazla = 150)
    {
        var temiz = deger?.Trim() ?? "";
        if (temiz.Length == 0) throw new DogrulamaIstisnasi($"{alan} boş bırakılamaz.");
        if (temiz.Length > enFazla) throw new DogrulamaIstisnasi($"{alan} en fazla {enFazla} karakter olabilir.");
        return temiz;
    }

    public static int Aralik(int deger, int enAz, int enFazla, string alan) =>
        deger >= enAz && deger <= enFazla
            ? deger
            : throw new DogrulamaIstisnasi($"{alan} {enAz} ile {enFazla} arasında olmalıdır.");

    public static int Secim(int id, string alan) =>
        id > 0 ? id : throw new DogrulamaIstisnasi($"{alan} seçilmelidir.");

    public static string Eposta(string? deger)
    {
        var temiz = Zorunlu(deger, "E-posta");
        return MailAddress.TryCreate(temiz, out var adres) && adres.Address == temiz && adres.Host.Contains('.')
            ? temiz
            : throw new DogrulamaIstisnasi("Geçerli bir e-posta adresi girin.");
    }

    public static string Telefon(string? deger)
    {
        var rakamlar = new string((deger ?? "").Where(char.IsAsciiDigit).ToArray());
        return rakamlar.Length is 10 or 11
            ? rakamlar
            : throw new DogrulamaIstisnasi("Telefon 10 veya 11 haneli olmalıdır.");
    }

    /// <summary>ISBN-13: 13 rakam ve son hanede kontrol basamağı.</summary>
    public static string Isbn(string? deger)
    {
        var isbn = (deger ?? "").Replace("-", "").Replace(" ", "");
        if (isbn.Length != 13 || !isbn.All(char.IsAsciiDigit))
            throw new DogrulamaIstisnasi("ISBN 13 rakamdan oluşmalıdır.");
        if (isbn[12] - '0' != IsbnKontrolBasamagi(isbn))
            throw new DogrulamaIstisnasi("ISBN geçersiz: kontrol basamağı tutmuyor.");
        return isbn;
    }

    /// <summary>İlk 12 haneyi sırayla 1 ve 3 ile çarparak kontrol basamağını hesaplar.</summary>
    public static int IsbnKontrolBasamagi(string ilk12Hane)
    {
        var toplam = 0;
        for (var i = 0; i < 12; i++) toplam += (ilk12Hane[i] - '0') * (i % 2 == 0 ? 1 : 3);
        return (10 - toplam % 10) % 10;
    }
}
