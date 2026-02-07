# DWS System Data Flow & Architecture

This document explains the real-time data flow of the DWS (Dimensioning, Weighing, Scanning) system, from the physical PLC to the user display, incorporating NATS JetStream and PostgreSQL.

## 🔄 End-to-End Workflow

The system is designed to handle high-throughput real-time data reliably. Here is the step-by-step flow:

1.  **PLC Trigger (Input)**
    *   The `DwsWorker` background service runs a continuous loop.
    *   It calls the `IPlcReader.Read()` method.
    *   **Logic**: Connects to the Siemens S7-1200 PLC via IP (or uses the Simulator).

2.  **Real-Time Broadcasting (NATS JetStream)**
    *   Immediately after reading valid data, the `IPlcReader` **publishes** the scan data to the NATS JetStream server.
    *   **Subject**: `plc.data`
    *   **Purpose**: This "fire-and-forget" mechanism ensures real-time dashboards or other microservices get the data instantly without waiting for database locks.

3.  **Data Persistence (PostgreSQL)**
    *   The `IPlcReader` returns the scan object to the `DwsWorker`.
    *   The `DwsWorker` calls `DwsRepository.SaveAsync()`.
    *   **Purpose**: The data is securely stored in the `dws_scans` database table for historical records and audit trails.

4.  **Consumption (Background Processing)**
    *   The `NatsConsumerService` is running independently in the background.
    *   It listens to the NATS stream (`DWS_STREAM`).
    *   **Action**: It receives the message broadcast in Step 2, ensuring the message was delivered. In a full production system, this service would trigger downstream actions (e.g., shipping label generation, sorting machine logic).

5.  **Visualization (User Display)**
    *   A user or frontend application requests the API endpoint: `GET /scans`.
    *   The API calls `DwsRepository.GetAllAsync()`.
    *   The repository queries PostgreSQL.
    *   **Output**: The system displays the list of scans in JSON format (or UI).

---

## 📊 Visual Flow Diagram

```mermaid
sequenceDiagram
    participant PLC as Physical PLC
    participant Worker as DwsWorker (Background)
    participant Reader as PlcReader
    participant NATS as NATS JetStream
    participant DB as PostgreSQL
    participant Consumer as NatsConsumerService
    participant API as GET /scans Endpoint
    participant User as User/Dashboard

    Note over Worker: 1. Polling Cycle
    Worker->>Reader: Read()
    Reader->>PLC: Get Data Blocks
    PLC-->>Reader: {ScanId: 101, W: 5kg...}
    
    par Real-Time Path
        Reader->>NATS: 2. Publish "plc.data"
        NATS-->>Consumer: 4. Push Message
        Consumer->>Consumer: Process/Log
    and Persistence Path
        Reader-->>Worker: Return Data
        Worker->>DB: 3. INSERT into dws_scans
    end

    Note over User: 5. Display
    User->>API: Request Data
    API->>DB: SELECT * FROM dws_scans
    DB-->>API: Return Records
    API-->>User: Show Data JSON
```

---

## 📸 How to Attach Images

To add real screenshots (like a photo of your DWS machine or a real-time graph) to this documentation:  

1.  **Place the Image**: Save your image file (e.g., `dws_machine.jpg`) in the `docs` or `images` folder of your project.
2.  **Markdown Syntax**: Use the standard markdown image syntax:

    ```markdown
    ![Description of Image](./images/dws_machine.jpg)
    ```

### Example:

To verify the system is working, you can check the logs which show the complete flow for a single scan:

```text
info: RealPlcReader[0]      -> Successfully read scan: 8
info: RealPlcReader[0]      -> Published scan 8 to JetStream subject 'plc.data'
info: NatsConsumerService[0]-> Consumed message from JetStream - ScanId: 8
```
