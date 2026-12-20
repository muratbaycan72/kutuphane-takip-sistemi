using System.ComponentModel;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business.Servisler;
using Kutuphane.Core.Varliklar;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI.Sayfalar;

[DesignerCategory("Code")]
public class PanoSayfasi : SayfaBase
{
    private readonly Servisler _s;
    private readonly LabelControl _kitap, _uye, _oduncte, _geciken, _ceza;
    private readonly Series _seri = new("Ödünç sayısı", ViewType.Bar);
    private readonly GridView _gecikenler;

    public PanoSayfasi(Servisler s) : base("Genel Bakış")
    {
        _s = s;
        AracEkle(Bilesenler.Dugme("Yenile", () => Mesaj.Dene(Yenile)));

        var kartlar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 100, ColumnCount = 5, RowCount = 1 };
        for (var i = 0; i < 5; i++) kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _kitap = KartEkle(kartlar, "Kitap");
        _uye = KartEkle(kartlar, "Aktif üye");
        _oduncte = KartEkle(kartlar, "Ödünçte");
        _geciken = KartEkle(kartlar, "Geciken");
        _ceza = KartEkle(kartlar, "Bekleyen ceza");
        _geciken.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;

        var altlik = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        altlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        altlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        altlik.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var grafikKutusu = new GroupControl { Text = "Kategorilere göre ödünç sayısı", Dock = DockStyle.Fill };
        var grafik = new ChartControl { Dock = DockStyle.Fill };
        _seri.ArgumentDataMember = nameof(KategoriSayisi.Kategori);
        _seri.ValueDataMembers.AddRange(nameof(KategoriSayisi.Adet));
        _seri.LabelsVisibility = DefaultBoolean.True;
        grafik.Series.Add(_seri);
        grafik.Legend.Visibility = DefaultBoolean.False;
        grafikKutusu.Controls.Add(grafik);

        var gecikenKutusu = new GroupControl { Text = "Geciken kitaplar", Dock = DockStyle.Fill };
        _gecikenler = Bilesenler.GridOlustur(gecikenKutusu, arama: false);
        _gecikenler.Kolon(nameof(Odunc.UyeAdi), "Üye");
        _gecikenler.Kolon(nameof(Odunc.KitapAdi), "Kitap", 150);
        _gecikenler.Kolon(nameof(Odunc.SonTeslimTarihi), "Son teslim", 80, "dd.MM.yyyy");

        altlik.Controls.Add(grafikKutusu, 0, 0);
        altlik.Controls.Add(gecikenKutusu, 1, 0);
        Icerik.Controls.Add(altlik);
        Icerik.Controls.Add(kartlar);
    }

    public override void Yenile()
    {
        var ozet = _s.Pano.Ozetle();
        _kitap.Text = ozet.KitapSayisi.ToString();
        _uye.Text = ozet.AktifUyeSayisi.ToString();
        _oduncte.Text = ozet.OduncteSayisi.ToString();
        _geciken.Text = ozet.GecikenSayisi.ToString();
        _ceza.Text = $"{ozet.BekleyenCeza:n2} ₺";
        _seri.DataSource = ozet.KategoriDagilimi;
        _gecikenler.GridControl.DataSource = _s.Oduncler.Gecikenler();
    }

    private static LabelControl KartEkle(TableLayoutPanel ust, string baslik)
    {
        var kart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(3, 3, 3, 10), Padding = new Padding(12, 6, 12, 6) };
        var etiket = new LabelControl { Text = baslik, Dock = DockStyle.Top };
        var deger = new LabelControl { Text = "0", Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
        deger.Appearance.Font = new Font("Segoe UI Semibold", 18F);
        kart.Controls.Add(deger);
        kart.Controls.Add(etiket);
        ust.Controls.Add(kart);
        return deger;
    }
}
