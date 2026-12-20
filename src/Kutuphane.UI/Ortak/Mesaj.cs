using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Kutuphane.Core.Istisnalar;

namespace Kutuphane.UI.Ortak;

public static class Mesaj
{
    public static void Bilgi(string metin) =>
        XtraMessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Onay(string metin) =>
        XtraMessageBox.Show(metin, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Beklenen hatalar uyarı, beklenmeyenler hata olarak gösterilir.</summary>
    public static void Hata(Exception ex)
    {
        if (ex is KutuphaneIstisnasi)
            XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            XtraMessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.GetBaseException().Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>İşlemi çalıştırır; hata olursa kullanıcıya bildirir ve false döner.</summary>
    public static bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception ex)
        {
            Hata(ex);
            return false;
        }
    }
}

/// <summary>DevExpress mesaj kutusu düğmelerinin Türkçesi.</summary>
public class TurkceMetinler : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        StringId.XtraMessageBoxCancelButtonText => "İptal",
        _ => base.GetLocalizedString(id)
    };
}
