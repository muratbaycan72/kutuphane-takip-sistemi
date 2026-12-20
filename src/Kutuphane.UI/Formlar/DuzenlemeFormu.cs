using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI.Formlar;

/// <summary>Kayıt pencerelerinin ortak iskeleti: alanlar, Kaydet/İptal ve hata gösterimi.</summary>
[DesignerCategory("Code")]
public abstract class DuzenlemeFormu : XtraForm
{
    private readonly LayoutControl _duzen = new() { Dock = DockStyle.Fill };
    private int _alanSayisi;

    protected DuzenlemeFormu(string baslik, string kaydetMetni = "Kaydet")
    {
        Text = baslik;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;

        var altPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 54, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
        var iptal = Bilesenler.Dugme("İptal", Close);
        var kaydet = Bilesenler.Dugme(kaydetMetni, Tamamla, ana: true);
        altPanel.Controls.Add(iptal);
        altPanel.Controls.Add(kaydet);
        Controls.Add(_duzen);
        Controls.Add(altPanel);
        AcceptButton = kaydet;
        CancelButton = iptal;
        _duzen.Root.GroupBordersVisible = false;
    }

    /// <summary>Alanlardaki değerleri nesneye aktarır ve servisle kaydeder.</summary>
    protected abstract void Kaydet();

    protected TKontrol AlanEkle<TKontrol>(string etiket, TKontrol kontrol) where TKontrol : Control
    {
        kontrol.Name = $"alan{++_alanSayisi}";
        _duzen.Root.AddItem(etiket, kontrol);
        return kontrol;
    }

    protected override void OnLoad(EventArgs e)
    {
        _duzen.Root.AddItem(new EmptySpaceItem());
        ClientSize = new Size(LogicalToDeviceUnits(460), LogicalToDeviceUnits(90 + _alanSayisi * 44));
        base.OnLoad(e);
    }

    private void Tamamla()
    {
        if (Mesaj.Dene(Kaydet)) DialogResult = DialogResult.OK; // hata varsa pencere açık kalır
    }
}
