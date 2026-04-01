using Dalamud.Utility;
using ECommons.DalamudServices;
using Lumina.Excel.Sheets;
using DutyBestie.Models;

namespace DutyBestie.Services;

public sealed class DutyService
{
    public List<DutyData> Duties { get; } = [];
    public Dictionary<uint, DutyData> DutyLookup { get; } = [];

    public DutyService()
    {
        LoadDuties();
    }

    private void LoadDuties()
    {
        var cfcSheet = Svc.Data.GetExcelSheet<ContentFinderCondition>();
        if (cfcSheet == null)
            return;

        foreach (var cfc in cfcSheet)
        {
            var name = cfc.Name.ExtractText();
            if (string.IsNullOrWhiteSpace(name))
                continue;

            // Filter to actual combat duties
            var contentTypeId = cfc.ContentType.RowId;
            if (contentTypeId is not (2 or 4 or 5 or 28 or 37))
                continue;

            var type = contentTypeId switch
            {
                2 => DutyType.Dungeon,
                4 => DutyType.Trial,
                5 => DutyType.NormalRaid,
                28 => DutyType.AllianceRaid,
                37 => DutyType.Savage,
                _ => DutyType.Other,
            };

            var expansionId = cfc.Content.ValueNullable is { } content
                ? 0u // Will be resolved from territory
                : 0u;

            var duty = new DutyData
            {
                ContentId = cfc.RowId,
                Name = name,
                Type = type,
                Level = (byte)cfc.ClassJobLevelRequired,
                ExpansionId = expansionId,
                IconId = (ushort)cfc.ContentType.ValueNullable?.Icon ?? 0,
            };

            Duties.Add(duty);
            DutyLookup[cfc.RowId] = duty;
        }

        Duties.Sort((a, b) => a.Level != b.Level
            ? a.Level.CompareTo(b.Level)
            : string.Compare(a.Name, b.Name, StringComparison.Ordinal));
    }

    public DutyData? FindByName(string searchTerm)
    {
        return Duties.FirstOrDefault(d =>
            d.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
    }

    public DutyData? FindByContentId(uint contentId)
    {
        DutyLookup.TryGetValue(contentId, out var duty);
        return duty;
    }

    public List<DutyData> Search(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return Duties;

        return Duties.Where(d =>
            d.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
