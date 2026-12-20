using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Varliklar;
using Microsoft.ML;
using Microsoft.ML.Trainers;

namespace Kutuphane.Business.Oneri;

/// <summary>
/// ML.NET matris ayrıştırma (collaborative filtering): benzer kitapları okumuş üyelerin
/// geçmişinden, üyenin henüz okumadığı kitaplara puan verir.
/// </summary>
public class MlNetOneriStratejisi : IOneriStratejisi
{
    private const int EnAzKayit = 20;
    private const int EnAzUyeGecmisi = 2;

    private sealed class OkumaKaydi
    {
        public int UyeId { get; set; }
        public int KitapId { get; set; }
        public float Label { get; set; } = 1f; // yalnızca "okudu" bilgisi var, beğeni puanı yok
    }

    private sealed class Tahmin
    {
        public float Score { get; set; }
    }

    public string Ad => "ML.NET matris ayrıştırma";

    public bool UygunMu(int uyeId, IReadOnlyList<Odunc> gecmis) =>
        gecmis.Count >= EnAzKayit && gecmis.Where(o => o.UyeId == uyeId).Select(o => o.KitapId).Distinct().Count() >= EnAzUyeGecmisi;

    public List<KitapOnerisi> Oner(int uyeId, IReadOnlyList<Kitap> adaylar, IReadOnlyList<Odunc> gecmis, int adet)
    {
        var ml = new MLContext(seed: 1);
        var veri = ml.Data.LoadFromEnumerable(gecmis.Select(o => (o.UyeId, o.KitapId)).Distinct()
            .Select(x => new OkumaKaydi { UyeId = x.UyeId, KitapId = x.KitapId }));

        var egitici = ml.Recommendation().Trainers.MatrixFactorization(new MatrixFactorizationTrainer.Options
        {
            MatrixColumnIndexColumnName = "UyeAnahtar",
            MatrixRowIndexColumnName = "KitapAnahtar",
            LabelColumnName = nameof(OkumaKaydi.Label),
            // Veride yalnızca olumlu örnek olduğu için tek sınıflı kayıp fonksiyonu.
            LossFunction = MatrixFactorizationTrainer.LossFunctionType.SquareLossOneClass,
            Alpha = 0.01,
            Lambda = 0.025,
            C = 0.00001,
            ApproximationRank = 8,
            NumberOfIterations = 100,
            NumberOfThreads = 1,
            Quiet = true
        });

        var model = ml.Transforms.Conversion.MapValueToKey("UyeAnahtar", nameof(OkumaKaydi.UyeId))
            .Append(ml.Transforms.Conversion.MapValueToKey("KitapAnahtar", nameof(OkumaKaydi.KitapId)))
            .Append(egitici)
            .Fit(veri);

        using var motor = ml.Model.CreatePredictionEngine<OkumaKaydi, Tahmin>(model);
        return adaylar
            .Select(k => new KitapOnerisi(k, motor.Predict(new OkumaKaydi { UyeId = uyeId, KitapId = k.Id }).Score, Ad))
            .Where(o => float.IsFinite(o.Puan)) // hiç ödünç alınmamış kitabı model tanımaz
            .OrderByDescending(o => o.Puan)
            .Take(adet)
            .ToList();
    }
}

/// <summary>Yeni üyeler için yedek yöntem: en çok ödünç alınan kitaplar.</summary>
public class PopulerlikOneriStratejisi : IOneriStratejisi
{
    public string Ad => "En çok okunanlar";

    public bool UygunMu(int uyeId, IReadOnlyList<Odunc> gecmis) => true;

    public List<KitapOnerisi> Oner(int uyeId, IReadOnlyList<Kitap> adaylar, IReadOnlyList<Odunc> gecmis, int adet)
    {
        var sayilar = gecmis.GroupBy(o => o.KitapId).ToDictionary(g => g.Key, g => g.Count());
        return adaylar.Select(k => new KitapOnerisi(k, sayilar.GetValueOrDefault(k.Id), Ad))
            .OrderByDescending(o => o.Puan).ThenBy(o => o.KitapAdi).Take(adet).ToList();
    }
}
