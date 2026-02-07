# DWS PLC Platform with NATS

A distributed microservices system for reading data from Siemens PLCs and processing scan events using NATS messaging and PostgreSQL persistence.

## Project Type

**Microservices Architecture** - This is a collection of independent microservices that communicate asynchronously through NATS message broker.

## Project Overview

This project consists of two main microservices that work together to collect and process PLC data:
- **PLC Adapter**: Reads data from Siemens PLCs and publishes events to NATS
- **Scan Processor**: Consumes PLC events from NATS and stores them in PostgreSQL

## Architecture

### Components

1. **plc-adapter**: 
   - Reads scan events from Siemens PLCs or simulated sources
   - Publishes events to NATS message broker
   - Supports both real SiemensPlcReader and SimulatedPlcReader

2. **scan-processor**:
   - Consumes scan events from NATS topics
   - Persists data to PostgreSQL database
   - Handles event processing and storage

3. **Database**:
   - PostgreSQL database initialized with `db/init.sql`
   - Stores processed scan events

4. **Message Broker**:
   - NATS server for event messaging between services

## Prerequisites

- Docker & Docker Compose
- .NET 6+ SDK (for local development)
- PostgreSQL (if running without Docker)
- NATS server (if running without Docker)

## Quick Start

### Using Docker Compose

1. Build and start all services:
   ```bash
   docker-compose up --build
   ```

2. Services will be available at:
   - NATS: `nats://localhost:4222`
   - PostgreSQL: `localhost:5432`

### Local Development

1. Start NATS:
   ```bash
   nats-server
   ```

2. Start PostgreSQL and initialize database:
   ```bash
   psql -U postgres -f db/init.sql
   ```

3. Run PLC Adapter:
   ```bash
   cd plc-adapter
   dotnet run
   ```

4. Run Scan Processor:
   ```bash
   cd scan-processor
   dotnet run
   ```

## Configuration

Update connection strings and settings in `Program.cs` files for each service:
- NATS server URL
- PostgreSQL connection string
- PLC reader type (Siemens or Simulated)

## Models

### ScanEvent
Represents a scan event from the PLC:
- Event data and metadata
- Timestamp information
- Used by both adapter and processor services

## Development

### Building Individual Services

```bash
# Build PLC Adapter
cd plc-adapter
dotnet build

# Build Scan Processor
cd scan-processor
dotnet build
```

### Running Tests

```bash
dotnet test
```

## Troubleshooting

- Ensure NATS is running and accessible on the configured port
- Verify PostgreSQL connection string and database initialization
- Check PLC reader configuration for proper address and credentials
- Review service logs for detailed error messages

## License

[Add license information]

## Contact

[Add contact information]
