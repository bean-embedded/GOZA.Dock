using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using GOZA.Dock.Controls;

namespace GOZA.Dock.Minimal;

public partial class MainWindow : Window
{
    private readonly FloatingTabManager _floating;

    public MainWindow()
    {
        InitializeComponent();
        var vm = new MainViewModel(ConfirmDiscard);
        DataContext = vm;
        EditorRegion.SelectedItem = vm.RightTabs[1];
        _floating = new FloatingTabManager(this, EditorRegion) { ConfigureWindow = ConfigureFloatingWindow };
        AddHandler(ContextRequestedEvent, OnHeaderContextRequested, RoutingStrategies.Bubble);
    }

    private void ConfigureFloatingWindow(FloatingWindowContext context)
    {
        if (HideFloatingTitleBar.IsChecked != true) return;
        var window = context.Window;
        // Remove only the native title bar; retain the OS resize border where supported.
        window.WindowDecorations = WindowDecorations.BorderOnly;
        var handle = new Border { Background = Brushes.Transparent, Padding = new Thickness(8, 0),
            Child = new TextBlock { Text = "移动", VerticalAlignment = VerticalAlignment.Center } };
        ToolTip.SetTip(handle, "拖动整个浮窗（拖标签则停靠）");
        handle.PointerPressed += (_, e) =>
        {
            if (!e.GetCurrentPoint(handle).Properties.IsLeftButtonPressed) return;
            e.Handled = true;
            window.BeginMoveDrag(e);
        };
        var returnButton = new Button { Content = "并回", Padding = new Thickness(8, 1),
            VerticalAlignment = VerticalAlignment.Center };
        returnButton.Click += (_, _) => window.Close(); // Frame-close semantics, not CloseTabAsync.
        context.Region.HeaderContent = new StackPanel { Orientation = Orientation.Horizontal,
            Spacing = 4, Children = { handle, returnButton } };
    }

    private void OnFloatEditor(object? sender, RoutedEventArgs e)
    {
        if (EditorRegion.SelectedItem is IDockTabItem tab)
            _floating.TryFloat(EditorRegion, tab);
    }

    private void OnHeaderContextRequested(object? sender, ContextRequestedEventArgs e)
    {
        if (e.Source is not Visual source) return;
        var header = source.GetSelfAndVisualAncestors().OfType<TabStripItem>().FirstOrDefault();
        if (header?.DataContext is not IDockTabItem tab ||
            header.GetVisualAncestors().OfType<DockRegion>().FirstOrDefault() is not { } region || !_floating.CanFloat(region, tab)) return;
        var action = new MenuItem { Header = "在独立窗口打开" };
        action.Click += (_, _) => _floating.TryFloat(region, tab);
        new ContextMenu { Items = { action } }.Open(header);
        e.Handled = true;
    }

    private async Task<bool> ConfirmDiscard(PlainTab tab)
    {
        var owner = OwnedWindows.OfType<Window>().FirstOrDefault(w => w.GetVisualDescendants().OfType<DockRegion>()
            .Any(r => r.ItemsSource?.Cast<object>().Any(t => ReferenceEquals(t, tab)) == true)) ?? this;
        var keep = new Button { Content = "取消" };
        var discard = new Button { Content = "放弃修改并关闭" };
        var dialog = new Window { Title = "关闭标签", SizeToContent = SizeToContent.WidthAndHeight,
            CanResize = false, ShowInTaskbar = false, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel { Margin = new Thickness(22), Spacing = 18, Children = {
                new TextBlock { Text = $"“{tab.Header}”有未保存的修改，要关闭这个页面吗？" },
                new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right,
                    Spacing = 8, Children = { keep, discard } } } } };
        keep.Click += (_, _) => dialog.Close(false);
        discard.Click += (_, _) => dialog.Close(true);
        return await dialog.ShowDialog<bool>(owner);
    }
}
