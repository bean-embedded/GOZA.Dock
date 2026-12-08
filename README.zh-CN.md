[English](README.md) | 简体中文

<p align="center">
  <img src="src/GOZA.Dock/wwwroot/GOZA.png" alt="GOZA.Dock" width="320" />
</p>

# GOZA.Dock

面向 AOT 的 Avalonia Tab 工作区。用普通 `Grid`、`DockRegion` 和 `DockSplitter` 写固定 IDE 布局，View 与 ViewModel 始终由应用自己控制。

本 fork 独立发包。请用此包替换上游 `GOZA.Dock` 包，不要同时引用；程序集名和 C# 命名空间仍为 `GOZA.Dock`。

```bash
dotnet add package BeanEmbedded.GOZA.Dock --version 3.2.0
```

## 可选 Semi 主题（3.2.0）

安装 `BeanEmbedded.GOZA.Dock.Themes.Semi` 3.2.0，会自动引用本 fork 的核心包和 `Semi.Avalonia`。使用 Release 附件时，将两个 `.nupkg` 放进同一个本地 NuGet 源。不要另装针对其他 Dock 库的 `Semi.Avalonia.Dock`。在 `App.axaml` 声明 `xmlns:semi="https://irihi.tech/semi"` 和 `xmlns:adapter="using:GOZA.Dock.Themes.Semi"`：

```xml
<Application.Styles>
    <semi:SemiTheme />
    <adapter:GozaDockSemiTheme />
</Application.Styles>
```

不要给 Shell 默认绑定 VS Code 配色。显式 `ColorTheme` 中的键高于 Semi，清空后恢复跟随宿主。标签四向布局、大小和自定义浮窗标题栏不变。运行 `dotnet run --project samples/GOZA.Dock.Semi.Desktop`，在 B 页输入文字、浮动、切换明暗并并回。

## 设计目标

- **AXAML 极简** — 固定区域不需要布局树、反射或平台专用宿主；桌面浮窗按需启用。
- **完全模板化** — `DockRegion`、Tab Item、Header 与 Chrome 都可以通过 Avalonia `ControlTheme` 替换。
- **不依赖宿主主题** — Dock 自己为内部 `TabStrip`、按钮、内容宿主和分隔器提供私有主题；Fluent、Semi 或其他应用主题均为可选。
- **内置 `TabStrip`** — 标题选择与内容创建、视图缓存彻底分离。
- **只保留实用拖拽** — Tab 条内排序、固定区域之间移动。
- **自动分隔器** — `DockSplitter` 放进 `Auto` 行或列，会自动判断调整方向。
- **AOT + 全平台** — 库只使用编译期 AXAML，支持 Desktop、Browser、Android、iOS。
- **极小 VM 契约** — 默认只实现 `Id`、`Header`；关闭和视图复用按需覆盖。

## 桌面浮窗（本 fork）

桌面主窗口在 `InitializeComponent()` 后创建一个 `FloatingTabManager`，每个主窗口只创建一次。例如，`EditorRegion` 是主窗口的备用停靠区域：

```csharp
_floating = new FloatingTabManager(this, EditorRegion);
// 可选：从按钮或菜单弹出；鼠标拖到窗口外并松手不需要额外处理。
if (EditorRegion.SelectedItem is IDockTabItem tab)
    _floating.TryFloat(EditorRegion, tab);
```

- 一个浮窗显示一个标签。点**浮窗标题栏 ×** 尽量回到原来的相邻标签之间并选中；原区域不可用时尝试备用区域，都不可用则保留浮窗。
- 拖动**浮窗里的标签头**到同一主窗口的目标区域可手动并入；拖动窗口标题栏只是移动窗口。按 Esc 取消拖动。
- **标签 ×** 才走 `CloseTabAsync` 和关闭确认；真正关闭的标签不会重新出现。
- 跨窗口移动的是同一个标签对象，不是同一个控件。编辑状态请保存在 ViewModel 中；`ReuseSurface=true` 不允许浮动。未启用管理器的应用行为不变。

