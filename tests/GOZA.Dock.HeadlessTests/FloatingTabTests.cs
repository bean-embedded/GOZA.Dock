using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using GOZA.Dock.Controls;
using Xunit;

namespace GOZA.Dock.HeadlessTests;

public class FloatingTabTests
{
    private sealed class Draft(string name) : TestTab(name, reuse: false), IDockTabCloseGuard
    {
        public int CloseRequests { get; private set; }
        public bool AllowClose { get; set; }
        public string Text { get; set; } = "unsaved";
        public ValueTask<bool> CanCloseAsync(CancellationToken token = default) { CloseRequests++; return new(AllowClose); }
    }

    private sealed class ClosedCounter : ICommand
    {
        public int Count { get; private set; }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => Count++;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }

    private static (Window, DockRegion) Child(TestWorkspace w)
    {
        var child = Assert.IsType<Window>(Assert.Single(w.Window.OwnedWindows));
        child.UpdateLayout();
        w.Flush();
        return (child, Assert.Single(child.GetVisualDescendants().OfType<DockRegion>()));
    }

    [AvaloniaFact]
    public void FrameCloseRestoresOrderInstanceSelectionAndDraftWithoutClosingTab()
    {
        var a = new Draft("A"); var b = new Draft("B"); var c = new Draft("C");
        var tabs = new ObservableCollection<IDockTabItem> { a, b, c };
        using var w = new TestWorkspace(tabs);
        var manager = new FloatingTabManager(w.Window, w.Right);
        var closed = new ClosedCounter(); w.Left.TabClosedCommand = closed;
        Assert.True(manager.TryFloat(w.Left, b));
        var (child, region) = Child(w);
        Assert.Same(b, region.SelectedItem);
        Assert.IsType<TestSurface>(region.ActiveContent); // original shell-scoped data template
        Assert.Equal(new IDockTabItem[] { a, c }, tabs);
        b.Text = "edited while floating";
        child.Close(); w.Flush();
        Assert.Empty(w.Window.OwnedWindows);
        Assert.Equal(new IDockTabItem[] { a, b, c }, tabs);
        Assert.Same(b, w.Left.SelectedItem);
        Assert.Equal("edited while floating", b.Text);
        Assert.Equal(0, b.CloseRequests); Assert.Equal(0, closed.Count);
    }

    [AvaloniaFact]
    public void CanWrapTheShellAndConfigureTheWindowBeforeShow()
    {
        var tab = new Draft("B"); var tabs = new ObservableCollection<IDockTabItem> { tab };
        using var w = new TestWorkspace(tabs);
        var calls = 0;
        var manager = new FloatingTabManager(w.Window) { ConfigureWindow = c =>
        {
            calls++;
            Assert.Same(tab, c.Tab);
            Assert.False(c.Window.IsVisible);
            Assert.Contains("dock-floating-window", c.Window.Classes);
            c.Window.WindowDecorations = WindowDecorations.None;
            c.Window.Width = 600;
            c.Window.Content = new Border { Child = c.Shell };
            c.Region.HeaderContent = new Button { Content = "Return" };
        } };
        Assert.True(manager.TryFloat(w.Left, tab));
        var (child, region) = Child(w);
        Assert.Equal(1, calls);
        Assert.Equal(WindowDecorations.None, child.WindowDecorations);
        Assert.Equal(600d, child.Width);
        Assert.IsType<DockShell>(Assert.IsType<Border>(child.Content).Child);
        Assert.Same(tab, region.SelectedItem);
        child.Close(); w.Flush();
        Assert.Same(tab, Assert.Single(tabs)); Assert.Equal(0, tab.CloseRequests);
    }

    [AvaloniaFact]
    public void CustomContentMissingTheShellDoesNotLoseTheTab()
    {
        var tab = new Draft("B"); var tabs = new ObservableCollection<IDockTabItem> { tab };
        using var w = new TestWorkspace(tabs);
        var manager = new FloatingTabManager(w.Window) { ConfigureWindow = c => c.Window.Content = new Border() };
        Assert.Throws<InvalidOperationException>(() => manager.TryFloat(w.Left, tab));
        w.Flush(); Assert.Empty(w.Window.OwnedWindows);
        Assert.Same(tab, Assert.Single(tabs)); Assert.Same(tab, w.Left.SelectedItem);
    }

