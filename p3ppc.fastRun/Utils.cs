using p3ppc.fastRun.Configuration;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System.Diagnostics;
using System.Drawing;

namespace p3ppc.fastRun;

internal static class Utils
{
    private const string LogPrefix = "[Fast Run]";

    private static ILogger _logger = null!;
    private static Config _configuration = null!;
    private static IStartupScanner _startupScanner = null!;

    internal static nint BaseAddress { get; private set; }

    internal static bool Initialise(ILogger logger, Config configuration, IModLoader modLoader)
    {
        _logger = logger;
        _configuration = configuration;

        using Process process = Process.GetCurrentProcess();
        BaseAddress = process.MainModule?.BaseAddress ?? 0;
        if (BaseAddress == 0)
        {
            LogError("The P3P base address could not be found.");
            return false;
        }

        var scannerController = modLoader.GetController<IStartupScanner>();
        if (scannerController == null || !scannerController.TryGetTarget(out _startupScanner) || _startupScanner == null)
        {
            LogError("Reloaded.Memory.SigScan is unavailable.");
            return false;
        }

        return true;
    }

    internal static void UpdateConfiguration(Config configuration) => _configuration = configuration;

    internal static void Log(string message) => _logger.WriteLine($"{LogPrefix} {message}");

    internal static void LogDebug(string message)
    {
        if (_configuration.DebugEnabled)
        {
            _logger.WriteLine($"{LogPrefix} {message}");
        }
    }

    internal static void LogError(string message) => _logger.WriteLine($"{LogPrefix} ERROR: {message}", Color.Red);

    internal static void SigScan(string pattern, string name, Action<nint> action)
    {
        _startupScanner.AddMainModuleScan(pattern, result =>
        {
            if (!result.Found)
            {
                LogError($"Unable to find {name}.");
                return;
            }

            nint address = BaseAddress + result.Offset;
            LogDebug($"Resolved {name}.");
            action(address);
        });
    }
}
