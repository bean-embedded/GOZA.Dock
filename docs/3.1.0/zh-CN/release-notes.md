# 发行说明

## 3.1.0 桌面浮窗

用 `FloatingTabManager` 在桌面主窗口按需启用单标签浮窗。拖出、拖回或关闭浮窗并回时保留同一个 Tab 实例，不触发关闭确认；关闭标签本身仍走原有确认流程。`ConfigureWindow` 在显示前提供含 `Window`、`Shell`、`Region`、`Tab` 的 `FloatingWindowContext`，可用 `WindowDecorations.BorderOnly` 隐藏原生标题栏。`ReuseSurface=true` 的标签不允许浮动。默认固定布局不变。

`BeanEmbedded.GOZA.Dock` · 3.1.0 · .NET 10 / Avalonia 12.
