using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DeviceSense.UI.Controls;

/// <summary>
/// Lightweight vector icon control using Material Design style path data. This keeps the UI premium
/// and font-independent while avoiding emoji glyphs.
/// </summary>
public sealed class MaterialIcon : Viewbox
{
    private readonly Path _path;

    public static readonly DependencyProperty KindProperty = DependencyProperty.Register(
        nameof(Kind), typeof(string), typeof(MaterialIcon),
        new PropertyMetadata("dashboard", OnKindChanged));

    public static readonly DependencyProperty FillProperty = DependencyProperty.Register(
        nameof(Fill), typeof(Brush), typeof(MaterialIcon),
        new PropertyMetadata(new SolidColorBrush(Color.FromRgb(139, 156, 200)), OnFillChanged));

    public string Kind
    {
        get => (string)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public Brush Fill
    {
        get => (Brush)GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    public MaterialIcon()
    {
        Stretch = Stretch.Uniform;
        Width = 18;
        Height = 18;
        _path = new Path
        {
            Data = Geometry.Parse(Icons["dashboard"]),
            Fill = Fill,
            Stretch = Stretch.Uniform
        };
        Child = _path;
    }

    private static void OnKindChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MaterialIcon icon)
        {
            var key = (e.NewValue as string ?? "dashboard").Trim().ToLowerInvariant();
            icon._path.Data = Geometry.Parse(Icons.TryGetValue(key, out var path) ? path : Icons["dashboard"]);
        }
    }

