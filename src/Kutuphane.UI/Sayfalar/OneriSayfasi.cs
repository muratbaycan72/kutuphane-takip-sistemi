using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Core.Arayuzler;
using Kutuphane.Core.Varliklar;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI.Sayfalar;

/// <summary>ML.NET önerilerini üyenin geçmişiyle yan yana gösterir.</summary>
[DesignerCategory("Code")]
public class OneriSayfasi : SayfaBase
{
    private readonly Servisler _s;
    private readonly LookUpEdit _uye;
    private readonly SimpleButton _getir;
    private readonly GridView _gecmis, _oneriler;
    private readonly GroupControl _oneriKutusu;

    public OneriSayfasi(Servisler s) : base("Yapay Zeka ile Kitap Önerisi")
    {
        _s = s;
        _uye = Bilesenler.Secim(new List<Uye>(), nameof(Uye.TamAd), (nameof(Uye.Numara), "Üye no"), (nameof(Uye.TamAd), "Ad soyad"));
        _uye.Width = 280;
        _uye.Margin = new Padding(0, 4, 8, 0);
        _getir = Bilesenler.Dugme("Öneri getir", Oner, ana: true);
        AracEkle(_uye);
        AracEkle(_getir);

        var altlik = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        altlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        altlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        altlik.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var gecmisKutusu = new GroupControl { Text = "Üyenin ödünç aldıkları", Dock = DockStyle.Fill };
        _gecmis = Bilesenler.GridOlustur(gecmisKutusu, arama: false);
        _gecmis.Kolon(nameof(Odunc.KitapAdi), "Kitap", 180);
        _gecmis.Kolon("Kitap.KategoriAdi", "Kategori");

        _oneriKutusu = new GroupControl { Text = "Öneriler", Dock = DockStyle.Fill };
        _oneriler = Bilesenler.GridOlustur(_oneriKutusu, arama: false);
        _oneriler.Kolon(nameof(KitapOnerisi.KitapAdi), "Kitap", 180);
        _oneriler.Kolon(nameof(KitapOnerisi.YazarAdi), "Yazar", 130);
        _oneriler.Kolon(nameof(KitapOnerisi.KategoriAdi), "Kategori");
        _oneriler.Kolon(nameof(KitapOnerisi.Puan), "Puan", 60, "n2");
        _oneriler.Kolon(nameof(KitapOnerisi.MusaitAdet), "Rafta", 50);

        altlik.Controls.Add(gecmisKutusu, 0, 0);
        altlik.Controls.Add(_oneriKutusu, 1, 0);
        Icerik.Controls.Add(altlik);
    }

    public override void Yenile() => _uye.Properties.DataSource = _s.Uyeler.Listele().Where(u => u.Aktif).ToList();

    private async void Oner()
    {
        var uyeId = _uye.SeciliId();
        if (uyeId == 0)
        {
            Mesaj.Bilgi("Önce bir üye seçin.");
            return;
        }

        _getir.Enabled = false;
        _oneriKutusu.Text = "Model eğitiliyor...";
        try
        {
            _gecmis.GridControl.DataSource = _s.Oduncler.Listele().Where(o => o.UyeId == uyeId).ToList();
            // Eğitim arka planda yapılır, arayüz donmaz.
            var sonuc = await Task.Run(() => _s.Oneriler.Oner(uyeId));
            _oneriler.GridControl.DataSource = sonuc;
            _oneriKutusu.Text = sonuc.Count > 0 ? $"Öneriler ({sonuc[0].Yontem})" : "Önerilecek kitap bulunamadı";
        }
        catch (Exception ex)
        {
            _oneriKutusu.Text = "Öneriler";
            Mesaj.Hata(ex);
        }
        finally
        {
            _getir.Enabled = true;
        }
    }
}
