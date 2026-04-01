using System.Numerics;
using Dalamud.Configuration;

namespace DutyBestie.Models;

[Serializable]
public sealed class PluginConfig : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public BriefingSettings Settings { get; set; } = new();
}

[Serializable]
public sealed class BriefingSettings
{
    public bool ShowOnCfPop = true;
    public bool ShowRoleTips = true;
    public bool HighlightLethalMechanics = true;
    public float FontScale = 1.0f;
    public float BackgroundAlpha = 0.90f;
    public float WindowRounding = 10.0f;
    public Vector4 TextColor = new(0.92f, 0.93f, 0.95f, 1.00f);
    public Vector4 HeaderColor = new(0.33f, 0.79f, 0.79f, 1.00f);
    public Vector4 LethalColor = new(0.90f, 0.35f, 0.40f, 1.00f);
    public Vector4 BackgroundColor = new(0.08f, 0.08f, 0.14f, 1.00f);
}
