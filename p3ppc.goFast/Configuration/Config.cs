using p3ppc.InputLibrary.Interfaces;
using p3ppc.goFast.Template.Configuration;
using System.ComponentModel;

namespace p3ppc.goFast.Configuration;

public class Config : Configurable<Config>
{
    [Category("General")]
    [DisplayName("Debug Mode")]
    [Description("Logs additional goFast information to the Reloaded-II console.")]
    [DefaultValue(false)]
    public bool DebugEnabled { get; set; } = false;

    // ---------------- fastRun ----------------

    [Category("fastRun")]
    [DisplayName("Enable fastRun")]
    [Description("Hold (or toggle) a button to run faster in the field.")]
    [DefaultValue(true)]
    public bool EnableFastRun { get; set; } = true;

    [Category("fastRun")]
    [DisplayName("Run Button")]
    [Description("Sets the fastRun button.")]
    [DefaultValue(InputType.Circle)]
    public InputType RunButton { get; set; } = InputType.Circle;

    [Category("fastRun")]
    [DisplayName("Toggle fastRun")]
    [Description("Toggles fastRun with one press instead of holding the button.")]
    [DefaultValue(false)]
    public bool ToggleFastRun { get; set; } = false;

    [Category("fastRun")]
    [DisplayName("Run Speed Multiplier")]
    [Description("Changes the fastRun speed.")]
    [DefaultValue(1.3)]
    public double RunSpeedMultiplier { get; set; } = 1.3;

    // ---------------- buffFAST ----------------

    [Category("buffFAST")]
    [DisplayName("Enable buffFAST")]
    [Description("Party-wide buffs and Oracle empower skills play as one quick group action instead of a camera cut per recipient.\nRequires a game restart to change.")]
    [DefaultValue(true)]
    public bool EnableBuffFast { get; set; } = true;

    // ---------------- healFAST ----------------

    [Category("healFAST")]
    [DisplayName("Enable healFAST")]
    [Description("Skips the passive HP/SP recovery presentation and animation at the start of turns.\nRequires a game restart to change.")]
    [DefaultValue(true)]
    public bool EnableHealFast { get; set; } = true;

    // ---------------- warpFAST ----------------

    [Category("warpFAST")]
    [DisplayName("Enable warpFAST")]
    [Description("Adds a Warp option to the Tartarus Square menu that takes you to discovered stairs or access points.\nRequires a game restart to change.")]
    [DefaultValue(true)]
    public bool EnableWarpFast { get; set; } = true;
}

public class ConfiguratorMixin : ConfiguratorMixinBase
{
}
