using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors.Controls;
using Kutuphane.Data;
using Kutuphane.UI.Ortak;

namespace Kutuphane.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var turkce = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture = turkce;

        ApplicationConfiguration.Initialize();
        Localizer.Active = new TurkceMetinler();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        // Yakalanmamış hatalar uygulamayı kapatmadan kullanıcıya bildirilir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesaj.Hata(e.Exception);

        try
        {
            var dosya = Path.Combine(AppContext.BaseDirectory, "kutuphane.db");
            var fabrika = new ContextFabrikasi($"Data Source={dosya}");
            VeritabaniHazirlayici.Hazirla(fabrika);
            Application.Run(new AnaForm(new Servisler(fabrika)));
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
