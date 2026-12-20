using System.ComponentModel;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using Kutuphane.UI.Ortak;
using Kutuphane.UI.Sayfalar;

namespace Kutuphane.UI;

[DesignerCategory("Code")]
public class AnaForm : XtraForm
{
    private readonly AccordionControl _menu = new() { Dock = DockStyle.Left, Width = 230 };
    private readonly PanelControl _icerik = new() { Dock = DockStyle.Fill };
    private readonly Dictionary<AccordionControlElement, Lazy<SayfaBase>> _sayfalar = [];

    public AnaForm(Servisler s)
    {
        Text = "Kütüphane Yönetim ve Takip Sistemi";
        Size = new Size(1240, 760);
        MinimumSize = new Size(1000, 620);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(_icerik);
        Controls.Add(_menu);
        _menu.AllowItemSelection = true;

        var ilk = SayfaEkle("Genel Bakış", () => new PanoSayfasi(s));
        SayfaEkle("Kitaplar", () => new KitapSayfasi(s));
        SayfaEkle("Üyeler", () => new UyeSayfasi(s));
        SayfaEkle("Ödünç ve İade", () => new OduncSayfasi(s));
        SayfaEkle("Yapay Zeka Önerileri", () => new OneriSayfasi(s));
        SayfaEkle("Yazarlar", () => new YazarSayfasi(s));
        SayfaEkle("Kategoriler", () => new KategoriSayfasi(s));
        Load += (_, _) => Goster(ilk);
    }

    private AccordionControlElement SayfaEkle(string baslik, Func<SayfaBase> olustur)
    {
        var oge = new AccordionControlElement(ElementStyle.Item) { Text = baslik };
        _sayfalar[oge] = new Lazy<SayfaBase>(olustur); // sayfa ilk açılışta oluşturulur
        oge.Click += (_, _) => Goster(oge);
        _menu.Elements.Add(oge);
        return oge;
    }

    private void Goster(AccordionControlElement oge) => Mesaj.Dene(() =>
    {
        var sayfa = _sayfalar[oge].Value;
        sayfa.Yenile(); // türü ne olursa olsun aynı çağrı: çok biçimlilik
        _icerik.Controls.Clear(); // yalnızca seçili sayfa ekranda kalır; diğerleri bellekte saklanır
        _icerik.Controls.Add(sayfa);
        _menu.SelectedElement = oge;
    });
}
