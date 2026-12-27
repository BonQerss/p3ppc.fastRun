using BF.File.Emulator.Interfaces;
using PAK.Stream.Emulator.Interfaces;
using Reloaded.Mod.Interfaces;

namespace p3ppc.goFast.Features;

/// <summary>
/// warpFAST is pure FlowScript. Its files live in WarpFast\FEmulator rather than the mod's
/// root FEmulator folder (which the emulators would pick up unconditionally), and are only
/// registered with the BF and PAK emulators when the option is enabled.
/// </summary>
internal static class WarpFast
{
    internal static void Initialise(IModLoader modLoader, string modId)
    {
        string emulatorRoot = Path.Combine(modLoader.GetDirectoryForModId(modId), "WarpFast", "FEmulator");
        string bfDir = Path.Combine(emulatorRoot, "BF");
        string pakDir = Path.Combine(emulatorRoot, "PAK");

        if (!Directory.Exists(bfDir) || !Directory.Exists(pakDir))
        {
            Utils.LogError($"warpFAST: script files are missing from {emulatorRoot}.");
            return;
        }

        var bfController = modLoader.GetController<IBfEmulator>();
        if (bfController == null || !bfController.TryGetTarget(out var bfEmulator) || bfEmulator == null)
        {
            Utils.LogError("warpFAST: BF Emulator is not available; enable File Emulation Framework (BF).");
            return;
        }

        var pakController = modLoader.GetController<IPakEmulator>();
        if (pakController == null || !pakController.TryGetTarget(out var pakEmulator) || pakEmulator == null)
        {
            Utils.LogError("warpFAST: PAK Emulator is not available; enable File Emulation Framework (PAK).");
            return;
        }

        bfEmulator.AddDirectory(bfDir);
        pakEmulator.AddDirectory(pakDir);
        Utils.Log("warpFAST scripts registered.");
    }
}
