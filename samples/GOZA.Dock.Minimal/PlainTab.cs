using GOZA.Dock;

namespace GOZA.Dock.Minimal;

/// <summary>Editor state lives on the tab, not on a particular window's TextBox.</summary>
public class PlainTab(string id, string header, string initialText, Func<PlainTab, Task<bool>>? confirmDiscard = null)
    : IDockTabItem, IDockTabCloseGuard
{
    private readonly string _initialText = initialText;
    public string Text { get; set; } = initialText;
    public string Id { get; } = id;
    public string Header { get; } = header;
    public bool IsClosable { get; set; }

    public ValueTask<bool> CanCloseAsync(CancellationToken cancellationToken = default) =>
        Text != _initialText && confirmDiscard is not null ? new(confirmDiscard(this)) : new(true);
}
