using Microsoft.Extensions.Logging;
using ReadyM.Api.DI;
using ReadyM.SDK.Attributes;

namespace ExampleMod.Client;

// The mod's entry point, one per half. Classes marked [Service] or [RpcHandlersFor] are found and
// created on their own, so this only needs to exist. Its Init resolves what it needs.
[ModEntry]
public sealed partial class Mod
{
    // Runs once every mod's services are registered, before any of them starts.
    private void Init(IDependencyResolver services)
    {
        services.Resolve<ILogger>().LogInformation("Example mod loaded. Alt+N adds gold, Alt+B shows your balance, Alt+P pings nearby players.");
    }
}
