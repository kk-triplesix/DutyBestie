using System.Numerics;
using Dalamud.Interface.Windowing;
using DutyBestie.Models;
using DutyBestie.Services;

namespace DutyBestie.UI;

internal sealed class MainWindow : Window
{
    private readonly DutyService _dutyService;
    private readonly BriefingWindow _briefingWindow;
    private readonly ConfigService _configService;
    private readonly SettingsWindow _settingsWindow;

    private string _searchText = string.Empty;
    private int _typeFilter;
    private List<DutyData> _filtered = [];
    private bool _dirty = true;

    private static readonly string[] TypeLabels = ["All", "Dungeon", "Trial", "Normal Raid", "Alliance Raid", "Savage", "Ultimate"];

    public MainWindow(DutyService dutyService, BriefingWindow briefingWindow, ConfigService configService, SettingsWindow settingsWindow)
        : base("DutyBestie###DutyBestieMain", ImGuiWindowFlags.None)
    {
        _dutyService = dutyService;
        _briefingWindow = briefingWindow;
        _configService = configService;
        _settingsWindow = settingsWindow;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(600, 400), MaximumSize = new Vector2(9999, 9999) };
    }

    public override void PreDraw() => Styles.PushMainStyle();
    public override void PostDraw() => Styles.PopMainStyle();

    public void SearchAndOpen(string term)
    {
        var match = _dutyService.FindByName(term);
        if (match != null)
            _briefingWindow.ShowDuty(match);
        else
            IsOpen = true;
    }

    public override void Draw()
    {
        // Header
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan); ImGui.Text("DutyBestie"); ImGui.PopStyleColor();
        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary); ImGui.Text("— Duty Briefings"); ImGui.PopStyleColor();
        ImGui.SameLine();
        var settingsX = ImGui.GetWindowWidth() - ImGui.CalcTextSize("Settings").X - 24;
        ImGui.SetCursorPosX(settingsX);
        if (ImGui.Button("Settings")) _settingsWindow.Toggle();
        ImGui.Separator();

        // Filters
        ImGui.PushItemWidth(200);
        if (ImGui.InputTextWithHint("##search", "Search duties...", ref _searchText, 256)) _dirty = true;
        ImGui.PopItemWidth();
        ImGui.SameLine();
        ImGui.PushItemWidth(130);
        if (ImGui.Combo("##type", ref _typeFilter, TypeLabels, TypeLabels.Length)) _dirty = true;
        ImGui.PopItemWidth();

        // Table
        if (_dirty) { ApplyFilters(); _dirty = false; }

        ImGui.Spacing();
        ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
        ImGui.Text($"{_filtered.Count}/{_dutyService.Duties.Count} duties shown");
        ImGui.PopStyleColor();

        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable
                    | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingStretchProp;
        var tableHeight = ImGui.GetContentRegionAvail().Y;

        if (!ImGui.BeginTable("##duties", 4, flags, new Vector2(0, tableHeight)))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn("Duty", ImGuiTableColumnFlags.WidthStretch, 0);
        ImGui.TableSetupColumn("Lv.", ImGuiTableColumnFlags.WidthFixed, 30);
        ImGui.TableSetupColumn("Type", ImGuiTableColumnFlags.WidthFixed, 100);
        ImGui.TableSetupColumn("Bosses", ImGuiTableColumnFlags.WidthFixed, 50);
        ImGui.TableHeadersRow();

        foreach (var duty in _filtered)
        {
            ImGui.TableNextRow();

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextPrimary);
            if (ImGui.Selectable($"{duty.Name}###{duty.ContentId}", false, ImGuiSelectableFlags.SpanAllColumns))
                _briefingWindow.ShowDuty(duty);
            ImGui.PopStyleColor();

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
            ImGui.Text($"{duty.Level}");
            ImGui.PopStyleColor();

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.AccentCyan);
            ImGui.Text(duty.Type.ToString());
            ImGui.PopStyleColor();

            ImGui.TableNextColumn();
            ImGui.PushStyleColor(ImGuiCol.Text, Styles.TextSecondary);
            ImGui.Text(duty.BossCount > 0 ? $"{duty.BossCount}" : "-");
            ImGui.PopStyleColor();
        }

        ImGui.EndTable();
    }

    private void ApplyFilters()
    {
        var search = _searchText.Trim();
        _filtered = _dutyService.Duties.Where(d =>
        {
            if (_typeFilter > 0)
            {
                var targetType = _typeFilter switch
                {
                    1 => DutyType.Dungeon, 2 => DutyType.Trial, 3 => DutyType.NormalRaid,
                    4 => DutyType.AllianceRaid, 5 => DutyType.Savage, 6 => DutyType.Ultimate,
                    _ => (DutyType?)null
                };
                if (targetType != null && d.Type != targetType) return false;
            }
            if (search.Length > 0 && !d.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                return false;
            return true;
        }).ToList();
    }
}
