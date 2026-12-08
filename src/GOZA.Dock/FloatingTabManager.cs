using System.Collections;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using Avalonia.VisualTree;
using GOZA.Dock.Controls;

namespace GOZA.Dock;

/// <summary>Opt-in desktop tear-off and return. Create one per workspace window on the UI thread.
/// Each owned window holds one ordinary (non-ReuseSurface) tab. Closing its frame returns the tab.</summary>
public sealed class FloatingTabManager
{
    private static readonly ConditionalWeakTable<Window, FloatingTabManager> Managers = new();
    private readonly Window _owner;
    private readonly DockRegion? _fallback;
    private readonly List<Window> _children = [];

    /// <param name="owner">The desktop window containing the fixed dock regions.</param>
    /// <param name="fallbackRegion">Optional return destination if the original region disappears or rejects the move.</param>
    public FloatingTabManager(Window owner, DockRegion? fallbackRegion = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentNullException.ThrowIfNull(owner);
        if (!Managers.TryAdd(owner, this))
            throw new InvalidOperationException("This window already belongs to a floating-tab workspace.");
        _owner = owner;
        _fallback = fallbackRegion;
        owner.Closed += (_, _) => Managers.Remove(owner);
    }

    /// <summary>Optional UI-thread callback for each new floating window, before it is shown.
    /// All such windows also have the <c>dock-floating-window</c> style class. Existing windows are unchanged.
    /// Leave Window.Content unset to use the supplied shell, or wrap that same shell in custom chrome.</summary>
    public Action<FloatingWindowContext>? ConfigureWindow { get; set; }

    internal static FloatingTabManager? For(Window window) => Managers.TryGetValue(window, out var m) ? m : null;

    /// <summary>Whether this tab can leave its region without discarding a cached control.</summary>
    public bool CanFloat(DockRegion source, IDockTabItem tab) => !tab.ReuseSurface && _owner.IsVisible
        && TopLevel.GetTopLevel(source) == _owner && source.ItemsSource is IList list
        && DockTabCollectionOperations.CanMutate(list) && DockTabCollectionOperations.IndexOfReference(list, tab) >= 0;

