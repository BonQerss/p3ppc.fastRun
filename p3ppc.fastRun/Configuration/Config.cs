using p3ppc.InputLibrary.Interfaces;
using p3ppc.fastRun.Template.Configuration;
using System.ComponentModel;

namespace p3ppc.fastRun.Configuration;

public class Config : Configurable<Config>
{
    [DisplayName("Debug Mode")]
    [Description("Logs additional Fast Run information to the Reloaded-II console.")]
    [DefaultValue(false)]
    public bool DebugEnabled { get; set; } = false;

    [DisplayName("Run Button")]
    [Description("Sets the Fast Run button.")]
    [DefaultValue(InputType.Circle)]
    public InputType RunButton { get; set; } = InputType.Circle;

    [DisplayName("Toggle Fast Run")]
    [Description("Toggles Fast Run with one press instead of holding the button.")]
    [DefaultValue(false)]
    public bool ToggleFastRun { get; set; } = false;

    [DisplayName("Run Speed Multiplier")]
    [Description("Changes the Fast Run speed.")]
    [DefaultValue(1.3)]
    public double RunSpeedMultiplier { get; set; } = 1.3;
}

public class ConfiguratorMixin : ConfiguratorMixinBase
{
}
