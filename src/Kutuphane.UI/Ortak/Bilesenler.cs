using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace Kutuphane.UI.Ortak;

/// <summary>Ekranlarda tekrar eden DevExpress ayarları.</summary>
public static class Bilesenler
{
    public static GridView GridOlustur(Control ust, bool arama = true)
    {
        var grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView(grid);
        grid.MainView = view;
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.AutoPopulateColumns = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        if (arama)
        {
            view.OptionsFind.AlwaysVisible = true;
            view.OptionsFind.FindNullPrompt = "Aramak için yazın...";
            view.OptionsFind.ShowFindButton = false;
            view.OptionsFind.ShowClearButton = false;
            view.OptionsFind.ShowCloseButton = false;
        }
        ust.Controls.Add(grid);
        return view;
    }

    public static GridColumn Kolon(this GridView view, string alan, string baslik, int genislik = 100, string? bicim = null)
    {
        var kolon = view.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;
        if (bicim != null)
        {
            kolon.DisplayFormat.FormatType = bicim.StartsWith('d') ? FormatType.DateTime : FormatType.Numeric;
            kolon.DisplayFormat.FormatString = bicim;
        }
        return kolon;
    }

    public static SimpleButton Dugme(string metin, Action tiklama, bool ana = false)
    {
        var dugme = new SimpleButton { Text = metin, Width = 120, Height = 34, Margin = new Padding(0, 0, 8, 0) };
        if (ana) dugme.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        dugme.Click += (_, _) => tiklama();
        return dugme;
    }

    public static LookUpEdit Secim(object kaynak, string gosterilen, params (string Alan, string Baslik)[] kolonlar)
    {
        var secim = new LookUpEdit();
        var p = secim.Properties;
        p.DataSource = kaynak;
        p.DisplayMember = gosterilen;
        p.ValueMember = "Id";
        p.NullText = "Seçin...";
        p.SearchMode = SearchMode.AutoSearch;
        p.ShowFooter = false;
        foreach (var (alan, baslik) in kolonlar) p.Columns.Add(new LookUpColumnInfo(alan, baslik));
        return secim;
    }

    public static int SeciliId(this LookUpEdit secim) => secim.EditValue as int? ?? 0;
}
