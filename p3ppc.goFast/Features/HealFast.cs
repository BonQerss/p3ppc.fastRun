namespace p3ppc.goFast.Features;

/// <summary>
/// Code-mod port of healFAST.expatch. All three entries are plain Inaba
/// "replacement" patches, so they are applied as direct byte writes.
/// </summary>
internal static class HealFast
{
    internal static void Initialise()
    {
        Replace("Skip Passive Recovery Presentation",
            "44 39 7C 24 50 75 68 44 39 7C 24 54 75 61",
            new byte[] { 0x8B, 0x44, 0x24, 0x50, 0x0B, 0x44, 0x24, 0x54, 0x0F, 0x85, 0xFF, 0x00, 0x00, 0x00 });

        Replace("Skip Combined Recovery Presentation",
            "44 39 7C 24 50 75 0B 44 39 7C 24 54 0F 84 9E 00 00 00",
            new byte[] { 0xE9, 0xAB, 0x00, 0x00, 0x00 });

        Replace("Skip Passive Recovery Animation",
            "44 39 7C 24 50 74 27 48 8B 4B 38 45 33 C0 33 D2 E8 ?? ?? ?? ??",
            new byte[] { 0xE9, 0x47, 0x00, 0x00, 0x00 });
    }

    private static void Replace(string name, string pattern, byte[] bytes)
    {
        Utils.SigScan(pattern, $"healFAST: {name}", address =>
        {
            if (Utils.WriteBytes(address, bytes))
            {
                Utils.LogDebug($"healFAST: {name} enabled.");
            }
            else
            {
                Utils.LogError($"healFAST: could not write {name}.");
            }
        });
    }
}
