using p3ppc.InputLibrary.Interfaces;
using p3ppc.fastRun.Configuration;
using p3ppc.fastRun.Template;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.X64;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.fastRun;

public sealed class Mod : ModBase
{
    private Config _configuration;
    private IInputHook? _inputHook;
    private IHook<MovePlayerDelegate>? _movePlayerHook;

    private int _keyboardInput;
    private int _controllerInput;
    private bool _fastRunActive;

    public Mod(ModContext context)
    {
        _configuration = context.Configuration;

        if (!Utils.Initialise(context.Logger, _configuration, context.ModLoader))
        {
            return;
        }

        IReloadedHooks? hooks = context.Hooks;
        if (hooks == null)
        {
            Utils.LogError("Reloaded Hooks is not ready; enable the shared hooks mod.");
            return;
        }

        var inputHookController = context.ModLoader.GetController<IInputHook>();
        if (inputHookController == null || !inputHookController.TryGetTarget(out _inputHook) || _inputHook == null)
        {
            Utils.LogError("P3P Input Library is not ready; enable it.");
            return;
        }

        _inputHook.OnInput += OnInput;

        Utils.SigScan("40 53 48 83 EC 50 0F 29 74 24 ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 ?? 48 8B D9 0F 28 F1 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 5B ??", "MovePlayer", address =>
        {
            _movePlayerHook = hooks.CreateHook<MovePlayerDelegate>(MovePlayer, address).Activate();
        });

        Utils.Log("Fast Run is ready.");
    }

    private void OnInput(int input, bool risingEdge, bool controlType)
    {
        int runButton = (int)_configuration.RunButton;
        int previousInput = controlType ? _keyboardInput : _controllerInput;
        int currentInput = risingEdge ? input : 0;

        if (controlType)
        {
            _keyboardInput = currentInput;
        }
        else
        {
            _controllerInput = currentInput;
        }

        bool wasRunPressed = (previousInput & runButton) != 0;
        bool isRunPressed = (currentInput & runButton) != 0;

        if (_configuration.ToggleFastRun)
        {
            if (isRunPressed && !wasRunPressed)
            {
                _fastRunActive = !_fastRunActive;
                Utils.LogDebug($"Fast Run toggled {(_fastRunActive ? "on" : "off")}.");
            }

            return;
        }

        bool fastRunActive = (_keyboardInput & runButton) != 0 || (_controllerInput & runButton) != 0;

        if (_fastRunActive != fastRunActive)
        {
            _fastRunActive = fastRunActive;
            Utils.LogDebug($"Fast Run {(_fastRunActive ? "started" : "stopped")}.");
        }
    }

    private void MovePlayer(nint controller, float distance)
    {
        if (_fastRunActive)
        {
            distance *= (float)_configuration.RunSpeedMultiplier;
        }

        _movePlayerHook!.OriginalFunction(controller, distance);
    }

    public override void ConfigurationUpdated(Config configuration)
    {
        _configuration = configuration;
        Utils.UpdateConfiguration(configuration);

        _keyboardInput = 0;
        _controllerInput = 0;
        _fastRunActive = false;

        Utils.LogDebug("Fast Run settings updated.");
    }

    [Function(CallingConventions.Microsoft)]
    private delegate void MovePlayerDelegate(nint controller, float distance);

#pragma warning disable CS8618
    public Mod() { }
#pragma warning restore CS8618
}