    private static void OnFillChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is MaterialIcon icon)
            icon._path.Fill = (Brush)e.NewValue;
    }

    private static readonly Dictionary<string, string> Icons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["dashboard"] = "M3,3 L10,3 L10,10 L3,10 Z M14,3 L21,3 L21,6.5 L14,6.5 Z M14,9.5 L21,9.5 L21,21 L14,21 Z M3,14 L10,14 L10,21 L3,21 Z",
        ["speed"] = "M12,3 A9,9 0 0 1 21,12 C21,14.2 20.2,16.3 18.8,18 L16.8,16 C17.6,14.9 18,13.5 18,12 A6,6 0 0 0 6,12 C6,13.5 6.4,14.9 7.2,16 L5.2,18 C3.8,16.3 3,14.2 3,12 A9,9 0 0 1 12,3 Z M11,12.5 L16.5,7 L17.9,8.4 L12.5,14 Z",
        ["storage"] = "M12,3 C7,3 3,4.8 3,7 L3,17 C3,19.2 7,21 12,21 C17,21 21,19.2 21,17 L21,7 C21,4.8 17,3 12,3 Z M12,5 C16.2,5 19,6.2 19,7 C19,7.8 16.2,9 12,9 C7.8,9 5,7.8 5,7 C5,6.2 7.8,5 12,5 Z M5,10.1 C6.6,11.2 9.1,12 12,12 C14.9,12 17.4,11.2 19,10.1 L19,13 C19,13.8 16.2,15 12,15 C7.8,15 5,13.8 5,13 Z M5,16.1 C6.6,17.2 9.1,18 12,18 C14.9,18 17.4,17.2 19,16.1 L19,17 C19,17.8 16.2,19 12,19 C7.8,19 5,17.8 5,17 Z",
        ["battery"] = "M3,7 L18,7 C19.1,7 20,7.9 20,9 L20,10 L22,10 L22,14 L20,14 L20,15 C20,16.1 19.1,17 18,17 L3,17 C1.9,17 1,16.1 1,15 L1,9 C1,7.9 1.9,7 3,7 Z M4,9 L4,15 L15,15 L15,9 Z",
        ["wifi"] = "M12,18.5 L15,15.5 C13.3,13.8 10.7,13.8 9,15.5 Z M5.5,12 L7.7,14.2 C10.1,12 13.9,12 16.3,14.2 L18.5,12 C14.8,8.8 9.2,8.8 5.5,12 Z M1.5,8 L3.7,10.2 C8.3,6.1 15.7,6.1 20.3,10.2 L22.5,8 C16.5,2.8 7.5,2.8 1.5,8 Z",
        ["security"] = "M12,2 L20,5 L20,11 C20,16.1 16.6,20.8 12,22 C7.4,20.8 4,16.1 4,11 L4,5 Z M10.8,15.5 L17,9.3 L15.6,7.9 L10.8,12.7 L8.4,10.3 L7,11.7 Z",
        ["health"] = "M12,21 C9,18.2 4,14.2 4,9 A4,4 0 0 1 11,6 L12,7 L13,6 A4,4 0 0 1 20,9 C20,14.2 15,18.2 12,21 Z M6,9 C6,12.6 9.6,15.9 12,18.2 C14.4,15.9 18,12.6 18,9 A2,2 0 0 0 14.4,7.8 L12,10.2 L9.6,7.8 A2,2 0 0 0 6,9 Z",
        ["mouse"] = "M12,2 A6,6 0 0 1 18,8 L18,16 A6,6 0 0 1 6,16 L6,8 A6,6 0 0 1 12,2 Z M11,4.1 A4,4 0 0 0 8,8 L8,11 L11,11 Z M13,4.1 L13,11 L16,11 L16,8 A4,4 0 0 0 13,4.1 Z",
        ["apps"] = "M4,4 L9,4 L9,9 L4,9 Z M10.5,4 L15.5,4 L15.5,9 L10.5,9 Z M17,4 L22,4 L22,9 L17,9 Z M4,10.5 L9,10.5 L9,15.5 L4,15.5 Z M10.5,10.5 L15.5,10.5 L15.5,15.5 L10.5,15.5 Z M17,10.5 L22,10.5 L22,15.5 L17,15.5 Z M4,17 L9,17 L9,22 L4,22 Z M10.5,17 L15.5,17 L15.5,22 L10.5,22 Z M17,17 L22,17 L22,22 L17,22 Z",
        ["insights"] = "M9,21 L15,21 L15,19 L9,19 Z M12,2 A7,7 0 0 0 8,14.7 L8,17 L16,17 L16,14.7 A7,7 0 0 0 12,2 Z M12,4 A5,5 0 0 1 14,13 L14,15 L10,15 L10,13 A5,5 0 0 1 12,4 Z",
        ["auto_awesome"] = "M19,3 L20.4,6.6 L24,8 L20.4,9.4 L19,13 L17.6,9.4 L14,8 L17.6,6.6 Z M8,4 L10.2,9.8 L16,12 L10.2,14.2 L8,20 L5.8,14.2 L0,12 L5.8,9.8 Z M18,15 L19,17.6 L21.6,18.6 L19,19.6 L18,22 L17,19.6 L14.4,18.6 L17,17.6 Z",
        ["search"] = "M10,4 A6,6 0 1 0 10,16 A6,6 0 0 0 10,4 Z M10,6 A4,4 0 1 1 10,14 A4,4 0 0 1 10,6 Z M15,14 L21,20 L19.5,21.5 L13.5,15.5 Z",
        ["refresh"] = "M17.7,6.3 A8,8 0 1 0 20,12 L18,12 A6,6 0 1 1 16.2,7.8 L13,11 L13,3 L21,3 Z",
        ["settings"] = "M19.4,13.5 C19.5,13 19.5,12.5 19.5,12 C19.5,11.5 19.5,11 19.4,10.5 L21.5,8.9 L19.5,5.5 L17,6.5 C16.2,5.9 15.5,5.5 14.6,5.2 L14.2,2.5 L9.8,2.5 L9.4,5.2 C8.5,5.5 7.8,5.9 7,6.5 L4.5,5.5 L2.5,8.9 L4.6,10.5 C4.5,11 4.5,11.5 4.5,12 C4.5,12.5 4.5,13 4.6,13.5 L2.5,15.1 L4.5,18.5 L7,17.5 C7.8,18.1 8.5,18.5 9.4,18.8 L9.8,21.5 L14.2,21.5 L14.6,18.8 C15.5,18.5 16.2,18.1 17,17.5 L19.5,18.5 L21.5,15.1 Z M12,8 A4,4 0 1 1 12,16 A4,4 0 0 1 12,8 Z",
        ["light_mode"] = "M12,7 A5,5 0 1 1 12,17 A5,5 0 0 1 12,7 Z M11,1 L13,1 L13,4 L11,4 Z M11,20 L13,20 L13,23 L11,23 Z M1,11 L4,11 L4,13 L1,13 Z M20,11 L23,11 L23,13 L20,13 Z M4.2,2.8 L6.3,4.9 L4.9,6.3 L2.8,4.2 Z M17.7,19.1 L19.8,21.2 L21.2,19.8 L19.1,17.7 Z M2.8,19.8 L4.2,21.2 L6.3,19.1 L4.9,17.7 Z M17.7,4.9 L19.8,2.8 L21.2,4.2 L19.1,6.3 Z",
        ["download"] = "M5,20 L19,20 L19,18 L5,18 Z M11,4 L13,4 L13,12 L16,9 L17.4,10.4 L12,15.8 L6.6,10.4 L8,9 L11,12 Z",
        ["check_circle"] = "M12,2 A10,10 0 1 0 12,22 A10,10 0 0 0 12,2 Z M10.5,15.8 L6.8,12.1 L8.2,10.7 L10.5,13 L15.8,7.7 L17.2,9.1 Z",
        ["warning"] = "M1,21 L12,2 L23,21 Z M13,18 L11,18 L11,16 L13,16 Z M13,14 L11,14 L11,9 L13,9 Z",
        ["error"] = "M12,2 A10,10 0 1 0 12,22 A10,10 0 0 0 12,2 Z M8,7 L12,11 L16,7 L17,8 L13,12 L17,16 L16,17 L12,13 L8,17 L7,16 L11,12 L7,8 Z",
        ["memory"] = "M7,4 L17,4 C18.1,4 19,4.9 19,6 L19,18 C19,19.1 18.1,20 17,20 L7,20 C5.9,20 5,19.1 5,18 L5,6 C5,4.9 5.9,4 7,4 Z M8,7 L8,17 L16,17 L16,7 Z M2,8 L5,8 L5,10 L2,10 Z M2,14 L5,14 L5,16 L2,16 Z M19,8 L22,8 L22,10 L19,10 Z M19,14 L22,14 L22,16 L19,16 Z",
        ["laptop"] = "M4,5 L20,5 L20,16 L4,16 Z M6,7 L6,14 L18,14 L18,7 Z M2,18 L22,18 L20,20 L4,20 Z",
        ["bolt"] = "M13,2 L4,14 L11,14 L10,22 L20,10 L13,10 Z",
        ["send"] = "M2,21 L23,12 L2,3 L2,10 L17,12 L2,14 Z",
        ["more"] = "M6,10 A2,2 0 1 0 6,14 A2,2 0 0 0 6,10 Z M12,10 A2,2 0 1 0 12,14 A2,2 0 0 0 12,10 Z M18,10 A2,2 0 1 0 18,14 A2,2 0 0 0 18,10 Z",
        ["history"] = "M12,3 A9,9 0 1 1 5.6,5.6 L4,4 L4,10 L10,10 L7,7 A7,7 0 1 0 12,5 Z M11,7 L13,7 L13,12 L17,14 L16,15.7 L11,13 Z",
        ["factory"] = "M3,21 L3,10 L8,14 L8,10 L13,14 L13,10 L21,14 L21,21 Z M5,16 L5,19 L19,19 L19,15 L15,13 L15,16 L10,13 L10,16 L5,13 Z",
        ["firewall"] = "M4,4 L20,4 L20,20 L4,20 Z M6,6 L6,10 L10,10 L10,6 Z M12,6 L12,10 L18,10 L18,6 Z M6,12 L6,18 L12,18 L12,12 Z M14,12 L14,18 L18,18 L18,12 Z",
        ["home"] = "M3,11 L12,3 L21,11 L19,11 L19,21 L14,21 L14,15 L10,15 L10,21 L5,21 L5,11 Z",
        ["database"] = "M12,3 C7,3 3,4.8 3,7 L3,17 C3,19.2 7,21 12,21 C17,21 21,19.2 21,17 L21,7 C21,4.8 17,3 12,3 Z M12,5 C16,5 19,6.2 19,7 C19,7.8 16,9 12,9 C8,9 5,7.8 5,7 C5,6.2 8,5 12,5 Z",
        ["network"] = "M4,6 A2,2 0 1 1 8,6 A2,2 0 0 1 4,6 Z M16,6 A2,2 0 1 1 20,6 A2,2 0 0 1 16,6 Z M10,18 A2,2 0 1 1 14,18 A2,2 0 0 1 10,18 Z M7.5,7.5 L11,16 L13,16 L16.5,7.5 L14.7,6.8 L12,13 L9.3,6.8 Z",
        ["psychology"] = "M9,3 C6.2,3 4,5.2 4,8 C4,10.1 5.2,11.9 7,12.7 L7,17 L10,17 L10,21 L14,21 L14,17 L17,17 L17,12.7 C18.8,11.9 20,10.1 20,8 C20,5.2 17.8,3 15,3 C13.8,3 12.7,3.5 12,4.3 C11.3,3.5 10.2,3 9,3 Z M9,5 C10.1,5 11,5.9 11,7 L13,7 C13,5.9 13.9,5 15,5 C16.7,5 18,6.3 18,8 C18,9.7 16.7,11 15,11 L15,15 L9,15 L9,11 C7.3,11 6,9.7 6,8 C6,6.3 7.3,5 9,5 Z",
    };
}
