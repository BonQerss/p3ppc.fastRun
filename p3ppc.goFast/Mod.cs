using p3ppc.InputLibrary.Interfaces;
using p3ppc.goFast.Configuration;
using p3ppc.goFast.Features;
using p3ppc.goFast.Template;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.X64;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.goFast;

public sealed class Mod : ModBase
{
    private Config _configuration;
    private IInputHook? _inputHook;
    private IHook<MovePlayerDelegate>? _movePlayerHook;
    private BuffFast? _buffFast;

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

        // warpFAST only needs the file emulators, so register it before anything that can bail out.
        if (_configuration.EnableWarpFast)
        {
            WarpFast.Initialise(context.ModLoader, context.ModConfig.ModId);
        }

        if (_configuration.EnableHealFast)
        {
            HealFast.Initialise();
        }

        IReloadedHooks? hooks = context.Hooks;
        if (hooks == null)
        {
            Utils.LogError("Reloaded Hooks is not ready; enable the shared hooks mod. fastRun and buffFAST are unavailable.");
            return;
        }

        if (_configuration.EnableBuffFast)
        {
            _buffFast = new BuffFast(hooks);
            _buffFast.Initialise();
        }

        InitialiseFastRun(context, hooks);

        Utils.Log($"goFast is ready (fastRun: {OnOff(_configuration.EnableFastRun)}, buffFAST: {OnOff(_configuration.EnableBuffFast)}, " +
                  $"healFAST: {OnOff(_configuration.EnableHealFast)}, warpFAST: {OnOff(_configuration.EnableWarpFast)}).");
    }

    private static string OnOff(bool value) => value ? "on" : "off";

    // ---------------- fastRun ----------------

    private void InitialiseFastRun(ModContext context, IReloadedHooks hooks)
    {
        var inputHookController = context.ModLoader.GetController<IInputHook>();
        if (inputHookController == null || !inputHookController.TryGetTarget(out _inputHook) || _inputHook == null)
        {
            Utils.LogError("P3P Input Library is not ready; enable it. fastRun is unavailable.");
            return;
        }

        _inputHook.OnInput += OnInput;

        // The hook is always installed so fastRun can be switched on and off without a restart.
        Utils.SigScan("40 53 48 83 EC 50 0F 29 74 24 ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 ?? 48 8B D9 0F 28 F1 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 5B ??", "MovePlayer", address =>
        {
            _movePlayerHook = hooks.CreateHook<MovePlayerDelegate>(MovePlayer, address).Activate();
        });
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
                Utils.LogDebug($"fastRun toggled {(_fastRunActive ? "on" : "off")}.");
            }

            return;
        }

        bool fastRunActive = (_keyboardInput & runButton) != 0 || (_controllerInput & runButton) != 0;

        if (_fastRunActive != fastRunActive)
        {
            _fastRunActive = fastRunActive;
            Utils.LogDebug($"fastRun {(_fastRunActive ? "started" : "stopped")}.");
        }
    }

    private void MovePlayer(nint controller, float distance)
    {
        if (_fastRunActive && _configuration.EnableFastRun)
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

        Utils.LogDebug("goFast settings updated. buffFAST, healFAST and warpFAST changes apply after a restart.");
    }

    [Function(CallingConventions.Microsoft)]
    private delegate void MovePlayerDelegate(nint controller, float distance);

#pragma warning disable CS8618
    public Mod() { }
#pragma warning restore CS8618
}
