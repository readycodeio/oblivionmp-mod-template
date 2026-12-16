using Microsoft.Extensions.Logging;
using ReadyM.Api.DI;
using ReadyM.SDK.Attributes;

namespace ExampleMod.Server;

// The server half's entry point. As on the client, services and RPC handlers are found on their own, and Init
// resolves what it needs.
[ModEntry]
public sealed partial class Mod
{
    // Runs once every mod's services are registered, before any of them starts.
    private void Init(IDependencyResolver services)
    {
        services.Resolve<ILogger>().LogInformation("Example server mod loaded");
    }
}
