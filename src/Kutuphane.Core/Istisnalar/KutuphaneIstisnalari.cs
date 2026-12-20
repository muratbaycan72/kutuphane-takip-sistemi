namespace Kutuphane.Core.Istisnalar;

/// <summary>Kullanıcıya mesajı gösterilebilecek tüm uygulama hatalarının ortak atası.</summary>
public abstract class KutuphaneIstisnasi(string mesaj) : Exception(mesaj);

/// <summary>Girilen veri geçersiz olduğunda (boş ad, hatalı ISBN vb.) fırlatılır.</summary>
public class DogrulamaIstisnasi(string mesaj) : KutuphaneIstisnasi(mesaj);

/// <summary>Veri geçerli olsa da iş kuralı işleme izin vermediğinde fırlatılır.</summary>
public class IsKuraliIstisnasi(string mesaj) : KutuphaneIstisnasi(mesaj);
