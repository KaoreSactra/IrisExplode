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
        // Paleta "luar violeta" (o menu lateral é sempre noturno: cores fixas em MainWindow.xaml)
        ("Bg", "#17142F", "#FBF9FD"),
        ("Panel", "#1C1938", "#F1EDF8"),
        ("Card", "#211D42", "#FFFFFF"),
        ("Hover", "#2F2958", "#E6DCF2"),
        ("Line", "#3B3466", "#D9CFE8"),
        ("LineStrong", "#5A5290", "#A796C6"),
        ("Fg", "#F5F1FB", "#211A3A"),
        ("Muted", "#BFB6D6", "#5D5675"),
        ("Faint", "#948CB4", "#6F688A"),
        ("Ink", "#17142F", "#FFFFFF"),
        ("ThumbBrush", "#3B3466", "#D9CFE8"),
        ("ThumbHover", "#6A45A0", "#B79AD9"),
        ("ThumbDrag", "#B79AD9", "#6A45A0"),
        ("Accent", "#B79AD9", "#6A45A0"),
        ("AccentCyan", "#C7A252", "#9A7A2E"),
        ("AccentPink", "#F4D9D6", "#A8607A"),
        ("OnAccent", "#100E26", "#FFFFFF"),
        ("NavActive", "#2F2958", "#E6DCF2"),
        ("Title", "#E6DCF2", "#3D2466"),
        ("PrimaryBg", "#F5F1FB", "#6A45A0"),
        ("PrimaryFg", "#3D2466", "#FFFFFF"),
        ("Selected", "#6A45A0", "#3D2466"),
        ("OnSelected", "#FFFFFF", "#FFFFFF"),
        (SystemColors.ControlBrushKey, "#17142F", "#FBF9FD"),
        (SystemColors.HighlightBrushKey, "#2F2958", "#E6DCF2"),
        (SystemColors.InactiveSelectionHighlightBrushKey, "#2F2958", "#E6DCF2"),
    };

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
    }
}
