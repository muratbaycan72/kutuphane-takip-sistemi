using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Kutuphane.Setup
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new KurulumFormu());
        }
    }

    /// <summary>Üç adımlı kurulum: karşılama, konum seçimi, bitiş.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class KurulumFormu : Form
    {
        private const string Uygulama = "KutuphaneTakip.exe";
        private const string UygulamaAdi = "Kütüphane Yönetim ve Takip Sistemi";

        private readonly Label _baslik = new Label { Left = 24, Top = 20, Width = 480, Height = 32, Font = new Font("Segoe UI Semibold", 14F) };
        private readonly Label _metin = new Label { Left = 24, Top = 62, Width = 480, Height = 80 };
        private readonly TextBox _klasor = new TextBox { Name = "klasor", Left = 24, Top = 150, Width = 380 };
        private readonly Button _gozat = new Button { Text = "Gözat...", Left = 412, Top = 148, Width = 92, Height = 27 };
        private readonly CheckBox _secenek = new CheckBox { Name = "secenek", Left = 24, Top = 188, Width = 480, Checked = true };
        private readonly Button _ileri = new Button { Name = "ileri", Left = 304, Top = 250, Width = 96, Height = 32 };
        private readonly Button _iptal = new Button { Text = "İptal", Left = 408, Top = 250, Width = 96, Height = 32 };
        private int _adim;

        public KurulumFormu()
        {
            Text = UygulamaAdi + " Kurulumu";
            Font = new Font("Segoe UI", 9.5F);
            ClientSize = new Size(528, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            // Kullanıcı klasörü: yönetici izni gerekmez ve veritabanı exe'nin yanına yazılabilir.
            _klasor.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "KutuphaneTakip");
            Controls.AddRange(new Control[] { _baslik, _metin, _klasor, _gozat, _secenek, _ileri, _iptal });
            AcceptButton = _ileri;
            CancelButton = _iptal;
            _gozat.Click += (s, e) => KlasorSec();
            _iptal.Click += (s, e) => Close();
            _ileri.Click += (s, e) => Ilerle();
            AdimiGoster();
        }

        private void AdimiGoster()
        {
            _klasor.Visible = _gozat.Visible = _adim == 1;
            _secenek.Visible = _adim > 0;
            _iptal.Visible = _adim < 2;
            switch (_adim)
            {
                case 0:
                    _baslik.Text = "Kuruluma hoş geldiniz";
                    _metin.Text = UygulamaAdi + " bilgisayarınıza kurulacak.\n\nDevam etmek için İleri'ye basın.";
                    _ileri.Text = "İleri >";
                    break;
                case 1:
                    _baslik.Text = "Kurulum konumu";
                    _metin.Text = "Uygulama aşağıdaki klasöre kurulacak. Yaklaşık 130 MB boş alan gerekir.";
                    _secenek.Text = "Masaüstüne kısayol oluştur";
                    _ileri.Text = "Kur";
                    break;
                default:
                    _baslik.Text = "Kurulum tamamlandı";
                    _metin.Text = "Uygulama şu klasöre kuruldu:\n" + _klasor.Text;
                    _secenek.Text = "Uygulamayı şimdi başlat";
                    _secenek.Checked = true;
                    _ileri.Text = "Bitir";
                    break;
            }
        }

        private void Ilerle()
        {
            try
            {
                if (_adim == 1) Kur();
                if (_adim == 2)
                {
                    if (_secenek.Checked) Process.Start(Path.Combine(_klasor.Text, Uygulama));
                    Close();
                    return;
                }
                _adim++;
                AdimiGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "İşlem tamamlanamadı. Uygulama açıksa kapatıp yeniden deneyin.\n\n" + ex.Message,
                    "Kurulum", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Kur()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _klasor.Text = Path.GetFullPath(_klasor.Text.Trim());
                Directory.CreateDirectory(_klasor.Text);
                var hedef = Path.Combine(_klasor.Text, Uygulama);
                // Yalnızca exe yazılır; önceki kurulumdan kalan kutuphane.db korunur.
                using (var kaynak = Assembly.GetExecutingAssembly().GetManifestResourceStream(Uygulama))
                using (var dosya = File.Create(hedef))
                    kaynak.CopyTo(dosya);
                if (_secenek.Checked) KisayolOlustur(hedef);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private static void KisayolOlustur(string hedef)
        {
            dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            var masaustu = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            dynamic kisayol = kabuk.CreateShortcut(Path.Combine(masaustu, "Kütüphane Takip.lnk"));
            kisayol.TargetPath = hedef;
            kisayol.WorkingDirectory = Path.GetDirectoryName(hedef);
            kisayol.Save();
        }

        private void KlasorSec()
        {
            using (var pencere = new FolderBrowserDialog { Description = "Kurulum klasörünü seçin" })
                if (pencere.ShowDialog(this) == DialogResult.OK)
                    _klasor.Text = Path.Combine(pencere.SelectedPath, "KutuphaneTakip");
        }
    }
}
