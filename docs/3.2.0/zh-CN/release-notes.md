# 3.2.0

## 可选 Semi 主题（3.2.0）

安装 `BeanEmbedded.GOZA.Dock.Themes.Semi` 3.2.0，会自动引用本 fork 的核心包和 `Semi.Avalonia`。使用 Release 附件时，将两个 `.nupkg` 放进同一个本地 NuGet 源。不要另装针对其他 Dock 库的 `Semi.Avalonia.Dock`。在 `App.axaml` 声明 `xmlns:semi="https://irihi.tech/semi"` 和 `xmlns:adapter="using:GOZA.Dock.Themes.Semi"`：

```xml
<Application.Styles>
    <semi:SemiTheme />
    <adapter:GozaDockSemiTheme />
</Application.Styles>
```

不要给 Shell 默认绑定 VS Code 配色。显式 `ColorTheme` 中的键高于 Semi，清空后恢复跟随宿主。标签四向布局、大小和自定义浮窗标题栏不变。运行 `dotnet run --project samples/GOZA.Dock.Semi.Desktop`，在 B 页输入文字、浮动、切换明暗并并回。
