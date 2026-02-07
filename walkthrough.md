# NATS JetStream Integration - Walkthrough

## ✅ Implementation Complete

Successfully upgraded the DWS system to use NATS JetStream with modern NATS.Net v2.x packages for reliable message streaming.

---

## 📦 Package Changes

### [Dws.Api.csproj](file:///d:/Works/DWS/dws-system/Dws.Api/Dws.Api.csproj)

**Removed:**
- `NATS.Client` v1.1.8 (legacy package)

**Added:**
- `NATS.Client.Core` v2.4.0
- `NATS.Client.JetStream` v2.4.0

These packages provide modern async/await support and full JetStream functionality.

---

## 🆕 New Services Created

### 1. [INatsPublisher.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/INatsPublisher.cs)

Interface for publishing messages to JetStream:
- Generic `PublishAsync<T>` method
- Enables dependency injection
- Makes code testable

### 2. [NatsJetStreamService.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/NatsJetStreamService.cs)

Manages NATS connection and JetStream configuration:
- Creates NATS connection on startup
- Initializes JetStream stream: `DWS_STREAM`
- Configures durable consumer: `dws-consumer`
- Retention policy: Work queue (messages deleted after ack)
- Max messages: 10,000
- Max age: 24 hours

### 3. [NatsPublisherService.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/NatsPublisherService.cs)

Publishes messages to JetStream:
- JSON serialization
- Async publishing with acknowledgment
- Error handling and logging

### 4. [NatsConsumerService.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/NatsConsumerService.cs)

Background service for consuming messages:
- Runs continuously in background
- Durable consumer (survives restarts)
- Automatic acknowledgment
- Logs all consumed messages
- Graceful shutdown handling

---

## 🔄 Modified Files

### [SimulatedPlcReader.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Plc/SimulatedPlcReader.cs)

**Changes:**
- Removed direct NATS connection code
- Injected `INatsPublisher` via constructor
- Uses `PublishAsync` method
- Cleaner, more testable code

**Before:**
```csharp
var cf = new ConnectionFactory();
using var natsConnection = cf.CreateConnection(_natsUrl);
var json = JsonSerializer.Serialize(scan);
natsConnection.Publish(_natsSubject, bytes);
```

**After:**
```csharp
_natsPublisher.PublishAsync(_natsSubject, scan).Wait();
```

### [RealPlcReader.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Plc/RealPlcReader.cs)

**Changes:**
- Same refactoring as SimulatedPlcReader
- Uses `INatsPublisher` service
- Removed old NATS.Client code

### [Program.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Program.cs)

**Changes:**
- Added `using Services;` directive
- Registered `NatsJetStreamService` as singleton
- Registered `INatsPublisher` → `NatsPublisherService`
- Registered `NatsConsumerService` as hosted service
- Initialize JetStream on startup

**Service Registration:**
```csharp
builder.Services.AddSingleton<NatsJetStreamService>();
builder.Services.AddSingleton<INatsPublisher, NatsPublisherService>();
builder.Services.AddHostedService<NatsConsumerService>();

// Initialize NATS JetStream
var natsService = builder.Services.BuildServiceProvider()
    .GetRequiredService<NatsJetStreamService>();
await natsService.InitializeAsync();
```

### [appsettings.json](file:///d:/Works/DWS/dws-system/Dws.Api/appsettings.json)

**Added JetStream Configuration:**
```json
"JetStream": {
  "Url": "nats://localhost:4222",
  "StreamName": "DWS_STREAM",
  "Subjects": ["plc.data", "plc.ack"],
  "ConsumerName": "dws-consumer",
  "MaxMessages": 10000
}
```

---

## 🏗️ Architecture

### Message Flow

```
PLC Reader (Simulated/Real)
         ↓
   INatsPublisher
         ↓
  JetStream Stream (DWS_STREAM)
         ↓
  NatsConsumerService
         ↓
   Process & Log
```

### Service Lifecycle

1. **Startup**: `NatsJetStreamService.InitializeAsync()` creates stream and consumer
2. **Publishing**: `DwsWorker` reads PLC → publishes via `INatsPublisher`
3. **Consuming**: `NatsConsumerService` continuously processes messages
4. **Persistence**: Messages stored in JetStream until acknowledged

---

## 🧪 Testing Instructions

### 1. Start the Application

```powershell
cd d:\Works\DWS\dws-system\Dws.Api
docker-compose up --build
```

### 2. Expected Logs

