using System.Numerics;
using Dalamud.Interface.Windowing;
using DutyBestie.Services;

namespace DutyBestie.UI;

internal sealed class SettingsWindow : Window
{
    private readonly ConfigService _configService;

    public SettingsWindow(ConfigService configService)
        : base("DutyBestie Settings###DutyBestieSettings", ImGuiWindowFlags.None)
    {
        _configService = configService;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(400, 400), MaximumSize = new Vector2(500, 700) };
        IsOpen = false;
    }

    public override void PreDraw() => Styles.PushMainStyle();
    public override void PostDraw() => Styles.PopMainStyle();

    public override void Draw()
    {
        var s = _configService.Settings;
        var changed = false;

        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan);
        ImGui.Text("DutyBestie Settings");
        ImGui.PopStyleColor();
        ImGui.Separator(); ImGui.Spacing();

        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
        ImGui.Text("Behavior");
        ImGui.PopStyleColor();

        changed |= ImGui.Checkbox("Show briefing on duty pop", ref s.ShowOnCfPop);
        changed |= ImGui.Checkbox("Show role-specific tips", ref s.ShowRoleTips);
        changed |= ImGui.Checkbox("Highlight lethal mechanics", ref s.HighlightLethalMechanics);

        ImGui.Spacing(); ImGui.Separator(); ImGui.Spacing();

        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
        ImGui.Text("Appearance");
        ImGui.PopStyleColor();

        changed |= ImGui.SliderFloat("Font Scale", ref s.FontScale, 0.5f, 2.0f, "%.1f");
        changed |= ImGui.SliderFloat("Background Opacity", ref s.BackgroundAlpha, 0.0f, 1.0f, "%.2f");

        if (changed)
            _configService.Save();
    }
}
