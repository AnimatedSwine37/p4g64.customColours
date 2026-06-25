using p4g64.customColours.Configuration;
using p4g64.customColours.Template;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Hooks.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using static p4g64.customColours.Native;
using static p4g64.customColours.Utils;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;

namespace p4g64.customColours;
/// <summary>
/// Your mod logic goes here.
/// </summary>
public unsafe class Mod : ModBase // <= Do not Remove.
{
    /// <summary>
    /// Provides access to the mod loader API.
    /// </summary>
    private readonly IModLoader _modLoader;

    /// <summary>
    /// Provides access to the Reloaded.Hooks API.
    /// </summary>
    /// <remarks>This is null if you remove dependency on Reloaded.SharedLib.Hooks in your mod.</remarks>
    private readonly IReloadedHooks? _hooks;

    /// <summary>
    /// Provides access to the Reloaded logger.
    /// </summary>
    private readonly ILogger _logger;

    /// <summary>
    /// Entry point into the mod, instance that created this class.
    /// </summary>
    private readonly IMod _owner;

    /// <summary>
    /// Provides access to this mod's configuration.
    /// </summary>
    private Config _configuration;

    /// <summary>
    /// The configuration of the currently executing mod.
    /// </summary>
    private readonly IModConfig _modConfig;

    private IAsmHook _saveBgHook;

    private IReverseWrapper<SetSaveBgColourDelegate> _setSaveBgReverseWrapper;

    public Mod(ModContext context)
    {
        _modLoader = context.ModLoader;
        _hooks = context.Hooks;
        _logger = context.Logger;
        _owner = context.Owner;
        _configuration = context.Configuration;
        _modConfig = context.ModConfig;

        Initialise(_logger, _configuration, _modLoader);

        SigScan("E8 ?? ?? ?? ?? 4C 8B A4 24 ?? ?? ?? ?? 41 0F BF 4F ??", "Save Background", address =>
        {
            string[] function =
            {
                "use64",
                "push rcx\npush rdx\npush r8\npush r9",
                "mov rcx, [rsp+ 0x50]",
                "sub rsp, 32",
                $"{_hooks!.Utilities.GetAbsoluteCallMnemonics(SetSaveBgColour, out _setSaveBgReverseWrapper)}",
                "add rsp, 32",
                "pop r9\npop r8\npop rdx\npop rcx",
            };

            _saveBgHook = _hooks.CreateAsmHook(function, address, AsmHookBehaviour.ExecuteFirst).Activate();
        });
    }

    private Colour purple = new Colour { R = 128, G = 80, B = 128, A = 255 };

    private void SetSaveBgColour(RenderPrimitive* prims)
    {
        for(int i = 0; i < 0x18; i++)
        {
            prims[i].Colour = purple;
        }
    }

    [Function(CallingConventions.Microsoft)]
    private delegate void SetSaveBgColourDelegate(RenderPrimitive* prims);

    #region Standard Overrides
    public override void ConfigurationUpdated(Config configuration)
    {
        // Apply settings from configuration.
        // ... your code here.
        _configuration = configuration;
        _logger.WriteLine($"[{_modConfig.ModId}] Config Updated: Applying");
    }
    #endregion

    #region For Exports, Serialization etc.
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public Mod() { }
#pragma warning restore CS8618
    #endregion
}