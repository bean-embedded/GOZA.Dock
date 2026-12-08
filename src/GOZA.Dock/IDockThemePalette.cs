using Avalonia.Controls;

namespace GOZA.Dock;

/// <summary>Optional theme layer for a DockShell. Return a new provider for each shell;
/// resource providers cannot be shared between visual owners.</summary>
public interface IDockThemePalette
{
    IResourceProvider CreateResources();
}
