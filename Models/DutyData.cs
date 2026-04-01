namespace DutyBestie.Models;

public enum DutyType
{
    Dungeon,
    Trial,
    NormalRaid,
    AllianceRaid,
    Savage,
    Ultimate,
    Other,
}

public enum Role
{
    Tank,
    Healer,
    Dps,
    All,
}

public sealed class DutyData
{
    public uint ContentId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string EnglishName { get; init; } = string.Empty;
    public DutyType Type { get; init; }
    public byte Level { get; init; }
    public uint ExpansionId { get; init; }
    public string Expansion { get; init; } = string.Empty;
    public ushort IconId { get; init; }
    public int BossCount { get; init; }
    public bool IsUnlocked { get; set; }
    public List<BossData> Bosses { get; init; } = [];
}

public sealed class BossData
{
    public string Name { get; init; } = string.Empty;
    public int PhaseCount { get; init; } = 1;
    public List<MechanicData> Mechanics { get; init; } = [];
    public List<string> CommonWipeCauses { get; init; } = [];
}

public sealed class MechanicData
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Role RelevantRole { get; init; } = Role.All;
    public bool IsLethal { get; init; }
}
