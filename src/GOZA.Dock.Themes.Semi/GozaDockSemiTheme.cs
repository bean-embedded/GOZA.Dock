using Avalonia.Styling;
using GOZA.Dock.Controls;

namespace GOZA.Dock.Themes.Semi;

/// <summary>Add after SemiTheme in Application.Styles. The core library never loads Semi itself.</summary>
public sealed class GozaDockSemiTheme : Styles
{
    public GozaDockSemiTheme() => Add(new Style(x => x.OfType<DockShell>())
    {
        Setters = { new Setter(DockShell.ThemePaletteProperty, new SemiPalette()) }
    });
}
