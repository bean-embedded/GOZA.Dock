using Avalonia.Controls;
using GOZA.Dock.Controls;

namespace GOZA.Dock;

/// <summary>Styling context for one new desktop floating window, before it is shown.</summary>
public sealed class FloatingWindowContext
{
    internal FloatingWindowContext(Window window, DockShell shell, DockRegion region, IDockTabItem tab) =>
        (Window, Shell, Region, Tab) = (window, shell, region, tab);

    /// <summary>The managed window. Configure its decorations, classes, dimensions, etc.; do not show it yourself.</summary>
    public Window Window { get; }

    /// <summary>The managed shell. Used as the default window content. To wrap it, include this same shell in a custom Window.Content.</summary>
    public DockShell Shell { get; }

    /// <summary>The floating region. Its HeaderContent slot can host custom drag handles and return buttons.</summary>
    public DockRegion Region { get; }

    /// <summary>The tab being floated. The source still owns it during configuration.</summary>
    public IDockTabItem Tab { get; }
}
