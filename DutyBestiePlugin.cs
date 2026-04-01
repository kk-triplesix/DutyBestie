using Dalamud.Game.Gui.Dtr;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using ECommons;
using ECommons.DalamudServices;
using DutyBestie.Services;
using DutyBestie.UI;

namespace DutyBestie;

public sealed class DutyBestiePlugin : IDalamudPlugin, IDisposable
{
    private readonly WindowSystem _windowSystem;
    private readonly MainWindow _mainWindow;
    private readonly BriefingWindow _briefingWindow;
    private readonly SettingsWindow _settingsWindow;
    private readonly DutyService _dutyService;
    private readonly ConfigService _configService;
    private readonly IDtrBarEntry _dtrEntry;

    public DutyBestiePlugin(IDalamudPluginInterface pluginInterface)
    {
        ECommonsMain.Init(pluginInterface, this);

        _dutyService = new DutyService();
        _configService = new ConfigService();
        _briefingWindow = new BriefingWindow(_dutyService, _configService);
        _settingsWindow = new SettingsWindow(_configService);
        _mainWindow = new MainWindow(_dutyService, _briefingWindow, _configService, _settingsWindow);

        _windowSystem = new WindowSystem("DutyBestie");
        _windowSystem.AddWindow(_mainWindow);
        _windowSystem.AddWindow(_briefingWindow);
        _windowSystem.AddWindow(_settingsWindow);

        _settingsWindow.IsOpen = false;

        _dtrEntry = Svc.DtrBar.Get("DutyBestie");
        _dtrEntry.OnClick += _ => _mainWindow.Toggle();

        Svc.PluginInterface.UiBuilder.OpenMainUi += OnOpenMainUi;
        Svc.PluginInterface.UiBuilder.OpenConfigUi += () => _settingsWindow.Toggle();
        Svc.PluginInterface.UiBuilder.Draw += OnDraw;
        Svc.ClientState.CfPop += OnCfPop;

        Svc.Commands.AddHandler("/duty", new Dalamud.Game.Command.CommandInfo(OnCommand)
        {
            HelpMessage = "/duty — Toggle main window | /duty search <name> — Search duty | /duty briefing — Show current duty briefing"
        });
    }

    private void OnCommand(string command, string args)
    {
        var trimmed = args.Trim();
        var lower = trimmed.ToLowerInvariant();

        switch (lower)
        {
            case "briefing":
                _briefingWindow.ShowCurrentDuty();
                break;
            default:
                if (lower.StartsWith("search "))
                {
                    var searchTerm = trimmed[7..].Trim();
                    _mainWindow.SearchAndOpen(searchTerm);
                }
                else
                {
                    _mainWindow.Toggle();
                }
                break;
        }
    }

    private void OnOpenMainUi() => _mainWindow.Toggle();

    private void OnCfPop(Dalamud.Game.Gui.ContentFinderPopupInfo info)
    {
        if (_configService.Settings.ShowOnCfPop)
            _briefingWindow.ShowForContentId(info.ContentFinderConditionId);
    }

    private void OnDraw()
    {
        if (Svc.GameGui.GameUiHidden) return;
        _windowSystem.Draw();
    }

    public void Dispose()
    {
        Svc.ClientState.CfPop -= OnCfPop;
        Svc.Commands.RemoveHandler("/duty");
        Svc.PluginInterface.UiBuilder.OpenMainUi -= OnOpenMainUi;
        Svc.PluginInterface.UiBuilder.Draw -= OnDraw;
        _dtrEntry.Remove();
        ECommonsMain.Dispose();
    }
}
