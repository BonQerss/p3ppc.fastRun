using p3ppc.fastRun.Configuration;
using p3ppc.InputLibrary.Interfaces;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.X64;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.fastRun;

internal unsafe class FastRun
{
    private readonly IReloadedHooks _hooks;
    private Config _config;

    private IHook<MoveActorDelegate>? _moveHook;

    private long _moveCallCount;
    private bool _lastRunHeld;
    private int _keyboardInput;
    private int _controllerInput;
    private bool _keyboardRunHeld;
    private bool _controllerRunHeld;
    private readonly HashSet<nint> _seenControllers = new();

    // User-generated signature for FUN_14020f0b0.
    private const string MoveActorPattern =
        "40 53 48 83 EC 50 0F 29 74 24 ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 ?? 48 8B D9 0F 28 F1 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 5B ??";

    internal FastRun(IReloadedHooks hooks, Config config, IInputHook inputHook)
    {
        _hooks = hooks;
        _config = config;

        inputHook.OnInput += OnInput;

        Utils.Log(
            $"Starting. RunSpeedMultiplier={_config.RunSpeedMultiplier}, " +
            $"KeyboardRunButton={_config.KeyboardRunButton}, " +
            $"ControllerRunButton={_config.ControllerRunButton}.");

        FindMoveActor();
    }

    internal void UpdateConfig(Config config)
    {
        _config = config;
        UpdateRunHeldStates();

        Utils.Log(
            $"Config updated. RunSpeedMultiplier={_config.RunSpeedMultiplier}, " +
            $"KeyboardRunButton={_config.KeyboardRunButton}, " +
            $"ControllerRunButton={_config.ControllerRunButton}.");
    }

    private void FindMoveActor()
    {
        Utils.SigScan(MoveActorPattern, "FUN_14020f0b0 / field movement vector scaler", address =>
        {
            _moveHook = _hooks
                .CreateHook<MoveActorDelegate>(MoveActor, address)
                .Activate();

            Utils.Log($"Hooked FUN_14020f0b0 at 0x{(nuint)address:X}.");
        });
    }

    private void MoveActor(nint controller, float distance)
    {
        _moveCallCount++;

        bool runHeld = _keyboardRunHeld || _controllerRunHeld;

        if (_seenControllers.Add(controller))
        {
            Utils.Log(
                $"New movement controller 0x{(nuint)controller:X}: " +
                $"distance={distance:0.###}, runHeld={runHeld}.");
        }

        if (runHeld != _lastRunHeld)
        {
            Utils.Log(
                $"Fast run held changed -> {runHeld}. " +
                $"controller=0x{(nuint)controller:X}, distance={distance:0.###}.");
            _lastRunHeld = runHeld;
        }

        float finalDistance = distance;

        if (runHeld)
        {
            finalDistance *= (float)_config.RunSpeedMultiplier;

            if (_moveCallCount <= 20 || _moveCallCount % 300 == 0)
            {
                Utils.Log(
                    $"Fast run movement: controller=0x{(nuint)controller:X}, " +
                    $"distance={distance:0.###} -> {finalDistance:0.###}.");
            }
        }
        else if (_moveCallCount <= 10)
        {
            Utils.Log(
                $"Movement call #{_moveCallCount}: controller=0x{(nuint)controller:X}, " +
                $"distance={distance:0.###}.");
        }

        _moveHook!.OriginalFunction(controller, finalDistance);
    }

    private void OnInput(int input, bool risingEdge, bool controlType)
    {
        int currentInput = risingEdge ? input : 0;

        if (controlType)
            _keyboardInput = currentInput;
        else
            _controllerInput = currentInput;

        UpdateRunHeldStates();
    }

    private void UpdateRunHeldStates()
    {
        _keyboardRunHeld =
            (_keyboardInput & (int)_config.KeyboardRunButton) != 0;

        _controllerRunHeld =
            (_controllerInput & (int)_config.ControllerRunButton) != 0;
    }

    [Function(CallingConventions.Microsoft)]
    private delegate void MoveActorDelegate(nint controller, float distance);
}
