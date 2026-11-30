using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;
using System.Linq;
using System.Numerics;

namespace YesAlready.Interface;

internal class ZoneListWindow : Window
{
    public static string Title = Loc.F("{0} Zone List", Name);
    private bool sortZoneByName = false;
    public ZoneListWindow() : base(Title)
    {
        Size = new Vector2(525, 600);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public override void Draw()
    {
        using var _ = ImRaii.PushColor(ImGuiCol.ResizeGrip, 0);

        ImGui.Text(Loc.F("Current ID: {0}", Svc.ClientState.TerritoryType));

        ImGui.Checkbox(Loc.T("Sort by Name"), ref sortZoneByName);

        ImGui.Columns(2);

        ImGui.Text(Loc.T("ID"));
        ImGui.NextColumn();

        ImGui.Text(Loc.T("Name"));
        ImGui.NextColumn();

        ImGui.Separator();

        var names = P.TerritoryNames.AsEnumerable();

        if (sortZoneByName)
            names = names.ToList().OrderBy(kvp => kvp.Value);

        foreach (var kvp in names)
        {
            ImGui.Text($"{kvp.Key}");
            ImGui.NextColumn();

            ImGui.Text($"{kvp.Value}");
            ImGui.NextColumn();
        }

        ImGui.Columns(1);
    }
}
