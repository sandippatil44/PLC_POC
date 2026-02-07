# NATS JetStream Integration Implementation Plan

Upgrading from legacy NATS.Client v1.1.8 to modern NATS.Net v2.x with proper JetStream publisher/consumer pattern for reliable message streaming in the DWS system.

## User Review Required

> [!IMPORTANT]
> **Breaking Changes**
> - Replacing `NATS.Client` package with `NATS.Net` (different API)
> - Adding new background consumer service that will process messages
> - Stream configuration will persist messages (configurable retention)

> [!WARNING]
> **Configuration Changes Required**
> - New JetStream-specific configuration in `appsettings.json`
> - Stream and consumer names must be configured
> - Existing NATS URL configuration will be preserved

---

## Proposed Changes

### Package Dependencies

#### [MODIFY] [Dws.Api.csproj](file:///d:/Works/DWS/dws-system/Dws.Api/Dws.Api.csproj)

**Changes:**
- Remove: `NATS.Client` v1.1.8 (legacy, limited JetStream support)
- Add: `NATS.Net` v2.4.0 (modern, full JetStream support)

**Rationale:** NATS.Net provides better async/await support, improved JetStream APIs, and active maintenance.

---

### NATS Services Layer

#### [NEW] [INatsPublisher.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/INatsPublisher.cs)

**Purpose:** Interface for publishing messages to JetStream

**Features:**
- Generic `PublishAsync<T>` method for any message type
- Subject-based routing
- Async/await pattern

#### [NEW] [NatsJetStreamService.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/NatsJetStreamService.cs)

**Purpose:** Manages JetStream stream and consumer configuration

**Responsibilities:**
- Initialize NATS connection on startup
- Create/update JetStream streams with retention policies
- Configure durable consumers
- Provide connection instance to other services

**Configuration:**
- Stream name: `DWS_STREAM`
- Subjects: `plc.>` (all PLC-related messages)
- Retention: Work queue (messages deleted after ack)
- Max messages: 10,000
- Max age: 24 hours

#### [NEW] [NatsPublisherService.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/NatsPublisherService.cs)

**Purpose:** Publishes messages to JetStream streams

**Features:**
- JSON serialization of messages
- Automatic subject routing
- Error handling and logging
- Async publishing with acknowledgment

#### [NEW] [NatsConsumerService.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Services/NatsConsumerService.cs)

**Purpose:** Background service that consumes messages from JetStream

**Features:**
- Durable consumer with automatic reconnection
- Message acknowledgment after processing
- Logs consumed messages (can be extended to process them)
- Graceful shutdown handling

**Consumer Configuration:**
- Durable name: `dws-consumer`
- Ack policy: Explicit (manual acknowledgment)
- Max deliver: 3 attempts
- Ack wait: 30 seconds

---

### Updated Components

#### [MODIFY] [SimulatedPlcReader.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Plc/SimulatedPlcReader.cs)

**Changes:**
- Remove direct NATS connection code (lines 55-65)
- Inject `INatsPublisher` via constructor
- Use `PublishAsync` method instead of manual serialization
- Simplified error handling

**Benefits:**
- Cleaner separation of concerns
- Testable (can mock publisher)
- No connection management in reader

#### [MODIFY] [Program.cs](file:///d:/Works/DWS/dws-system/Dws.Api/Program.cs)

**Changes:**
- Register `NatsJetStreamService` as singleton
- Register `INatsPublisher` → `NatsPublisherService`
- Register `NatsConsumerService` as hosted service
- Initialize JetStream on startup

**Service Lifecycle:**
1. `NatsJetStreamService` starts → creates stream
2. `NatsPublisherService` ready for publishing
3. `NatsConsumerService` starts consuming
4. `DwsWorker` publishes via `INatsPublisher`

---

### Configuration

#### [MODIFY] [appsettings.json](file:///d:/Works/DWS/dws-system/Dws.Api/appsettings.json)

**New JetStream Configuration:**
```json
"JetStream": {
  "Url": "nats://localhost:4222",
  "StreamName": "DWS_STREAM",
  "Subjects": ["plc.data", "plc.ack"],
  "ConsumerName": "dws-consumer",
  "MaxMessages": 10000,
  "MaxAge": "24h"
}
```

**Backward Compatibility:**
- Keep existing `UseNats` flag
- Keep existing `Nats:Subject` for subject name

---

### Docker Infrastructure

#### [VERIFY] [docker-compose.yml](file:///d:/Works/DWS/dws-system/Dws.Api/docker-compose.yml)

**Current Status:** ✅ Already configured correctly
- JetStream enabled with `-js` flag
- Monitoring port 8222 exposed
- Persistent volume for data

**No changes needed** - existing configuration is correct.

---

## Verification Plan

### Automated Tests

**1. Start Services**
```powershell
cd d:\Works\DWS\dws-system\Dws.Api
docker-compose up --build
```

**2. Verify Stream Creation**
```powershell
# Check NATS monitoring endpoint
curl http://localhost:8222/jsz
```

**3. Verify Message Publishing**
- Check application logs for "Published scan to JetStream"
- Verify no NATS connection errors

**4. Verify Message Consumption**
- Check application logs for "Consumed message from JetStream"
- Verify messages are being acknowledged

**5. Check Database Persistence**
```powershell
# Query scans endpoint
curl http://localhost:8080/scans
```

### Manual Verification

**1. NATS CLI Testing** (optional, requires NATS CLI)
```bash
# View stream info
nats stream info DWS_STREAM

# View consumer info
nats consumer info DWS_STREAM dws-consumer

# Monitor messages
nats stream view DWS_STREAM
```

**2. Test Message Flow**
- Verify PLC reader publishes messages
- Verify consumer processes messages
- Verify messages persist in database
- Test with multiple API replicas (scale to 2)

**3. Test Failure Scenarios**
- Stop NATS server → verify reconnection
- Stop consumer → verify message queuing
- Restart services → verify durable consumer resumes

### Success Criteria

- ✅ Stream `DWS_STREAM` created on startup
- ✅ Messages published from `SimulatedPlcReader`
- ✅ Messages consumed by `NatsConsumerService`
- ✅ No connection errors in logs
- ✅ Scans persisted to database
- ✅ Consumer survives service restarts
