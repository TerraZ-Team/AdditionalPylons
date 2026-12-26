using Vega.Contracts.Modules;
using Vega.PluginSdk;

namespace AdditionalPylons;

[ApiVersion(1, 0)]
public sealed class AdditionalPylonsPlugin : VegaPlugin
{
    public override VegaModuleDescriptor Descriptor { get; } = new("AdditionalPylons", "2.0.0", ["Vega.PluginSdk"]);

    protected override void Configure() => World.Tiles.Events.AllowAdditionalPylons(Permissions.infiniteplace);
}
