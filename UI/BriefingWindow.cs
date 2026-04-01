using System.Numerics;
using Dalamud.Interface.Windowing;
using DutyBestie.Models;
using DutyBestie.Services;
using ECommons.DalamudServices;

namespace DutyBestie.UI;

internal sealed class BriefingWindow : Window
{
    private readonly DutyService _dutyService;
    private readonly ConfigService _configService;
    private DutyData? _duty;

    public BriefingWindow(DutyService dutyService, ConfigService configService)
        : base("Duty Briefing###DutyBestieBriefing", ImGuiWindowFlags.None)
    {
        _dutyService = dutyService;
        _configService = configService;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(400, 300), MaximumSize = new Vector2(700, 900) };
        IsOpen = false;
    }

    public override void PreDraw() => Styles.PushMainStyle();
    public override void PostDraw() => Styles.PopMainStyle();

    public void ShowDuty(DutyData duty)
    {
        _duty = duty;
        IsOpen = true;
    }

    public void ShowForContentId(uint contentId)
    {
        var duty = _dutyService.FindByContentId(contentId);
        if (duty != null)
            ShowDuty(duty);
    }

    public void ShowCurrentDuty()
    {
        var territoryType = Svc.ClientState.TerritoryType;
        // TODO: Resolve current duty from territory
        IsOpen = true;
    }

    public override void Draw()
    {
        if (_duty == null)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextDimmed);
            ImGui.Text("No duty selected. Use /duty search <name> or click a duty in the list.");
            ImGui.PopStyleColor();
            return;
        }

        DrawHeader();
        ImGui.Spacing(); ImGui.Separator(); ImGui.Spacing();
        DrawBosses();
    }

    private void DrawHeader()
    {
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan);
        ImGui.Text(_duty!.Name);
        ImGui.PopStyleColor();

        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
        ImGui.Text($"Lv.{_duty.Level} {_duty.Type}");
        ImGui.PopStyleColor();
    }

    private void DrawBosses()
    {
        if (_duty!.Bosses.Count == 0)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextDimmed);
            ImGui.Text("No briefing data available for this duty yet.");
            ImGui.PopStyleColor();
            ImGui.Spacing();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
            ImGui.TextWrapped("Briefing data is community-contributed. Check back after updates!");
            ImGui.PopStyleColor();
            return;
        }

        for (var i = 0; i < _duty.Bosses.Count; i++)
        {
            var boss = _duty.Bosses[i];
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan);
            ImGui.Text($"Boss {i + 1}: {boss.Name}");
            ImGui.PopStyleColor();

            foreach (var mechanic in boss.Mechanics)
            {
                var color = mechanic.IsLethal ? Styles.TextRed : Styles.TextPrimary;
                var lethalTag = mechanic.IsLethal ? " [LETHAL]" : "";
                ImGui.PushStyleColor(ImGuiCol.Text, color);
                ImGui.Text($"  {mechanic.Name}{lethalTag}");
                ImGui.PopStyleColor();

                ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
                ImGui.TextWrapped($"    {mechanic.Description}");
                ImGui.PopStyleColor();
            }

            if (boss.CommonWipeCauses.Count > 0)
            {
                ImGui.Spacing();
                ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextRed);
                ImGui.Text("  Common wipe causes:");
                ImGui.PopStyleColor();
                foreach (var cause in boss.CommonWipeCauses)
                {
                    ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
                    ImGui.Text($"    - {cause}");
                    ImGui.PopStyleColor();
                }
            }

            ImGui.Spacing();
        }
    }
}
