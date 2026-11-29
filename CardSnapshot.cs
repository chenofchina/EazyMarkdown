namespace EazyMarkdown;

public enum BlockKind
{
    Text,
    Icon,
    MindMap,
    Code,
    Checklist,
    Divider,
}

public sealed record ChecklistItemSnapshot(string Text, bool IsDone);

public sealed record CardSnapshot(
    Guid Id,
    BlockKind Kind,
    string Text,
    string Secondary,
    string Icon,
    string Language,
    IReadOnlyList<ChecklistItemSnapshot> Items,
    double FontSize);