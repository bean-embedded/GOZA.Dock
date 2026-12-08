# Release notes

## Desktop floating tabs (3.1.0)

`FloatingTabManager` opts a desktop window into one-tab floating windows. Moving a tab, or closing its window to return it, preserves the tab instance and does not invoke the guard; closing the tab itself still does. `ConfigureWindow` receives a `FloatingWindowContext` with the `Window`, `Shell`, `Region`, and `Tab` before the window is shown. Set `WindowDecorations.BorderOnly` to hide the native title bar. Tabs that require `ReuseSurface` cannot be floated. The original fixed workspace remains the default.

`BeanEmbedded.GOZA.Dock` · 3.1.0 · .NET 10 / Avalonia 12.
