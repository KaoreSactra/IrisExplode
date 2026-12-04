using System.Windows;
using System.Windows.Media;

namespace IrisExplode;

/// <summary>
/// Troca entre modo escuro e claro substituindo os pincéis da paleta (Theme.xaml). O XAML os referencia com DynamicResource,
/// então a troca vale na hora, sem recarregar janelas. Overlay e aviso de dispositivo ficam sempre escuros (aparecem sobre jogos).
/// </summary>
public static class ThemeManager
{
    public static bool IsLight { get; private set; }

    private static readonly (object Key, string Dark, string Light)[] Palette =
    {
        // Paleta Iris (mesma família do Iris Vault)
        ("Bg", "#0B0A17", "#F6F4FF"),
        ("Panel", "#121026", "#EEECF8"),
        ("Card", "#181530", "#FAF9FF"),
        ("Hover", "#231F42", "#E6E2F6"),
        ("Line", "#25213F", "#DBD8EA"),
        ("LineStrong", "#433E6B", "#A9A5C2"),
        ("Fg", "#F3F1FF", "#1B1636"),
        ("Muted", "#9D98C4", "#514D6D"),
        ("Faint", "#5D5888", "#706C8C"),
        ("Ink", "#0B0A17", "#FFFFFF"),
        ("ThumbBrush", "#2F2A55", "#CBC7DE"),
        ("ThumbHover", "#5D5888", "#9794AD"),
        ("ThumbDrag", "#8A73EA", "#6A55D8"),
        ("Accent", "#A08CF5", "#6A55D8"),
        ("AccentCyan", "#7DE3FF", "#1C9CC4"),
        ("AccentPink", "#FF9FD6", "#D2468F"),
        ("OnAccent", "#14122A", "#FFFFFF"),
        ("NavActive", "#2A2452", "#E4DCFF"),
        (SystemColors.ControlBrushKey, "#0B0A17", "#F6F4FF"),
        (SystemColors.HighlightBrushKey, "#231F42", "#E6E2F6"),
        (SystemColors.InactiveSelectionHighlightBrushKey, "#231F42", "#E6E2F6"),
    };

    private static Color Hex(string h) => (Color)ColorConverter.ConvertFromString(h);

    public static void Apply(bool light)
    {
        IsLight = light;
        var res = Application.Current.Resources;
        foreach (var (key, dark, lightHex) in Palette)
        {
            var color = (Color)ColorConverter.ConvertFromString(light ? lightHex : dark);
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            res[key] = brush; // o XAML usa DynamicResource: trocar o pincel atualiza todos os controles na hora
        }

        // Fundo da janela: brilho lilás saindo do canto superior esquerdo
        var glow = new RadialGradientBrush
        {
            Center = new Point(0.08, 0), GradientOrigin = new Point(0.08, 0), RadiusX = 0.9, RadiusY = 1.1,
            GradientStops =
            {
                new GradientStop(Hex(light ? "#E7E0FF" : "#221A4A"), 0),
                new GradientStop(Hex(light ? "#F6F4FF" : "#0B0A17"), 1),
            },
        };
        glow.Freeze();
        res["BgGlow"] = glow;
    }
}
