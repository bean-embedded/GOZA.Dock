using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using GOZA.Dock.Controls;
using GOZA.Dock.Minimal;
using Xunit;

namespace GOZA.Dock.HeadlessTests;

public class FloatingDemoTests
{
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void DemoChromeTogglePreservesWindowReturn(bool hideTitleBar)
    {
        var window = new MainWindow();
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs();
            window.GetVisualDescendants().OfType<CheckBox>().Single(c => c.Name == "HideFloatingTitleBar").IsChecked = hideTitleBar;
            var editor = window.GetVisualDescendants().OfType<DockRegion>().Single(r => r.Name == "EditorRegion");
            var tab = Assert.IsType<PlainTab>(editor.SelectedItem);
            tab.Text = "unsaved draft";
            var manager = FloatingTabManager.For(window)!;
            Assert.True(manager.TryFloat(editor, tab)); Dispatcher.UIThread.RunJobs();
            var child = Assert.IsType<Window>(Assert.Single(window.OwnedWindows));
            Assert.Equal(hideTitleBar ? WindowDecorations.BorderOnly : WindowDecorations.Full, child.WindowDecorations);
            if (hideTitleBar)
            {
                var button = child.GetVisualDescendants().OfType<Button>().Single(b => Equals(b.Content, "并回"));
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            else child.Close();
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(window.OwnedWindows);
            Assert.Same(tab, editor.SelectedItem); Assert.Equal("unsaved draft", tab.Text);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void EditorShowsThreeTabsAndStartsWithBSelected()
    {
        var window = new MainWindow();
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); Dispatcher.UIThread.RunJobs();
            var vm = Assert.IsType<MainViewModel>(window.DataContext);
            var editor = window.GetVisualDescendants().OfType<DockRegion>().Single(r => r.Name == "EditorRegion");
            var strip = editor.GetVisualDescendants().OfType<TabStrip>().Single();
            Assert.True(ReferenceEquals(vm.RightTabs, editor.ItemsSource), $"DC={editor.DataContext} source={editor.ItemsSource} parent={editor.Parent?.DataContext} count={vm.RightTabs.Count}");
            Assert.Equal(3, strip.ItemCount);
            Assert.Same(vm.RightTabs[1], editor.SelectedItem);
            Assert.NotNull(editor.ActiveContent);
        }
        finally { window.Close(); }
    }
}
