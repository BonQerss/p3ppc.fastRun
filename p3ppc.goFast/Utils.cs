using p3ppc.goFast.Configuration;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;

namespace p3ppc.goFast;

internal static class Utils
{
    private const string LogPrefix = "[goFast]";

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

    /// <summary>Overwrites code bytes in the game's executable (Inaba "replacement" equivalent).</summary>
    internal static bool WriteBytes(nint address, byte[] bytes)
    {
        if (!VirtualProtect(address, (nuint)bytes.Length, PageExecuteReadWrite, out uint oldProtect))
        {
            return false;
        }

        Marshal.Copy(bytes, 0, address, bytes.Length);
        VirtualProtect(address, (nuint)bytes.Length, oldProtect, out _);
        FlushInstructionCache(GetCurrentProcess(), address, (nuint)bytes.Length);
        return true;
    }

    private const uint PageExecuteReadWrite = 0x40;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool VirtualProtect(nint address, nuint size, uint newProtect, out uint oldProtect);

    [DllImport("kernel32.dll")]
    private static extern bool FlushInstructionCache(nint process, nint address, nuint size);

    [DllImport("kernel32.dll")]
    private static extern nint GetCurrentProcess();
}
