# GOZA.Dock · Semi.Avalonia

Optional Semi Design theme for `BeanEmbedded.GOZA.Dock`. Install `BeanEmbedded.GOZA.Dock.Themes.Semi` **3.2.0**; it references the core and `Semi.Avalonia` 12.0.0. When installing from GitHub Release assets, put **both** `.nupkg` files in the same local NuGet source and keep nuget.org enabled for dependencies. Do not also reference upstream `GOZA.Dock` or `Semi.Avalonia.Dock` (a different docking library).

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:semi="https://irihi.tech/semi"
             xmlns:adapter="using:GOZA.Dock.Themes.Semi">
  <Application.Styles>
    <semi:SemiTheme />
    <adapter:GozaDockSemiTheme />
  </Application.Styles>
</Application>
```

Leave `DockShell.ColorTheme` unset to follow the host's light/dark palette. Explicit VS Code resource keys take precedence; clearing `ColorTheme` reveals Semi again. Floating windows follow the source shell, including a window-scoped variant. Tab placement, hit areas, `TabStripSize` and `FloatingTabManager.ConfigureWindow` stay under application control. Without the adapter the core library has no Semi dependency.

Run `dotnet run --project samples/GOZA.Dock.Semi.Desktop` to edit B, tear it off, switch the workspace to dark and redock the same editor.
