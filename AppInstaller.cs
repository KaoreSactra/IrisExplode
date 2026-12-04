using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace IrisExplode;

/// <summary>App do catálogo "Instalar apps" (pós-formatação), instalado pelo winget.</summary>
public sealed class InstallableApp : INotifyPropertyChanged
{
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public string WingetId { get; init; } = "";
    /// <summary>Fonte do winget: "winget" (padrão) ou "msstore" (apps que só existem na Microsoft Store).</summary>
    public string WingetSource { get; init; } = "winget";
    /// <summary>Se preenchido, instala da última release deste repositório do GitHub ("dono/repo") em vez do winget.</summary>
    public string? GitHubRepo { get; init; }
    /// <summary>Regex do nome do arquivo na release (ex.: o .msi x64).</summary>
    public string GitHubAsset { get; init; } = "";
    /// <summary>Para .exe portátil: pasta em %LocalAppData%\Programs e nome do atalho no menu Iniciar.</summary>
    public string? PortableFolder { get; init; }
    /// <summary>Começo do nome em "Aplicativos instalados" (Painel de Controle), para saber se já está instalado.</summary>
    public string DisplayPrefix { get; init; } = "";
    /// <summary>Família do pacote MSIX ("Nome_idDoEditor"), para apps que não aparecem em "Aplicativos instalados".</summary>
    public string? AppxFamily { get; init; }
    /// <summary>Regex do nome exato, quando o prefixo pegaria outros apps (ex.: "Git" casaria com "GitHub Desktop").</summary>
    public string? DisplayPattern { get; init; }
    public bool PreSelect { get; init; } = true;

    private bool _selected, _installed;
    private string _status = "";

    public bool Selected { get => _selected; set => Set(ref _selected, value); }
    public bool Installed
    {
        get => _installed;
        set { Set(ref _installed, value); OnChanged(nameof(CanSelect)); }
    }
    public bool CanSelect => !Installed;
    public string Status { get => _status; set => Set(ref _status, value); }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnChanged([CallerMemberName] string? p = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    private void Set<T>(ref T field, T value, [CallerMemberName] string? p = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        OnChanged(p);
    }
}

/// <summary>
/// Catálogo de apps essenciais e instalação silenciosa pelo winget (Gerenciador de Pacotes do Windows), que baixa
/// sempre a versão oficial mais recente do site do fabricante e confere o hash do instalador.
/// </summary>
public static class AppInstaller
{
    public static List<InstallableApp> Catalog() => new()
    {
        new() { Name = "Steam", Description = "Loja e biblioteca de jogos da Valve.", WingetId = "Valve.Steam", DisplayPrefix = "Steam" },
        new() { Name = "Google Chrome", Description = "Navegador do Google.", WingetId = "Google.Chrome", DisplayPrefix = "Google Chrome" },
        new() { Name = "Discord", Description = "Chat de voz e texto para jogar com os amigos.", WingetId = "Discord.Discord", DisplayPrefix = "Discord" },
        new() { Name = "Lightshot", Description = "Captura de tela rápida com a tecla Print Screen.", WingetId = "Skillbrains.Lightshot", DisplayPrefix = "Lightshot" },
        new() { Name = "7-Zip", Description = "Compactador gratuito (zip, rar, 7z). Abre e cria arquivos compactados.", WingetId = "7zip.7zip", DisplayPrefix = "7-Zip" },
        new() { Name = "WinRAR", Description = "Compactador clássico (pago após o teste). Escolha ele ou o 7-Zip.", WingetId = "RARLab.WinRAR", DisplayPrefix = "WinRAR", PreSelect = false },
        new() { Name = "VLC", Description = "Player de vídeo e música que abre qualquer formato.", WingetId = "VideoLAN.VLC", DisplayPrefix = "VLC media player" },
        new() { Name = "Firefox", Description = "Navegador da Mozilla, em português.", WingetId = "Mozilla.Firefox.pt-BR", DisplayPrefix = "Mozilla Firefox" },
        new() { Name = "Riot Client", Description = "Launcher da Riot. Vem com o League of Legends (servidor Brasil); VALORANT e TFT baixam por ele.",
                WingetId = "RiotGames.LeagueOfLegends.BR", DisplayPrefix = "Riot Client" },
        new() { Name = "Claude", Description = "App do Claude para Windows (Anthropic).", WingetId = "Anthropic.Claude", DisplayPrefix = "Claude",
                AppxFamily = "Claude_pzs8sxrjxfjjc" },
        new() { Name = "Visual Studio Code", Description = "Editor de código da Microsoft.", WingetId = "Microsoft.VisualStudioCode", DisplayPrefix = "Microsoft Visual Studio Code" },
        new() { Name = "NVIDIA App", Description = "Drivers, gravação e ajustes das placas NVIDIA (pela Microsoft Store).",
                WingetId = "XP8CLZL93F5Z4P", WingetSource = "msstore", DisplayPrefix = "NVIDIA App" },
        new() { Name = "ArtCraft Launcher", Description = "Launcher dos apps da ArtCraft (instalador oficial do GitHub).",
                GitHubRepo = "storytold/craft-launcher", GitHubAsset = @"^artcraft-launcher-[\d.]+-windows-x64\.msi$", DisplayPrefix = "ArtCraft Launcher" },
        new() { Name = "Iris RGB", Description = "Controle de iluminação RGB pelo OpenRGB (release do GitHub).",
                GitHubRepo = "KaoreSactra/IrisRGB", GitHubAsset = @"^IrisRGB\.exe$", PortableFolder = "IrisRGB", DisplayPrefix = "Iris RGB" },
        new() { Name = "Spotify", Description = "Música e podcasts.", WingetId = "Spotify.Spotify", DisplayPrefix = "Spotify",
                AppxFamily = "SpotifyAB.SpotifyMusic_zpdnekdrzrea0" },
        new() { Name = "Obsidian", Description = "Notas em Markdown com links entre elas.", WingetId = "Obsidian.Obsidian", DisplayPrefix = "Obsidian" },
        new() { Name = "Parsec", Description = "Acesso remoto ao PC com baixa latência, para jogar de longe.", WingetId = "Parsec.Parsec", DisplayPrefix = "Parsec" },
        new() { Name = "Git", Description = "Controle de versão (inclui o Git Bash).", WingetId = "Git.Git", DisplayPrefix = "Git",
                DisplayPattern = @"^Git( version [\d.]+.*)?$" },
        new() { Name = "PowerToys", Description = "Utilitários da Microsoft: FancyZones, PowerRename, seletor de cores e mais.",
                WingetId = "Microsoft.PowerToys", DisplayPrefix = "PowerToys" },
        new() { Name = "KeePassXC", Description = "Gerenciador de senhas offline.", WingetId = "KeePassXCTeam.KeePassXC", DisplayPrefix = "KeePassXC" },
    };

