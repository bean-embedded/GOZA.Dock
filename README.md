English | [简体中文](README.zh-CN.md)

<p align="center">
  <img src="src/GOZA.Dock/wwwroot/GOZA.png" alt="GOZA.Dock" width="320" />
</p>

# GOZA.Dock

An AOT-first tab workspace for Avalonia. Build a fixed IDE layout with ordinary `Grid`, `DockRegion`, and `DockSplitter`; keep every view and view model under application control.

Install the independently maintained fork (replace, do not combine with, the upstream `GOZA.Dock` package). The assembly name and C# namespaces remain `GOZA.Dock`.

```bash
dotnet add package BeanEmbedded.GOZA.Dock --version 3.2.0
```

## Optional Semi theme (3.2.0)

Install `BeanEmbedded.GOZA.Dock.Themes.Semi` and add `<adapter:GozaDockSemiTheme />` after `<semi:SemiTheme />` in `Application.Styles`. See the [Semi setup guide](https://github.com/bean-embedded/GOZA.Dock/blob/v3.2.0/src/GOZA.Dock.Themes.Semi/README.md) for XML namespaces and local-feed instructions. Run `dotnet run --project samples/GOZA.Dock.Semi.Desktop` for the standalone demo.

## Design

- **Simple XAML** — no layout model, reflection or platform-specific host required for fixed regions.
- **Lookless controls** — `DockRegion`, tab items, headers, and chrome can be replaced with Avalonia `ControlTheme` resources.
- **Host-theme independent** — Dock chrome supplies private themes for its own `TabStrip`, buttons, content host, and splitter; Fluent, Semi, or another app theme is optional.
- **Built-in `TabStrip`** — selection is separate from content creation and view caching.
- **Useful drag only** — reorder tabs or move them between fixed regions.
- **Automatic gutters** — put `DockSplitter` in an `Auto` row or column; it infers the direction.
- **AOT and cross-platform** — the library uses compiled AXAML and runs on Desktop, Browser, Android, and iOS.
- **One tiny VM contract** — implement `Id` and `Header`; closing and view reuse are optional defaults.

## Optional desktop tear-off (this fork)

Create one `FloatingTabManager` per main `Window` (e.g. `new FloatingTabManager(this, EditorRegion)`). Drag a tab outside the window, or call `TryFloat(region, tab)`. Closing the floating **window** returns the same tab to its origin; closing the **tab** runs its normal close guard. Drag the floating tab header back to a main-window region to choose another destination. One tab per floating window; cached (`ReuseSurface`) controls cannot be floated. Keep editable state on the tab model.

Use `manager.ConfigureWindow = c => c.Window.WindowDecorations = WindowDecorations.BorderOnly;` to hide the native title bar on new floating windows (`None` also removes the border). Each window has the `dock-floating-window` class. Customize `c.Region.HeaderContent` with a return button calling `c.Window.Close()`, or wrap `c.Shell` in your own `c.Window.Content`. The callback runs before showing the window and never changes the tab-close semantics.

Try `dotnet run --project samples/GOZA.Dock.Minimal.Desktop`.

## Quick start

Include a host theme only if you need it for your own controls. Each `DockShell` loads `DockShellStyles` itself:

```xml
<Application.Styles>
  <FluentTheme />
</Application.Styles>
```

Create the workspace with ordinary Avalonia layout:

```xml
<DockShell>
  <Grid ColumnDefinitions="*,Auto,2*">
    <DockRegion Grid.Column="0"
                ItemsSource="{Binding ToolTabs}"
                SelectedItem="{Binding SelectedTool}" />

    <DockSplitter Grid.Column="1" />

    <DockRegion Grid.Column="2"
                ItemsSource="{Binding Documents}"
                SelectedItem="{Binding SelectedDocument}"
                ShowAddButton="True"
                AddTabCommand="{Binding AddDocumentCommand}" />
  </Grid>
</DockShell>
```

A minimal tab view model only needs two members:

```csharp
public sealed record EditorTab(string Id, string Header) : IDockTabItem;
```

Map the VM to a view with a normal Avalonia `DataTemplate` or your DI view locator. `DockRegion` selects the first item automatically.

## Theme override

Only apply path: assign [`DockShell.ColorTheme`](src/GOZA.Dock/Controls/DockShell.cs). Loaders return [`VsCodeColorTheme`](src/GOZA.Dock/VsCodeThemeJson.cs); they do not write resources. Guide (ZH): [DOCK-THEMING.zh-CN.md](DOCK-THEMING.zh-CN.md).

```csharp
dockShell.ColorTheme = DockColorThemeCatalog.Create(DockColorTheme.DarkModern);
// or: VsCodeThemeJson.LoadFromFile("themes/dark_modern.json");

Application.Current!.RequestedThemeVariant =
    dockShell.ColorTheme!.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
```

```xml
<Application.Styles>
  <FluentTheme />
</Application.Styles>
```

## Tests and guarded closing

Run `dotnet test GOZA.Dock.Tests.slnx -c Release` for unit and headless control tests, without mobile workloads. Tabs can implement `IDockTabCloseGuard` to await save/discard confirmation before removal; programmatic callers use `DockRegion.CloseTabAsync`. See [TESTING.md](TESTING.md) for coverage and runtime cache/theme behavior.

## Samples

```bash
dotnet run --project samples/GOZA.Dock.Minimal.Desktop   # tiny 3-region layout
dotnet run --project samples/GOZA.Dock.Demo.Desktop      # full demo
```

Minimal: left top/bottom + right, editable tab views. Demo: Crystal DI, layout persistence, WebView, VS Code themes. Publishing: [PUBLISHING.md](PUBLISHING.md).

## License

MIT — see [LICENSE.txt](LICENSE.txt).
