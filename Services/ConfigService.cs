using ECommons.DalamudServices;
using DutyBestie.Models;

namespace DutyBestie.Services;

public sealed class ConfigService
{
    private readonly PluginConfig _config;

    public ConfigService()
    {
        _config = Svc.PluginInterface.GetPluginConfig() as PluginConfig ?? new PluginConfig();
    }

    public BriefingSettings Settings => _config.Settings;

    public void Save()
    {
        Svc.PluginInterface.SavePluginConfig(_config);
    }
}