✅ **Stream Creation:**
```
Connecting to NATS at nats://localhost:4222
Connected to NATS successfully
Creating/updating JetStream stream: DWS_STREAM
Stream DWS_STREAM created/updated successfully
Creating/updating consumer: dws-consumer
Consumer dws-consumer created/updated successfully
```

✅ **Message Publishing:**
```
Published scan 1 to JetStream subject 'plc.data'
Published scan 2 to JetStream subject 'plc.data'
...
```

✅ **Message Consumption:**
```
Starting NATS JetStream consumer for stream 'DWS_STREAM', consumer 'dws-consumer'
Consumed message from JetStream - ScanId: 1, Subject: plc.data, Sequence: 1
Consumed message from JetStream - ScanId: 2, Subject: plc.data, Sequence: 2
...
```

### 3. Verify Endpoints

**Health Check:**
```powershell
curl http://localhost:8080/health
```

**Scans Data:**
```powershell
curl http://localhost:8080/scans
```

**NATS Monitoring:**
```powershell
curl http://localhost:8222/jsz
```

---

## 🎯 Key Benefits

1. **Reliability**: Messages persist in JetStream until acknowledged
2. **Durability**: Consumer survives service restarts
3. **Scalability**: Can run multiple API instances
4. **Testability**: Services use dependency injection
5. **Maintainability**: Clean separation of concerns
6. **Modern API**: Async/await throughout

---

## 📚 Configuration Reference

| Setting | Value | Description |
|---------|-------|-------------|
| Stream Name | `DWS_STREAM` | JetStream stream name |
| Subjects | `plc.data`, `plc.ack` | Message subjects |
| Consumer Name | `dws-consumer` | Durable consumer name |
| Retention | Work queue | Messages deleted after ack |
| Max Messages | 10,000 | Stream capacity |
| Max Age | 24 hours | Message expiration |
| Ack Policy | Explicit | Manual acknowledgment |
| Max Deliver | 3 | Redelivery attempts |
| Ack Wait | 30 seconds | Acknowledgment timeout |

---

## 🚀 Next Steps

The implementation is complete and ready to test. Follow the testing guide for detailed verification steps:

📖 [Testing Guide](file:///C:/Users/HP/.gemini/antigravity/brain/e6af2438-5dd9-4369-8d74-d7ec77100c80/testing_guide.md)

To run the application:
```powershell
cd d:\Works\DWS\dws-system\Dws.Api
docker-compose up --build
```

---

## 🔧 Troubleshooting & Known Fixes

During integration, several critical issues were resolved. Reference these if you encounter problems:

### 1. NATS Connection in Docker
**Issue:** `NatsException: can not connect uris: nats://localhost:4222`
**Fix:** In Docker, `localhost` refers to the container itself.
- **Config:** Updated `appsettings.json` to use `nats://nats:4222`.
- **Compose:** Added `depends_on: - nats` to API service.
- **Retry Logic:** Implemented retry loop in `InitializeAsync` to wait for NATS container.

### 2. Service Initialization Order
**Issue:** "JetStream context not initialized" in `NatsConsumerService`.
**Fix:** The Singleton `NatsJetStreamService` must be initialized using the *application's* service provider, not a temporary one.
- **Code:** Moved `InitializeAsync()` call to *after* `builder.Build()` using `app.Services.GetRequiredService`.

### 3. Stream Configuration Limits
**Issue:** "You must set maxBytes or maxMsgs" when creating `WorkQueue` stream.
**Fix:** NATS Server requires explicit limits for WorkQueue retention.
- **Config:** Explicitly set `MaxBytes = 1024 * 1024 * 1024` (1GB) in `StreamConfig`. `MaxMsgs` alone may not be sufficient depending on server version/policy. 

### 4. Background Service Crash
**Issue:** "Fatal error in NATS consumer service" causes app to exit immediately with code 0.
**Fix:** Ensure NATS is fully initialized before the application starts, and check logs for specific NATS Server error messages.

### 5. Consumer Configuration Error
**Issue:** `NatsJSException: You must set maxBytes or maxMsgs` in `NatsConsumerService`.
**Fix:** Do not pass an empty `new NatsJSConsumeOpts()` to `ConsumeAsync`. Use the default (null) or provide specific limits.
- **Code:** Changed `ConsumeAsync(..., opts: new NatsJSConsumeOpts(), ...)` to `ConsumeAsync(..., ...)` (using defaults).
