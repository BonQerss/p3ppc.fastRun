using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p3ppc.goFast.Features;

/// <summary>
/// Code-mod port of buffFAST_v23_Oracle_No_Recipient_Hold.expatch.
/// Inaba "order = before" maps to AsmHookBehaviour.ExecuteFirst and "order = only" to
/// DoNotExecuteOriginal (Inaba builds its patches on the same Reloaded asm hooks).
/// {jump X} becomes GetAbsoluteJumpMnemonics.
/// </summary>
internal sealed class BuffFast
{
    private readonly IReloadedHooks _hooks;
    private readonly List<IAsmHook> _asmHooks = new();

    internal BuffFast(IReloadedHooks hooks)
    {
        _hooks = hooks;
    }

    internal void Initialise()
    {
        // Party-wide buffs and heals use the enemy version (0x1A) of the cast camera (0x19), so the whole party is in view.
        // Only the camera changes; the caster stays a party member, so the Evoker summon plays and no critical cut-in shows.
        Utils.SigScan("BA 19 00 00 00 49 8B CE E8 ?? ?? ?? ?? 33 D2 48 8B C8 40 88 38 4C 89 60 08", "buffFAST: Party Group Camera", address =>
        {
            string[] asm =
            {
                "use64",
                "pushfq",
                "push r10",
                "push r11",

                "mov r11, [r14 + 0x38]",
                "test r11, r11",
                "jz bufffast_native",
                "cmp byte [r11 + 0xA2], 0",
                "jne bufffast_native",

                "movzx r10d, word [r14 + 0xAA]",
                "cmp r10d, 2",
                "jb bufffast_native",
                "cmp r10d, 12",
                "ja bufffast_native",

                "cmp word [r14 + 0xAC], 2",
                "je bufffast_check_targets",
                "cmp word [r14 + 0xAC], 3",
                "jne bufffast_native",

                "bufffast_check_targets:",
                "mov r11, [r14 + r10*8 + 0x40]",
                "test r11, r11",
                "jz bufffast_native",
                "mov r11, [r11 + 0x38]",
                "test r11, r11",
                "jz bufffast_native",
                "cmp byte [r11 + 0xA2], 0",
                "jne bufffast_native",
                "dec r10",
                "jnz bufffast_check_targets",

                "mov edx, 0x1A",

                "bufffast_native:",
                "pop r11",
                "pop r10",
                "popfq",
            };

            // At the mov rcx, r14 after mov edx, 0x19, so the swapped id reaches the call
            Activate(asm, address + 5, AsmHookBehaviour.ExecuteFirst, "Party Group Camera");
        });

        // Oracle Empower - Suppress Recipient Solo Camera (order = only)
        Utils.SigScan("74 2D 49 8B 56 38 41 B8 02 00 00 00 48 8B 4F 38 E8 3F 13 06 00", "buffFAST: Oracle Suppress Recipient Camera", address =>
        {
            string skipNative = _hooks.Utilities.GetAbsoluteJumpMnemonics(address + 47, true);

            string[] asm =
            {
                "use64",
                "pushfq",
                "push r10",

                "cmp word [r14 + 0xAC], 2",
                "jne oracle_native",
                "movzx r10d, word [r14 + 0xAE]",
                "cmp r10d, 0x149",
                "jb oracle_native",
                "cmp r10d, 0x14B",
                "ja oracle_native",
                "test word [r14 + 0x1C], 0x100",
                "jz oracle_native",
                "cmp word [r14 + 0xAA], 2",
                "jb oracle_native",

                "pop r10",
                "popfq",
                skipNative,

                "oracle_native:",
                "pop r10",
                "popfq",
                "jz oracle_skip_native",
                "mov rdx, [r14 + 0x38]",
                "mov r8d, 2",
                "mov rcx, [rdi + 0x38]",
                _hooks.Utilities.GetAbsoluteJumpMnemonics(address + 16, true),

                "oracle_skip_native:",
                skipNative,
            };

            Activate(asm, address, AsmHookBehaviour.DoNotExecuteOriginal, "Oracle Suppress Recipient Camera");
        });

        // Oracle Empower - Reuse V8 Enemy Presentation Choice
        Utils.SigScan("84 D2 0F 88 A1 00 00 00 39 75 84 74 16 49 8B 56 48", "buffFAST: Oracle Enemy Presentation Choice", address =>
        {
            string[] asm =
            {
                "use64",
                "pushfq",
                "push r10",

                "test word [r14 + 0x1C], 0x100",
                "jz oracle_native_camera",
                "cmp word [r14 + 0xAC], 2",
                "jne oracle_native_camera",
                "movzx r10d, word [r14 + 0xAE]",
                "cmp r10d, 0x149",
                "jb oracle_native_camera",
                "cmp r10d, 0x14B",
                "ja oracle_native_camera",
                "cmp word [r14 + 0xAA], 2",
                "jb oracle_native_camera",

                "mov dl, 1",
                "mov dword [rbp - 0x7C], esi",

                "oracle_native_camera:",
                "pop r10",
                "popfq",
            };

            Activate(asm, address, AsmHookBehaviour.ExecuteFirst, "Oracle Enemy Presentation Choice");
        });

        // Oracle Presentation - Queue Native Enemy Camera for Whole Action
        Utils.SigScan("E8 28 F2 01 00 33 D2 48 89 45 90 4C 8B E8 C6 00 05 49 8B 4C 24 58", "buffFAST: Oracle Queue Enemy Camera", address =>
        {
            string[] asm =
            {
                "use64",
                "pushfq",
                "push r10",

                "test word [r14 + 0x1C], 0x100",
                "jz oracle_native_event",
                "cmp word [r14 + 0xAC], 2",
                "jne oracle_native_event",
                "movzx r10d, word [r14 + 0xAE]",
                "cmp r10d, 0x149",
                "jb oracle_native_event",
                "cmp r10d, 0x14B",
                "ja oracle_native_event",
                "cmp word [r14 + 0xAA], 2",
                "jb oracle_native_event",

                "mov edx, 1",
                "cmp rdi, [r14 + 0x48]",
                "jne oracle_native_event",

                "mov rcx, r14",
                "mov edx, 0x1A",

                "oracle_native_event:",
                "pop r10",
                "popfq",
            };

            Activate(asm, address, AsmHookBehaviour.ExecuteFirst, "Oracle Queue Enemy Camera");
        });

        // Oracle Presentation - Remove Recipient Hold
        Utils.SigScan("4C 89 78 60 E8 23 A9 04 00 83 BB 64 01 00 00 00", "buffFAST: Oracle Remove Recipient Hold", address =>
        {
            string[] asm =
            {
                "use64",
                "pushfq",
                "push r10",

                "test word [r14 + 0x1C], 0x100",
                "jz oracle_hold_native",
                "cmp word [r14 + 0xAC], 2",
                "jne oracle_hold_native",
                "movzx r10d, word [r14 + 0xAE]",
                "cmp r10d, 0x149",
                "jb oracle_hold_native",
                "cmp r10d, 0x14B",
                "ja oracle_hold_native",
                "cmp word [r14 + 0xAA], 2",
                "jb oracle_hold_native",

                "mov dword [rax + 0x4C], 0",

                "oracle_hold_native:",
                "pop r10",
                "popfq",
            };

            Activate(asm, address, AsmHookBehaviour.ExecuteFirst, "Oracle Remove Recipient Hold");
        });
    }

    private void Activate(string[] asm, nint address, AsmHookBehaviour behaviour, string name)
    {
        try
        {
            _asmHooks.Add(_hooks.CreateAsmHook(asm, address, behaviour).Activate());
            Utils.LogDebug($"buffFAST: {name} enabled.");
        }
        catch (Exception ex)
        {
            Utils.LogError($"buffFAST: failed to apply {name}: {ex.Message}");
        }
    }
}
