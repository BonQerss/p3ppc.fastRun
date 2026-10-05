using p3ppc.fastRun.Template.Configuration;
using System.ComponentModel;

namespace p3ppc.fastRun.Configuration;

public class Config : Configurable<Config>
{
    [Category("Movement")]
    [DisplayName("Run Speed Multiplier")]
    [Description("Tartarus movement speed while holding the configured run button. 1.0 is vanilla speed. Decimal values such as 1.5 are supported.")]
    [DefaultValue(2.0)]
    public double RunSpeedMultiplier { get; set; } = 2.0;

    [Category("Input")]
    [DisplayName("Keyboard Run Button")]
    [Description("Keyboard button that enables fast run.")]
    [DefaultValue(RunButton.B)]
    public RunButton KeyboardRunButton { get; set; } = RunButton.B;

    [Category("Input")]
    [DisplayName("Controller Run Button")]
    [Description("Controller button that enables fast run.")]
    [DefaultValue(RunButton.B)]
    public RunButton ControllerRunButton { get; set; } = RunButton.B;
}

public class ConfiguratorMixin : ConfiguratorMixinBase
{
}
