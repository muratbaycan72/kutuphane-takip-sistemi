using System.ComponentModel;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Core.Varliklar;
using Kutuphane.UI.Formlar;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI.Sayfalar;

[DesignerCategory("Code")]
public class OduncSayfasi : SayfaBase
{
    private readonly Servisler _s;
    private readonly GridView _view;

    public OduncSayfasi(Servisler s) : base("Ödünç ve İade")
    {
        _s = s;
        _view = Bilesenler.GridOlustur(Icerik);
        AracEkle(Bilesenler.Dugme("Ödünç ver", OduncVer, ana: true));
        AracEkle(Bilesenler.Dugme("İade al", IadeAl));
        AracEkle(Bilesenler.Dugme("Ceza tahsil et", CezaTahsilEt));
        AracEkle(Bilesenler.Dugme("Dışa aktar", () => DisaAktar(_view, "Odunc")));

        _view.Kolon(nameof(Odunc.UyeAdi), "Üye", 150);
        _view.Kolon(nameof(Odunc.KitapAdi), "Kitap", 200);
        _view.Kolon(nameof(Odunc.OduncTarihi), "Verildi", 90, "dd.MM.yyyy");
        _view.Kolon(nameof(Odunc.SonTeslimTarihi), "Son teslim", 90, "dd.MM.yyyy");
        _view.Kolon(nameof(Odunc.IadeTarihi), "İade", 90, "dd.MM.yyyy");
        _view.Kolon(nameof(Odunc.CezaTutari), "Ceza (₺)", 80, "n2");
        _view.Kolon(nameof(Odunc.Durum), "Durum");
        _view.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName != nameof(Odunc.Durum)) return;
            if (e.CellValue is "Gecikti") e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            else if (e.CellValue is "Ceza bekliyor") e.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
        };
    }

    public override void Yenile() => _view.GridControl.DataSource = _s.Oduncler.Listele();

    private void OduncVer()
    {
        using var form = new OduncFormu(_s);
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    }

    private void IadeAl()
    {
        if (_view.GetFocusedRow() is not Odunc secili) return;
        if (!Mesaj.Onay($"\"{secili.KitapAdi}\" kitabı {secili.UyeAdi} adlı üyeden iade alınsın mı?")) return;
        Mesaj.Dene(() =>
        {
            var sonuc = _s.Oduncler.IadeAl(secili.Id);
            Yenile();
            if (sonuc.CezaTutari > 0) Mesaj.Bilgi($"Kitap iade alındı. Gecikme cezası: {sonuc.CezaTutari:n2} ₺");
        });
    }

    private void CezaTahsilEt()
    {
        if (_view.GetFocusedRow() is not Odunc secili) return;
        if (secili.OdenmemisCezaVar && !Mesaj.Onay($"{secili.CezaTutari:n2} ₺ ceza tahsil edildi mi?")) return;
        if (Mesaj.Dene(() => _s.Oduncler.CezaTahsilEt(secili.Id))) Yenile();
    }
}