运行 `dotnet run --project samples/GOZA.Dock.Minimal.Desktop`。在右侧 B 页输入文字，然后点击“浮动当前编辑页”体验。

### 自定义浮窗外观

在 `FloatingTabManager.ConfigureWindow` 中配置**新建的浮窗**；不设置时沿用 Avalonia 原生窗框。回调在 UI 线程、`Show` 之前执行，按钮弹出和拖出共用同一配置：

```csharp
_floating = new FloatingTabManager(this, EditorRegion)
{
    ConfigureWindow = c =>
    {
        c.Window.WindowDecorations = WindowDecorations.BorderOnly; // 仅去掉系统标题栏；None 为完全无框
        c.Window.Width = 600;
        var back = new Button { Content = "并回" };
        back.Click += (_, _) => c.Window.Close(); // 关窗并回，不关闭 Tab
        c.Region.HeaderContent = back;
    }
};
```

`c.Tab` 可用于按标签选择样式。所有浮窗都带 `dock-floating-window` 类，便于用 `Window.dock-floating-window` 选择器统一设置外观。若要用自己的 AXAML 外壳包住页面，可设置 `c.Window.Content = new Border { Child = c.Shell };`，必须保留所提供的 `Shell`。不需要接管 `Show`、`CloseTabAsync` 或自行转移 Tab。去掉系统标题栏后，整窗拖动可在自定义区域的 `PointerPressed` 中调用 `c.Window.BeginMoveDrag(e)`，不要拦截标签头的拖动。Minimal 示例中的“隐藏浮窗标题栏”开关仅影响之后弹出的窗口。

## 快速开始

只需引入宿主主题（可选）。`DockShell` 会自行挂载 `DockShellStyles`：

```xml
<Application.Styles>
  <FluentTheme />
</Application.Styles>
```

使用普通 Avalonia Grid 编写工作区：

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

最小 Tab VM 只需两个成员：

```csharp
public sealed record EditorTab(string Id, string Header) : IDockTabItem;
```

然后用普通 Avalonia `DataTemplate` 或 DI ViewLocator 把 VM 映射到 View。`DockRegion` 会自动选中第一项。

## 主题适配

**唯一应用入口：** 给 [`DockShell.ColorTheme`](src/GOZA.Dock/Controls/DockShell.cs) 赋值。加载器只返回 [`VsCodeColorTheme`](src/GOZA.Dock/VsCodeThemeJson.cs)，不写资源。详见 [Dock 主题定制指南](DOCK-THEMING.zh-CN.md)。

```csharp
dockShell.ColorTheme = DockColorThemeCatalog.Create(DockColorTheme.DarkModern);
// 或：VsCodeThemeJson.LoadFromFile("themes/dark_modern.json");

Application.Current!.RequestedThemeVariant =
    dockShell.ColorTheme!.IsDark ? ThemeVariant.Dark : ThemeVariant.Light; // 宿主可选
```

```xml
<Application.Styles>
  <FluentTheme />
</Application.Styles>
```

## 测试与关闭确认

运行 `dotnet test GOZA.Dock.Tests.slnx -c Release` 执行普通单元测试与无头控件测试，无需安装移动平台工作负载。Tab 可以实现 `IDockTabCloseGuard`，在移除前异步确认保存或取消；程序主动关闭时使用 `DockRegion.CloseTabAsync`。测试命令、覆盖范围、内存测试注意事项及 AI 执行约定见 [测试指南](docs/testing.md)。

## 示例

```bash
dotnet run --project samples/GOZA.Dock.Minimal.Desktop   # 极简三区
dotnet run --project samples/GOZA.Dock.Demo.Desktop      # 完整 Demo
```

Minimal：左上/左下 + 右侧，内容仅为文字。Demo：Crystal DI、布局存储、WebView、VS Code 主题。发布：[PUBLISHING.md](PUBLISHING.md)。

## 许可证

MIT — [LICENSE.txt](LICENSE.txt)
