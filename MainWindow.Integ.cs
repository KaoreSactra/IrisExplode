using System.Diagnostics;
using System.IO;
using System.Windows;

namespace IrisExplode;

/// <summary>
/// Iluminação RGB: o controle de LEDs saiu do Iris Explode e passou para o Iris RGB (app próprio, github.com/KaoreSactra/IrisRGB).
/// Esta página só oferece instalar ou abrir o Iris RGB, usando a mesma entrada do catálogo de "Instalar apps".
/// </summary>
public partial class MainWindow
{
    private const string IrisRgbRepoUrl = "https://github.com/KaoreSactra/IrisRGB";
    private bool _irgbBusy;

    private static InstallableApp IrisRgbApp() => AppInstaller.Catalog().First(a => a.PortableFolder == "IrisRGB");

    private void InitInteg()
    {
        if (_irgbBusy) return;
        bool installed = File.Exists(AppInstaller.PortableExe(IrisRgbApp()));
        BtnIrgbMain.IsEnabled = true;
        BtnIrgbMain.Content = installed ? "ABRIR IRIS RGB" : "INSTALAR IRIS RGB";
        IrgbStatus.Text = installed
            ? "Iris RGB instalado."
            : "O Iris RGB ainda não está instalado neste PC.";
    }

    private async void BtnIrgbMain_Click(object sender, RoutedEventArgs e)
    {
        if (_irgbBusy) return;
        var app = IrisRgbApp();
        string exe = AppInstaller.PortableExe(app);

        if (File.Exists(exe))
        {
            try { Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(exe) }); }
            catch (Exception ex) { IrgbStatus.Text = $"Não foi possível abrir o Iris RGB: {ex.Message}"; }
            return;
        }

        _irgbBusy = true;
        BtnIrgbMain.IsEnabled = false;
        IrgbStatus.Text = "Baixando o Iris RGB do GitHub e conferindo o SHA-256…";
        try
        {
            var (ok, msg) = await AppInstaller.InstallAsync(app, CancellationToken.None);
            IrgbStatus.Text = ok ? "Iris RGB instalado. Clique em ABRIR IRIS RGB." : msg;
        }
        catch (Exception ex) { IrgbStatus.Text = $"Falhou: {ex.Message}"; }
        finally
        {
            _irgbBusy = false;
            string status = IrgbStatus.Text;
            InitInteg();
            IrgbStatus.Text = status;
        }
    }

    private void BtnIrgbGithub_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo(IrisRgbRepoUrl) { UseShellExecute = true }); }
        catch (Exception ex) { IrgbStatus.Text = $"Não foi possível abrir o navegador: {ex.Message}"; }
    }
}
