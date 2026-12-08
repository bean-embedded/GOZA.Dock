using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace GOZA.Dock.Themes.Semi;

internal sealed class SemiPalette : IDockThemePalette
{
    public IResourceProvider CreateResources() => new Aliases();

    // Resolve against the actual host, not a global or hard-coded light/dark snapshot.
    private sealed class Aliases : ResourceProvider
    {
        public override bool HasResources => true;
        public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
        {
            value = null;
            if (Equals(key, "DockKeyboardFocusThickness")) { value = new Thickness(1); return true; }
            if (key is not string name || !Tokens.TryGetValue(name, out var token) || Owner is null) return false;
            if (!Owner.TryFindResource(token, theme, out var resource)) return false;
            value = resource as IBrush;
            return value is not null;
        }
    }

    private static readonly Dictionary<string, string> Tokens = new(StringComparer.Ordinal)
    {
        ["editor.background"] = "SemiColorBackground0",
        ["surface.background"] = "SemiColorBackground0",
        ["tab.activeBackground"] = "SemiColorBackground0",
        ["tab.activeBorder"] = "SemiColorBackground0",
        ["panel.background"] = "SemiColorBackground0",
        ["sideBar.background"] = "SemiColorBackground0",
        ["editorGroupHeader.tabsBackground"] = "SemiColorBackground1",
        ["tab.inactiveBackground"] = "SemiColorBackground1",
        ["modernEditorTab.inactiveBackground"] = "SemiColorBackground1",
        ["titleBar.activeBackground"] = "SemiColorBackground1",
        ["tab.unfocusedInactiveBackground"] = "SemiColorBackground1",
        ["sideBarSectionHeader.background"] = "SemiColorBackground1",
        ["DockDragGhostBackgroundBrush"] = "SemiColorBackground2",
        ["editorGroup.border"] = "SemiColorBorder",
        ["surface.border"] = "SemiColorBorder",
        ["editor.border"] = "SemiColorBorder",
        ["editorGroupHeader.tabsBorder"] = "SemiColorBorder",
        ["tab.border"] = "SemiColorBorder",
        ["panel.border"] = "SemiColorBorder",
        ["sideBar.border"] = "SemiColorBorder",
        ["sideBarSectionHeader.border"] = "SemiColorBorder",
        ["titleBar.border"] = "SemiColorBorder",
        ["toolbar.hoverOutline"] = "SemiColorBorder",
        ["tab.unfocusedActiveBorder"] = "SemiColorBorder",
        ["editor.foreground"] = "SemiColorText0",
        ["surface.foreground"] = "SemiColorText0",
        ["foreground"] = "SemiColorText0",
        ["modernEditorTab.hoverForeground"] = "SemiColorText0",
        ["tab.hoverForeground"] = "SemiColorText0",
        ["tab.unfocusedHoverForeground"] = "SemiColorText0",
        ["panelTitle.activeForeground"] = "SemiColorText0",
        ["sideBarTitle.foreground"] = "SemiColorText0",
        ["sideBarSectionHeader.foreground"] = "SemiColorText0",
        ["titleBar.activeForeground"] = "SemiColorText0",
        ["DockDragGhostForegroundBrush"] = "SemiColorText0",
        ["tab.inactiveForeground"] = "SemiColorText1",
        ["tab.unfocusedActiveForeground"] = "SemiColorText1",
        ["tab.unfocusedInactiveForeground"] = "SemiColorText1",
        ["icon.foreground"] = "SemiColorText1",
        ["panelTitle.inactiveForeground"] = "SemiColorText1",
        ["sideBar.foreground"] = "SemiColorText1",
        ["tab.activeForeground"] = "SemiColorPrimary",
        ["modernEditorTab.activeForeground"] = "SemiColorPrimary",
        ["tab.selectedForeground"] = "SemiColorPrimary",
        ["tab.activeBorderTop"] = "SemiColorPrimary",
        ["tab.selectedBorderTop"] = "SemiColorPrimary",
        ["tab.unfocusedActiveBorderTop"] = "SemiColorPrimary",
        ["panelTitle.activeBorder"] = "SemiColorPrimary",
        ["sash.hoverBorder"] = "SemiColorPrimary",
        ["DockDropHintBorderBrush"] = "SemiColorPrimary",
        ["DockDragGhostBorderBrush"] = "SemiColorPrimary",
        ["focusBorder"] = "SemiColorFocusBorder",
        ["modernEditorTab.hoverBackground"] = "SemiColorFill0",
        ["tab.hoverBackground"] = "SemiColorFill0",
        ["tab.unfocusedHoverBackground"] = "SemiColorFill0",
        ["toolbar.hoverBackground"] = "SemiColorFill0",
        ["DockTabCloseHoverBackground"] = "SemiColorFill0",
        ["modernEditorTab.hoverActionBackground"] = "SemiColorFill0",
        ["DockDropHintBackgroundBrush"] = "SemiColorFill1",
        ["editorGroup.dropBackground"] = "SemiColorFill1",
        ["toolbar.activeBackground"] = "SemiColorFill1",
        ["DockTabClosePressedBackground"] = "SemiColorFill1",
        ["modernEditorTab.activeBackground"] = "SemiColorPrimaryLight",
        ["modernEditorTab.activeActionBackground"] = "SemiColorPrimaryLight",
        ["modernEditorTab.selectedActionBackground"] = "SemiColorPrimaryLight",
        ["tab.selectedBackground"] = "SemiColorPrimaryLight",
        ["tab.unfocusedActiveBackground"] = "SemiColorPrimaryLight",
        ["modernEditorTab.activeHoverBackground"] = "SemiColorPrimaryLightPointerover",
        ["modernEditorTab.activeHoverActionBackground"] = "SemiColorPrimaryLightPointerover",
    };
}
