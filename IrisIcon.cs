using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace IrisExplode;

/// <summary>
/// Ícone do conjunto "luar violeta": traço em grade 24×24, na cor do texto do controle onde está, com um detalhe dourado.
/// </summary>
public sealed class IrisIcon : FrameworkElement
{
    public static readonly DependencyProperty KindProperty = DependencyProperty.Register(
        nameof(Kind), typeof(string), typeof(IrisIcon), new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ForegroundProperty = TextElement.ForegroundProperty.AddOwner(
        typeof(IrisIcon), new FrameworkPropertyMetadata(Brushes.White,
            FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

    public string Kind
    {
        get => (string)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public IrisIcon()
    {
        Width = 16;
        Height = 16;
        VerticalAlignment = VerticalAlignment.Center;
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (!Data.TryGetValue(Kind, out var icon)) return;
        var pen = new Pen(Foreground, 1.6)
        {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round,
        };
        dc.PushTransform(new ScaleTransform(ActualWidth / 24, ActualHeight / 24));
        dc.DrawGeometry(null, pen, Geometry.Parse(icon.Line));
        if (icon.Detail != null) dc.DrawGeometry((Brush)FindResource("Gold"), null, Geometry.Parse(icon.Detail));
        dc.Pop();
    }

    private static readonly Dictionary<string, (string Line, string? Detail)> Data = new()
    {
        ["dash"] = ("M3.5 11L12 4l8.5 7M5.5 9.5V20h13V9.5", "M12 12.1L14.4 14.5L12 16.9L9.6 14.5Z"),
        ["system"] = ("M5.5 4h13.0a2.5 2.5 0 0 1 2.5 2.5v7.5a2.5 2.5 0 0 1 -2.5 2.5h-13.0a2.5 2.5 0 0 1 -2.5 -2.5v-7.5a2.5 2.5 0 0 1 2.5 -2.5ZM9 20h6M12 16.5V20", "M12 7.999999999999999L14.2 10.2L12 12.399999999999999L9.8 10.2Z"),
        ["sensors"] = ("M2.5 13h4l2.5-7 4.5 12 2.5-7 1 2h4.5", null),
        ["gpu"] = ("M3 4v16M5 6.5h14a2 2 0 0 1 2 2v6a2 2 0 0 1 -2 2h-14a2 2 0 0 1 -2 -2v-6a2 2 0 0 1 2 -2ZM6.4 11.5a2.6 2.6 0 1 0 5.2 0a2.6 2.6 0 1 0 -5.2 0ZM15 9.5h3M15 13.5h3M7 16.5v2.5h7v-2.5", "M9 10.4L10.1 11.5L9 12.6L7.9 11.5Z"),
        ["disks"] = ("M7 3.5h10a3 3 0 0 1 3 3v11a3 3 0 0 1 -3 3h-10a3 3 0 0 1 -3 -3v-11a3 3 0 0 1 3 -3ZM8 10.5a4 4 0 1 0 8 0a4 4 0 1 0 -8 0ZM8 17.5h2.5", "M12 9.0L13.5 10.5L12 12.0L10.5 10.5Z"),
        ["energy"] = ("M3 12a9 9 0 1 0 18 0a9 9 0 1 0 -18 0Z", "M13.2 5.5L8 13h3.6l-.8 5.5L16 11h-3.6Z"),
        ["net"] = ("M3 9.5a13 13 0 0 1 18 0M6 13a8.5 8.5 0 0 1 12 0M9 16.4a4.2 4.2 0 0 1 6 0", "M12 17.7L13.7 19.4L12 21.099999999999998L10.3 19.4Z"),
        ["library"] = ("M4.7 4h2.1a1.2 1.2 0 0 1 1.2 1.2v13.6a1.2 1.2 0 0 1 -1.2 1.2h-2.1a1.2 1.2 0 0 1 -1.2 -1.2v-13.6a1.2 1.2 0 0 1 1.2 -1.2ZM10.7 4h2.1a1.2 1.2 0 0 1 1.2 1.2v13.6a1.2 1.2 0 0 1 -1.2 1.2h-2.1a1.2 1.2 0 0 1 -1.2 -1.2v-13.6a1.2 1.2 0 0 1 1.2 -1.2ZM15.6 5.4l3.4-.8 3 14.6-3.4.8Z", null),
        ["fps"] = ("M3.5 17a8.5 8.5 0 1 1 17 0M12 17l4.5-6M3.5 20h17", "M12 15.2L13.8 17L12 18.8L10.2 17Z"),
        ["bottleneck"] = ("M6 3.5h12M6 20.5h12M7 3.5c0 5 3.8 5.5 3.8 8.5S7 15.5 7 20.5M17 3.5c0 5-3.8 5.5-3.8 8.5s3.8 3.5 3.8 8.5", "M12 15.399999999999999L13.8 17.2L12 19.0L10.2 17.2Z"),
        ["overlay"] = ("M5.5 5h13.0a2.5 2.5 0 0 1 2.5 2.5v9.0a2.5 2.5 0 0 1 -2.5 2.5h-13.0a2.5 2.5 0 0 1 -2.5 -2.5v-9.0a2.5 2.5 0 0 1 2.5 -2.5Z", "M13.5 7.5h4a1 1 0 0 1 1 1v2a1 1 0 0 1 -1 1h-4a1 1 0 0 1 -1 -1v-2a1 1 0 0 1 1 -1Z"),
        ["bench"] = ("M4.5 13.5a7.5 7.5 0 1 0 15.0 0a7.5 7.5 0 1 0 -15.0 0ZM12 13.5V9.5M9.5 2.8h5M12 3v3M18 7.5l1.6-1.6", "M12 11.8L13.7 13.5L12 15.2L10.3 13.5Z"),
        ["stress"] = ("M12 3c1 4-5.5 6-5.5 11.5a5.5 5.5 0 0 0 11 0C17.500 11 15 9.500 14.5 7c-2 1.2-2.6 3-2.5 4.5C10 10 11 6 12 3Z", "M12 13.2Q12.5 15.5 14.8 16Q12.5 16.5 12 18.8Q11.5 16.5 9.2 16Q11.5 15.5 12 13.2Z"),
        ["oc"] = ("M5 13l7-6 7 6M5 19l7-6 7 6", "M12 1.0Q12.5 3.3 14.8 3.8Q12.5 4.3 12 6.6Q11.5 4.3 9.2 3.8Q11.5 3.3 12 1.0Z"),
        ["optimize"] = ("M14.5 5.5L5 15l4 4 9.5-9.5M13 7l4 4", "M6 2.2Q6.68 5.32 9.8 6Q6.68 6.68 6 9.8Q5.32 6.68 2.2 6Q5.32 5.32 6 2.2ZM19 15.2Q19.5 17.5 21.8 18Q19.5 18.5 19 20.8Q18.5 18.5 16.2 18Q18.5 17.5 19 15.2Z"),
        ["startup"] = ("M7.5 6.3a8.5 8.5 0 1 0 9 0M12 3v8", null),
        ["apps"] = ("M12 3.5v10M7.8 9.6L12 13.8l4.2-4.2M4 15v3.5a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V15", null),
        ["drivers"] = ("M8.5 6.5h7a2 2 0 0 1 2 2v7a2 2 0 0 1 -2 2h-7a2 2 0 0 1 -2 -2v-7a2 2 0 0 1 2 -2ZM9.5 3v3.5M14.5 3v3.5M9.5 17.5V21M14.5 17.5V21M3 9.5h3.5M3 14.5h3.5M17.5 9.5H21M17.5 14.5H21", "M12 9.6L14.4 12L12 14.4L9.6 12Z"),
        ["rgb"] = ("M7 12a5 5 0 1 0 10 0a5 5 0 1 0 -10 0ZM12 2v2.5M12 19.5V22M2 12h2.5M19.5 12H22M5 5l1.8 1.8M17.2 17.2L19 19M5 19l1.8-1.8M17.2 6.8L19 5", "M12 8Q12.72 11.28 16 12Q12.72 12.72 12 16Q11.28 12.72 8 12Q11.28 11.28 12 8Z"),
        ["ports"] = ("M3 8h18l-2.2 8H5.2Z", "M7 11a1 1 0 1 0 2 0a1 1 0 1 0 -2 0ZM11 11a1 1 0 1 0 2 0a1 1 0 1 0 -2 0ZM15 11a1 1 0 1 0 2 0a1 1 0 1 0 -2 0ZM9 13.6a1 1 0 1 0 2 0a1 1 0 1 0 -2 0ZM13 13.6a1 1 0 1 0 2 0a1 1 0 1 0 -2 0Z"),
        ["serial"] = ("M12 21V4M9.5 6.5L12 3.5l2.5 3M12 16l-5-3.5V10M12 13.5l5-3V8.5", "M10.2 20a1.8 1.8 0 1 0 3.6 0a1.8 1.8 0 1 0 -3.6 0ZM5.3 9a1.7 1.7 0 1 0 3.4 0a1.7 1.7 0 1 0 -3.4 0ZM16.0 5.5h2.0a0.5 0.5 0 0 1 0.5 0.5v2.0a0.5 0.5 0 0 1 -0.5 0.5h-2.0a0.5 0.5 0 0 1 -0.5 -0.5v-2.0a0.5 0.5 0 0 1 0.5 -0.5Z"),
        ["sun"] = ("M8 12a4 4 0 1 0 8 0a4 4 0 1 0 -8 0ZM12 3v2M12 19v2M3 12h2M19 12h2M5.6 5.6L7 7M17 17l1.4 1.4M5.6 18.4L7 17M17 7l1.4-1.4", null),
        ["moon"] = ("M19.5 14.5A8 8 0 0 1 9.5 4.5a8 8 0 1 0 10 10Z", null),
        ["min"] = ("M6 12h12", null),
        ["max"] = ("M8.5 6h7.0a2.5 2.5 0 0 1 2.5 2.5v7.0a2.5 2.5 0 0 1 -2.5 2.5h-7.0a2.5 2.5 0 0 1 -2.5 -2.5v-7.0a2.5 2.5 0 0 1 2.5 -2.5Z", null),
        ["restore"] = ("M7 8.5h6.5a2 2 0 0 1 2 2v6.5a2 2 0 0 1 -2 2h-6.5a2 2 0 0 1 -2 -2v-6.5a2 2 0 0 1 2 -2ZM8.5 8.5V7a2 2 0 0 1 2-2H17a2 2 0 0 1 2 2v6.5a2 2 0 0 1-2 2h-1.5", null),
        ["close"] = ("M6.5 6.5l11 11M17.5 6.5l-11 11", null),
        ["go"] = ("M5 12h14M13 6l6 6-6 6", null),
        ["refresh"] = ("M19 12a7 7 0 1 1-2.2-5.1M17.5 3v4.2h-4.2", null),
    };
}