    private static string ProgramsDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs");
    private static string StartMenuDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs");

    private static readonly HttpClient Http = CreateHttp();
    private static HttpClient CreateHttp()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromMinutes(20) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd("IrisExplode");
        return c;
    }

    public static string WingetPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps\winget.exe");

    public static bool WingetAvailable => File.Exists(WingetPath);

    /// <summary>Nomes em "Aplicativos instalados" (máquina 64/32 bits e usuário atual).</summary>
    public static HashSet<string> InstalledNames()
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        const string path = @"Software\Microsoft\Windows\CurrentVersion\Uninstall";
        foreach (var (hive, view) in new[] { (RegistryHive.LocalMachine, RegistryView.Registry64), (RegistryHive.LocalMachine, RegistryView.Registry32),
                                             (RegistryHive.CurrentUser, RegistryView.Default) })
        {
            try
            {
                using var root = RegistryKey.OpenBaseKey(hive, view).OpenSubKey(path);
                if (root == null) continue;
                foreach (var sub in root.GetSubKeyNames())
                {
                    using var k = root.OpenSubKey(sub);
                    if (k?.GetValue("DisplayName") is string n && !string.IsNullOrWhiteSpace(n)) names.Add(n.Trim());
                }
            }
            catch { }
        }
        return names;
    }

    /// <summary>Pacotes MSIX do usuário atual ("Nome_Versão_Arq__idDoEditor"), lidos do repositório do AppModel.</summary>
    private static List<string> AppxPackages()
    {
        try
        {
            using var k = Registry.CurrentUser.OpenSubKey(
                @"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages");
            return k?.GetSubKeyNames().ToList() ?? new();
        }
        catch { return new(); }
    }

    /// <summary>"Claude_1.2.3.0_x64__pzs8sxrjxfjjc" pertence à família "Claude_pzs8sxrjxfjjc".</summary>
    private static bool IsOfFamily(string fullName, string family)
    {
        int cut = family.LastIndexOf('_');
        if (cut <= 0) return false;
        string name = family[..cut], publisher = family[(cut + 1)..];
        return fullName.StartsWith(name + "_", StringComparison.OrdinalIgnoreCase)
            && fullName.EndsWith("__" + publisher, StringComparison.OrdinalIgnoreCase);
    }

    public static void RefreshInstalled(IEnumerable<InstallableApp> apps)
    {
        var names = InstalledNames();
        var appx = AppxPackages();
        foreach (var a in apps)
        {
            a.Installed = a.PortableFolder != null
                ? File.Exists(PortableExe(a))
                : names.Any(n => a.DisplayPattern != null
                                     ? Regex.IsMatch(n, a.DisplayPattern, RegexOptions.IgnoreCase)
                                     : n.StartsWith(a.DisplayPrefix, StringComparison.OrdinalIgnoreCase))
                  || (a.AppxFamily is string fam && appx.Any(p => IsOfFamily(p, fam)));
            if (a.Installed) a.Selected = false;
        }
    }

    /// <summary>Instala um app em silêncio. Retorna (ok, mensagem curta).</summary>
    public static async Task<(bool Ok, string Message)> InstallAsync(InstallableApp app, CancellationToken ct, bool upgrade = false)
    {
        if (app.GitHubRepo != null) return await InstallFromGitHubAsync(app, ct);

        var psi = new ProcessStartInfo(WingetPath,
            $"{(upgrade ? "upgrade" : "install")} --id {app.WingetId} -e --source {app.WingetSource} --silent --accept-package-agreements --accept-source-agreements --disable-interactivity")
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
        };
        using var p = Process.Start(psi) ?? throw new InvalidOperationException("Não foi possível iniciar o winget.");
        var outTask = p.StandardOutput.ReadToEndAsync(ct);
        var errTask = p.StandardError.ReadToEndAsync(ct);
        try { await p.WaitForExitAsync(ct); }
        catch (OperationCanceledException) { try { p.Kill(true); } catch { } throw; }
        string output = await outTask + await errTask;

        return p.ExitCode switch
        {
            0 => (true, "Instalado."),
            unchecked((int)0x8A15002B) or unchecked((int)0x8A150061) => (true, "Já estava instalado."),
            unchecked((int)0x8A150014) => (false, "Pacote não encontrado no winget."),
            unchecked((int)0x8A150008) => (false, "Falha no download: confira a internet e tente de novo."),
            _ => (false, $"Falhou (código 0x{p.ExitCode:X8}). {LastLine(output)}".Trim()),
        };
    }

    public static string PortableExe(InstallableApp a) =>
        Path.Combine(ProgramsDir, a.PortableFolder!, a.GitHubAsset.Trim('^', '$').Replace(@"\.", "."));

    /// <summary>
    /// Baixa o arquivo da última release do GitHub, confere o SHA-256 publicado pelo GitHub (campo "digest") e instala:
    /// .msi em silêncio pelo msiexec; .exe portátil copiado para %LocalAppData%\Programs com atalho no menu Iniciar.
    /// Sem hash publicado, ou com hash diferente, nada é instalado.
    /// </summary>
    private static async Task<(bool Ok, string Message)> InstallFromGitHubAsync(InstallableApp app, CancellationToken ct)
    {
        using var doc = JsonDocument.Parse(await Http.GetStringAsync($"https://api.github.com/repos/{app.GitHubRepo}/releases/latest", ct));
        var rx = new Regex(app.GitHubAsset, RegexOptions.IgnoreCase);
        JsonElement? asset = null;
        foreach (var a in doc.RootElement.GetProperty("assets").EnumerateArray())
            if (rx.IsMatch(a.GetProperty("name").GetString() ?? "")) { asset = a; break; }
        if (asset is not JsonElement found) return (false, "Arquivo não encontrado na última release do GitHub.");

        string name = found.GetProperty("name").GetString()!;
        string url = found.GetProperty("browser_download_url").GetString()!;
        string? digest = found.TryGetProperty("digest", out var d) ? d.GetString() : null;
        if (digest == null || !digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
            return (false, "A release não publica o SHA-256 do arquivo; instalação cancelada por segurança.");

        string tmpDir = Path.Combine(Path.GetTempPath(), "IrisExplode", "apps", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmpDir);
        string file = Path.Combine(tmpDir, name);
        try
        {
            await using (var src = await Http.GetStreamAsync(url, ct))
            await using (var dst = File.Create(file))
                await src.CopyToAsync(dst, ct);

            string hash;
            await using (var fs = File.OpenRead(file))
                hash = Convert.ToHexString(await SHA256.HashDataAsync(fs, ct));
            if (!hash.Equals(digest[7..], StringComparison.OrdinalIgnoreCase))
                return (false, "O arquivo baixado não confere com o SHA-256 da release; nada foi instalado.");

            if (name.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
            {
                using var p = Process.Start(new ProcessStartInfo("msiexec.exe", $"/i \"{file}\" /qn /norestart") { UseShellExecute = false, CreateNoWindow = true })
                              ?? throw new InvalidOperationException("Não foi possível iniciar o msiexec.");
                await p.WaitForExitAsync(ct);
                return p.ExitCode is 0 or 3010 ? (true, "Instalado.") : (false, $"Falhou (msiexec {p.ExitCode}).");
            }

            // .exe portátil
            string exe = PortableExe(app);
            Directory.CreateDirectory(Path.GetDirectoryName(exe)!);
            File.Copy(file, exe, overwrite: true);
            CreateShortcut(Path.Combine(StartMenuDir, app.DisplayPrefix + ".lnk"), exe);
            return (true, "Instalado (atalho no menu Iniciar).");
        }
        finally { try { Directory.Delete(tmpDir, true); } catch { } }
    }

    private static void CreateShortcut(string lnk, string target)
    {
        var type = Type.GetTypeFromProgID("WScript.Shell");
        if (type == null) return;
        dynamic shell = Activator.CreateInstance(type)!;
        dynamic sc = shell.CreateShortcut(lnk);
        sc.TargetPath = target;
        sc.WorkingDirectory = Path.GetDirectoryName(target);
        sc.Save();
    }

    /// <summary>Última linha útil da saída do winget (sem as barras de progresso).</summary>
    private static string LastLine(string output) =>
        output.Split('\n', '\r').Select(l => l.Trim())
              .LastOrDefault(l => l.Length > 3 && !l.All(c => "-\\|/█▒ ".Contains(c)) && !l.Contains("KB /") && !l.Contains("MB /")) ?? "";
}