    /// <summary>Moves the same tab instance to a new owned window, optionally near a screen-pixel position.</summary>
    public bool TryFloat(DockRegion source, IDockTabItem tab, PixelPoint? position = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        if (!CanFloat(source, tab) || source.ItemsSource is not IList list)
            return false;
        var index = DockTabCollectionOperations.IndexOfReference(list, tab);
        var before = index > 0 ? list[index - 1] : null;
        var after = index + 1 < list.Count ? list[index + 1] : null;
        var items = new ObservableCollection<IDockTabItem>();
        var floating = new DockRegion { ItemsSource = items, ShowTabPlacementButton = false,
            ShowMaximizeButton = false, CanMaximize = false, CanDragTabs = source.CanDragTabs,
            TabStripPlacement = source.TabStripPlacement, TabHeaderTemplate = source.TabHeaderTemplate,
            CloseButtonDisplayMode = source.CloseButtonDisplayMode, TabClosedCommand = source.TabClosedCommand };
        var shell = new DockShell { Content = new Grid { Children = { floating } } };
        if (source.FindDataTemplate(tab) is { } template)
            shell.DataTemplates.Add(template);
        var original = source.GetVisualAncestors().OfType<DockShell>().FirstOrDefault();
        if (original is not null)
        {
            shell.Bind(DockShell.ThemePaletteProperty, original.GetObservable(DockShell.ThemePaletteProperty));
            shell.Bind(DockShell.ColorThemeProperty, original.GetObservable(DockShell.ColorThemeProperty));
            shell.Bind(DockShell.TabStripSizeProperty, original.GetObservable(DockShell.TabStripSizeProperty));
            shell.Bind(DockShell.PanePresentationProperty, original.GetObservable(DockShell.PanePresentationProperty));
            shell.Bind(DockShell.TabPresentationProperty, original.GetObservable(DockShell.TabPresentationProperty));
        }
        var window = new Window { Title = tab.Header, Width = 480, Height = 320,
            MinWidth = 200, MinHeight = 120, ShowInTaskbar = false,
            WindowStartupLocation = position.HasValue ? WindowStartupLocation.Manual : WindowStartupLocation.CenterOwner };
        // Preserve the original floating-window behavior for hosts without a palette.
        if (original?.ThemePalette is not null)
            window.Bind(Window.RequestedThemeVariantProperty, original.GetObservable(TopLevel.ActualThemeVariantProperty));
        window.Classes.Add("dock-floating-window");
        ConfigureWindow?.Invoke(new FloatingWindowContext(window, shell, floating, tab));
        window.Content ??= shell;
        if (position is { } point)
        {
            var screen = _owner.Screens.ScreenFromPoint(point) ?? _owner.Screens.ScreenFromWindow(_owner);
            if (screen is not null)
            {
                var area = screen.WorkingArea;
                // Width/Height may have been changed by the application, or set to Auto (NaN).
                var width = InitialPixels(window.Width, window.MinWidth, window.MaxWidth, screen.Scaling, area.Width);
                var height = InitialPixels(window.Height, window.MinHeight, window.MaxHeight, screen.Scaling, area.Height);
                point = new PixelPoint(Math.Clamp(point.X, area.X, area.Right - width),
                    Math.Clamp(point.Y, area.Y, area.Bottom - height));
            }
            window.Position = point;
        }

        bool closed = false;
        window.Closing += (_, e) =>
        {
            if (e.Cancel || items.Count == 0 || e.CloseReason is WindowCloseReason.OwnerWindowClosing
                or WindowCloseReason.ApplicationShutdown or WindowCloseReason.OSShutdown)
                return;
            bool ReturnTo(DockRegion? target, bool useOrigin)
            {
                if (target is null || TopLevel.GetTopLevel(target) != _owner || target.ItemsSource is not IList dest)
                    return false;
                var insert = dest.Count;
                if (useOrigin)
                {
                    var next = after is null ? -1 : DockTabCollectionOperations.IndexOfReference(dest, after);
                    var prev = before is null ? -1 : DockTabCollectionOperations.IndexOfReference(dest, before);
                    insert = next >= 0 ? next : prev >= 0 ? prev + 1 : Math.Min(index, dest.Count);
                }
                return floating.TryTransferTab(target, tab, insert);
            }
            e.Cancel = !ReturnTo(source, true) && (ReferenceEquals(source, _fallback) || !ReturnTo(_fallback, false));
        };
        items.CollectionChanged += (_, _) =>
        {
            // A real close or an explicit drop may empty the window. Wait until selection/commands settle.
            if (items.Count == 0)
                Dispatcher.UIThread.Post(() => { if (!closed && items.Count == 0) window.Close(); });
        };
        window.Closed += (_, _) => { closed = true; _children.Remove(window); Managers.Remove(window); };
        // Show first: creation failure must never remove the source tab.
        window.Show(_owner);
        if (closed) return false;
        if (TopLevel.GetTopLevel(floating) != window)
        {
            // A custom content template may need a layout pass to attach the supplied shell.
            window.UpdateLayout();
            if (TopLevel.GetTopLevel(floating) != window)
            {
                window.Close();
                throw new InvalidOperationException("Custom floating window content must host the supplied DockShell.");
            }
        }
        Managers.Add(window, this);
        _children.Add(window);
        if (source.TryTransferTab(floating, tab, 0))
            return true;
        window.Close();
        return false;
    }

    private static int InitialPixels(double length, double min, double max, double scale, int available)
    {
        var logical = Math.Max(min, Math.Min(double.IsFinite(length) ? length : min, max));
        return (int)Math.Min(available, Math.Ceiling(logical * scale));
    }

    // True means the desktop path owns this hit; never fall through to same-window bounds behind it.
    internal bool HitOutsideSource(Window source, PixelPoint screen, out SelectingItemsControl? strip,
        out Point stripPosition, out bool outside)
    {
        strip = null;
        stripPosition = default;
        outside = false;
        var windows = Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
            ? (IEnumerable<Window>)desktop.Windows : _children.Prepend(_owner);
        var hits = windows.Where(w => w.IsVisible && w.WindowState != WindowState.Minimized &&
            (new Rect(w.ClientSize).Contains(w.PointToClient(screen)) ||
             w.FrameSize is { } frame && new PixelRect(w.Position, PixelSize.FromSize(frame, w.RenderScaling)).Contains(screen))).ToArray();
        if (hits.Length == 0) { outside = true; return true; }
        if (hits.Length > 1) Window.SortWindowsByZOrder(hits);
        var hit = hits[^1];
        if (ReferenceEquals(hit, source)) return false;
        // A floating window accepts no additional tabs. Unrelated workspaces are never destinations.
        if (hit != _owner || source == _owner || !new Rect(hit.ClientSize).Contains(hit.PointToClient(screen)))
            return true;
        var p = hit.PointToClient(screen);
        strip = DockRegionDragCoordinator.FindTargetTabControlAtHeaderPoint(hit, p, null)
            ?? DockRegionDragCoordinator.FindTargetTabControlAtPoint(hit, p, null);
        if (strip is not null) stripPosition = strip.PointToClient(screen);
        return true;
    }
}
