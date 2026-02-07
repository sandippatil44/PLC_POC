**Dws.Core**

Lightweight .NET 8 library providing a NATS JetStream connection helper and a simple JSON publisher.

**Purpose:**
- Provide a reusable `NatsJetStreamService` to manage JetStream streams/consumers and a `NatsPublisherService` that implements `INatsPublisher` for publishing JSON messages (for example, `DwsScan`).

**Files of interest**
- [Dws.Core.csproj](Dws.Core.csproj)
- [Interfaces/INatsPublisher.cs](Interfaces/INatsPublisher.cs)
- [Models/DwsScan.cs](Models/DwsScan.cs)
- [Services/NatsJetStreamService.cs](Services/NatsJetStreamService.cs)
- [Services/NatsPublisherService.cs](Services/NatsPublisherService.cs)

**Requirements**
- .NET 8 SDK
- A running NATS server with JetStream enabled (default URL: `nats://localhost:4222`)

**Configuration**
Add these keys to your `appsettings.json` or other configuration source:

```json
{
  "Nats": {
    "Url": "nats://localhost:4222"
  },
  "JetStream": {
    "StreamName": "DWS_STREAM",
    "Subjects": [ "shipment.>" ]
  }
}
```

If `Nats:Url` or `JetStream` settings are missing, the code uses sensible defaults (`nats://localhost:4222` and `DWS_STREAM`).

**Dependency Injection / Usage (example)**
This project is a class library — register services in your Host/Console app's `Program.cs`.

Example DI registration and usage with Generic Host:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Dws.Core.Services;
using Dws.Core.Interfaces;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((ctx, services) =>
    {
        services.AddSingleton<NatsJetStreamService>();
        services.AddSingleton<INatsPublisher, NatsPublisherService>();
    })
    .Build();

await using var scope = host.Services.CreateAsyncScope();
var provider = scope.ServiceProvider;

// Initialize the NATS connection & JetStream resources
var nats = provider.GetRequiredService<NatsJetStreamService>();
await nats.InitializeAsync();

// Publish a sample `DwsScan`
var publisher = provider.GetRequiredService<INatsPublisher>();
await publisher.PublishAsync("shipment.arrived", new Dws.Core.Models.DwsScan
{
    ScanId = 1,
    Weight = 12.5f,
    Length = 10.0f,
    Width = 5.0f,
    Height = 2.0f,
    ReadTime = DateTime.UtcNow
});

// Dispose host if you used host.RunAsync() in a real app
```

**Notes & Suggestions**
- Consider calling `InitializeAsync()` early in startup to ensure the stream and consumers exist before publishing.
- Add retry/backoff and health-check integration for production reliability.
- This library serializes messages with `System.Text.Json` — adjust converters if you need custom JSON behavior.

**Build**
From the `Dws.Core` folder:

```powershell
dotnet build Dws.Core.csproj
```

**Next steps (optional)**
- Add a small sample Console app to the repository that demonstrates startup, initialization, and publishing.
- Add unit tests that mock `NatsJetStreamService` to verify `NatsPublisherService` behavior.

---
Generated README for quick onboarding.
