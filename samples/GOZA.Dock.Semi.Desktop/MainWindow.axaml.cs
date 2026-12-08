using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace GOZA.Dock.SemiDemo;

public sealed class Note(string title) : IDockTabItem
{
    public string Id => Header;
    public string Header => title;
    public bool IsClosable => true;
    public string Text { get; set; } = title == "B" ? "这段文字会保留在同一个标签中。" : title;
}

public sealed partial class MainWindow : Window
{
    private readonly FloatingTabManager _floating;
    public MainWindow()
    {
        InitializeComponent();
        Tools.ItemsSource = new ObservableCollection<Note> { new("便笺") };
        var pages = new ObservableCollection<Note> { new("A"), new("B"), new("C") };
        Editor.ItemsSource = pages;
        Editor.SelectedItem = pages[1];
        _floating = new(this, Editor) { ConfigureWindow = c => {
            c.Window.WindowDecorations = WindowDecorations.BorderOnly;
            var back = new Button { Content = "并回" };
            back.Click += (_, _) => c.Window.Close();
            c.Region.HeaderContent = back;
        } };
    }
    private void ToggleVariant(object? sender, RoutedEventArgs e) =>
        Application.Current!.RequestedThemeVariant = ActualThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
    private void FloatEditor(object? sender, RoutedEventArgs e)
    {
        if (Editor.SelectedItem is Note note) _floating.TryFloat(Editor, note);
    }
}