    [AvaloniaFact]
    public async Task RealCloseCanBeVetoedThenClosesWindowWithoutReturning()
    {
        var tab = new Draft("B"); var tabs = new ObservableCollection<IDockTabItem> { tab };
        using var w = new TestWorkspace(tabs);
        var manager = new FloatingTabManager(w.Window);
        var closed = new ClosedCounter(); w.Left.TabClosedCommand = closed;
        Assert.True(manager.TryFloat(w.Left, tab));
        var (child, region) = Child(w);
        Assert.False(await region.CloseTabAsync(tab)); w.Flush();
        Assert.True(child.IsVisible); Assert.Same(tab, region.SelectedItem); Assert.Equal(0, closed.Count);
        tab.AllowClose = true;
        Assert.True(await region.CloseTabAsync(tab)); w.Flush();
        Assert.Empty(tabs); Assert.Empty(w.Window.OwnedWindows);
        Assert.Equal(2, tab.CloseRequests); Assert.Equal(1, closed.Count);
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void UnavailableOriginUsesFallbackOrKeepsWindow(bool fallback)
    {
        var tab = new Draft("B"); var tabs = new ObservableCollection<IDockTabItem> { tab };
        using var w = new TestWorkspace(tabs);
        var manager = new FloatingTabManager(w.Window, fallback ? w.Right : null);
        Assert.True(manager.TryFloat(w.Left, tab)); var (child, region) = Child(w);
        w.Left.ItemsSource = ArrayList.ReadOnly(new ArrayList());
        child.Close(); w.Flush();
        Assert.Equal(!fallback, child.IsVisible);
        Assert.Same(tab, fallback ? w.Right.SelectedItem : region.SelectedItem);
    }

    [AvaloniaFact]
    public void CachedSurfaceCannotFloatAndOwnerShutdownDoesNotReturnTabs()
    {
        var cached = new TestTab("Cached"); var draft = new Draft("B");
        var tabs = new ObservableCollection<IDockTabItem> { cached, draft };
        using var w = new TestWorkspace(tabs); var manager = new FloatingTabManager(w.Window);
        Assert.False(manager.TryFloat(w.Left, cached)); Assert.Empty(w.Window.OwnedWindows);
        Assert.True(manager.TryFloat(w.Left, draft)); w.Window.Close(); w.Flush();
        Assert.Empty(w.Window.OwnedWindows); Assert.Same(cached, Assert.Single(tabs));
    }

    [AvaloniaFact]
    public void PointerTearOffAndRedockToDifferentRegion()
    {
        var draft = new Draft("B"); var tabs = new ObservableCollection<IDockTabItem> { draft };
        using var w = new TestWorkspace(tabs); _ = new FloatingTabManager(w.Window);
        w.Drag(w.HeaderPoint(w.Left, 0), new Point(w.Window.ClientSize.Width + 40, 100));
        var (child, region) = Child(w);
        child.Position = new PixelPoint(w.Window.Position.X + 910, w.Window.Position.Y + 20);
        var container = region.GetVisualDescendants().OfType<TabStrip>().Single().ContainerFromIndex(0)!;
        var label = container.GetVisualDescendants().OfType<TextBlock>().First();
        var start = label.TranslatePoint(new Point(label.Bounds.Width / 2, label.Bounds.Height / 2), child)!.Value;
        var end = child.PointToClient(w.Right.PointToScreen(new Point(w.Right.Bounds.Width - 50, 80)));
        child.MouseDown(start, MouseButton.Left); child.MouseMove(start + new Vector(15, 0));
        Assert.Equal(0d, container.Opacity);
        child.MouseMove(end); child.MouseUp(end, MouseButton.Left); w.Flush();
        Assert.Empty(w.Window.OwnedWindows); Assert.Same(draft, w.Right.SelectedItem); Assert.Empty(tabs);
    }

    [AvaloniaFact]
    public void EscapeDuringDragPreventsTearOff()
    {
        var draft = new Draft("B"); var tabs = new ObservableCollection<IDockTabItem> { draft };
        using var w = new TestWorkspace(tabs); _ = new FloatingTabManager(w.Window);
        var start = w.HeaderPoint(w.Left, 0);
        w.Window.MouseDown(start, MouseButton.Left); w.Window.MouseMove(start + new Vector(20, 0));
        w.Window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
        var end = new Point(900, 100); w.Window.MouseMove(end); w.Window.MouseUp(end, MouseButton.Left); w.Flush();
        Assert.Empty(w.Window.OwnedWindows); Assert.Same(draft, Assert.Single(tabs));
    }
}
