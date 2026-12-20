using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business.Servisler;
using Kutuphane.Core.Varliklar;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI.Sayfalar;

/// <summary>Ana formda gösterilen her ekranın atası.</summary>
[DesignerCategory("Code")]
public abstract class SayfaBase : XtraUserControl
{
    private readonly FlowLayoutPanel _aracCubugu = new() { Dock = DockStyle.Top, Height = 46, WrapContents = false };
    protected Panel Icerik { get; } = new() { Dock = DockStyle.Fill };

    protected SayfaBase(string baslik)
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(20, 12, 20, 16);
        var etiket = new LabelControl { Text = baslik, Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = 44 };
        etiket.Appearance.Font = new Font("Segoe UI Semibold", 17F);
        Controls.Add(Icerik);
        Controls.Add(_aracCubugu);
        Controls.Add(etiket);
    }

    /// <summary>Sayfa her açıldığında verileri yeniden yükler.</summary>
    public abstract void Yenile();

    protected void AracEkle(Control kontrol) => _aracCubugu.Controls.Add(kontrol);

    protected void DisaAktar(GridView view, string dosyaAdi)
    {
        using var pencere = new SaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx|PDF dosyası (*.pdf)|*.pdf",
            FileName = $"{dosyaAdi}_{DateTime.Today:yyyy-MM-dd}"
        };
        if (pencere.ShowDialog(this) != DialogResult.OK) return;
        Mesaj.Dene(() =>
        {
            if (pencere.FilterIndex == 2) view.ExportToPdf(pencere.FileName);
            else view.ExportToXlsx(pencere.FileName);
            Mesaj.Bilgi("Liste dışa aktarıldı.");
        });
    }
}

/// <summary>Ekle / düzenle / sil / listele davranışını bir kez tanımlar; alt sınıflar yalnızca farkları yazar.</summary>
[DesignerCategory("Code")]
public abstract class CrudSayfasi<T> : SayfaBase where T : Varlik
{
    private readonly CrudServisi<T> _servis;
    protected GridView View { get; }

    protected CrudSayfasi(string baslik, CrudServisi<T> servis) : base(baslik)
    {
        _servis = servis;
        View = Bilesenler.GridOlustur(Icerik);
        View.DoubleClick += (_, _) => Duzenle();
        AracEkle(Bilesenler.Dugme("Ekle", () => FormuAc(null), ana: true));
        AracEkle(Bilesenler.Dugme("Düzenle", Duzenle));
        AracEkle(Bilesenler.Dugme("Sil", Sil));
        AracEkle(Bilesenler.Dugme("Dışa aktar", () => DisaAktar(View, baslik)));
    }

    /// <summary>Kayıt null ise yeni kayıt formu açılır.</summary>
    protected abstract XtraForm FormOlustur(T? kayit);

    public override void Yenile() => View.GridControl.DataSource = _servis.Listele();

    private void FormuAc(T? kayit)
    {
        using var form = FormOlustur(kayit);
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    private void Duzenle()
    {
        if (View.GetFocusedRow() is not T secili) return;
        // Listedeki nesne değil taze bir kopya düzenlenir; iptal edilirse liste bozulmaz.
        T? kayit = null;
        if (Mesaj.Dene(() => kayit = _servis.Getir(secili.Id))) FormuAc(kayit);
    }

    private void Sil()
    {
        if (View.GetFocusedRow() is not T secili || !Mesaj.Onay($"\"{secili}\" silinsin mi?")) return;
        if (Mesaj.Dene(() => _servis.Sil(secili.Id))) Yenile();
    }
}
