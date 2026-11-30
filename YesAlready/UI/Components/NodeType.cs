using Dalamud.Interface;

namespace YesAlready.UI.Components;

public enum NodeType
{
    YesNo,
    Ok,
    List,
    Talk,
    Numerics
}

public static class NodeTypeExtensions
{
    public static FontAwesomeIcon GetIcon(this NodeType type) => type switch
    {
        NodeType.YesNo => FontAwesomeIcon.CheckSquare,
        NodeType.Ok => FontAwesomeIcon.Check,
        NodeType.List => FontAwesomeIcon.List,
        NodeType.Talk => FontAwesomeIcon.Comment,
        NodeType.Numerics => FontAwesomeIcon.Calculator,
        _ => FontAwesomeIcon.Question
    };

    public static string GetDisplayName(this NodeType type) => type switch
    {
        NodeType.YesNo => Loc.T("Yes/No Dialog"),
        NodeType.Ok => Loc.T("OK Dialog"),
        NodeType.List => Loc.T("List Selection"),
        NodeType.Talk => Loc.T("Talk Dialog"),
        NodeType.Numerics => Loc.T("Numeric Input"),
        _ => Loc.T("Unknown")
    };
}