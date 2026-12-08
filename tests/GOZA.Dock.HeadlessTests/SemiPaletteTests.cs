using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using GOZA.Dock.Controls;
using GOZA.Dock.Themes.Semi;
using Semi.Avalonia;
using Xunit;

namespace GOZA.Dock.HeadlessTests;

public class SemiPaletteTests
{
    private sealed class ThemeScope : IDisposable
    {
        private readonly Application app = Application.Current!;
        private readonly ThemeVariant? original = Application.Current!.RequestedThemeVariant;
        private readonly SemiTheme semi = new();
        private readonly GozaDockSemiTheme adapter = new();
        public ThemeScope() { app.Styles.Add(semi); app.Styles.Add(adapter); app.RequestedThemeVariant = ThemeVariant.Light; }
        public void Dispose() { app.Styles.Remove(adapter); app.Styles.Remove(semi); app.RequestedThemeVariant = original; }
    }

    [AvaloniaFact]
    public void ExplicitColorWinsAndClearingItRevealsTheLivePalette()
    {
        using var themes = new ThemeScope();
        using var w = new TestWorkspace(new ObservableCollection<IDockTabItem> { new TestTab("A") });
        w.Shell.TabStripSize = 47;
        w.Shell.ColorTheme = new VsCodeColorTheme("Local", "light", new Dictionary<string,string> { ["surface.background"] = "#123456" });
        var pane = (ISolidColorBrush)w.Left.FindResource(w.Left.ActualThemeVariant, "surface.background")!;
        Assert.Equal(Color.Parse("#123456"), pane.Color);
        w.Shell.ColorTheme = null;
        Assert.Same(w.Shell.FindResource(w.Shell.ActualThemeVariant, "SemiColorBackground0"), w.Left.FindResource(w.Left.ActualThemeVariant, "surface.background"));
        Assert.Equal(47d, w.Shell.Resources[DockThemeResources.TabHeight]);
        w.Shell.ThemePalette = null;
        Assert.NotSame(w.Left.FindResource(w.Left.ActualThemeVariant, "SemiColorBackground0"), w.Left.FindResource(w.Left.ActualThemeVariant, "surface.background"));
    }

    [AvaloniaTheory]
    [InlineData(DockTabStripPlacement.Top, DockTabPresentation.ClassicTabs)]
    [InlineData(DockTabStripPlacement.Bottom, DockTabPresentation.ModernPills)]
    [InlineData(DockTabStripPlacement.Left, DockTabPresentation.ClassicTabs)]
    [InlineData(DockTabStripPlacement.Right, DockTabPresentation.ModernPills)]
    public void RenderedHeadersDropHintAndSplitterUseSemi(DockTabStripPlacement placement, DockTabPresentation presentation)
    {
        using var themes = new ThemeScope();
        using var w = new TestWorkspace(new ObservableCollection<IDockTabItem> { new TestTab("A"), new TestTab("B") });
        w.Shell.TabPresentation = presentation; w.Left.TabStripPlacement = placement; w.Flush();
        var strip = w.Left.GetVisualDescendants().OfType<TabStrip>().Single();
        var item = (TabStripItem)strip.ContainerFromIndex(0)!;
        var surface = item.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_DockTabSurface");
        var hint = w.Right.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_DropHint");
        foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        {
            Application.Current!.RequestedThemeVariant = variant; w.Flush();
            object? Token(string name) => w.Left.FindResource(variant, name);
            Assert.Same(Token(presentation == DockTabPresentation.ClassicTabs ? "SemiColorBackground0" : "SemiColorPrimaryLight"), surface.Background);
            Assert.Same(Token("SemiColorFill1"), hint.Background); Assert.Same(Token("SemiColorPrimary"), hint.BorderBrush);
            var splitter = w.Shell.GetVisualDescendants().OfType<DockSplitter>().Single();
            Assert.Same(Token("SemiColorPrimary"), DockThemeBrushHelper.Resolve("sash.hoverBorder", Brushes.Red, splitter));
            var focus = item.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_TabKeyboardFocus");
            Assert.Equal(new Thickness(1), focus.BorderThickness); Assert.Same(Token("SemiColorFocusBorder"), focus.BorderBrush);
        }
        w.DragToRegion(w.Left, 0, w.Right); Assert.Equal("A", ((IDockTabItem)w.Right.SelectedItem!).Header);
    }

    [AvaloniaFact]
    public void OpenFloatingEditorFollowsThemeAndReturnsToOrigin()
    {
        using var themes = new ThemeScope();
        var a = new TestTab("A", false); var b = new TestTab("B", false); var c = new TestTab("C", false);
        var tabs = new ObservableCollection<IDockTabItem> { a, b, c };
        using var w = new TestWorkspace(tabs);
        var manager = new FloatingTabManager(w.Window) { ConfigureWindow = c => c.Window.WindowDecorations = WindowDecorations.BorderOnly };
        Assert.NotNull(w.Shell.ThemePalette);
        Assert.True(manager.TryFloat(w.Left, b)); w.Flush();
        var win = Assert.IsType<Window>(Assert.Single(w.Window.OwnedWindows));
        var floating = win.GetVisualDescendants().OfType<DockShell>().Single();
        var light = Assert.IsAssignableFrom<ISolidColorBrush>(w.Shell.FindResource(w.Shell.ActualThemeVariant, "SemiColorBackground0"));
        Assert.Same(light, w.Left.FindResource(w.Left.ActualThemeVariant, "surface.background"));
        Assert.Same(light, floating.FindResource(floating.ActualThemeVariant, "surface.background"));
        w.Window.RequestedThemeVariant = ThemeVariant.Dark; w.Flush();
        Assert.Equal(ThemeVariant.Dark, w.Shell.ActualThemeVariant); Assert.Equal(ThemeVariant.Dark, floating.ActualThemeVariant);
        var dark = Assert.IsAssignableFrom<ISolidColorBrush>(w.Shell.FindResource(w.Shell.ActualThemeVariant, "SemiColorBackground0"));
        Assert.NotEqual(light.Color, dark.Color);
        Assert.Same(dark, w.Left.FindResource(w.Left.ActualThemeVariant, "surface.background")); Assert.Same(dark, floating.FindResource(floating.ActualThemeVariant, "surface.background"));
        win.Close(); w.Flush(); Assert.Equal(new IDockTabItem[] { a, b, c }, tabs); Assert.Same(b, w.Left.SelectedItem);
    }
}
