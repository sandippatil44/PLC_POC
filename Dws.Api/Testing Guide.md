DWS System: Local Running & Testing Guide
This guide explains how to start the complete DWS System (PLC API + Vision Service) and verify the integration.

📋 Prerequisites
Docker & Docker Compose installed
.NET 8 SDK (for local development, optional if using Docker)
🚀 1. Start the System
All services should be started from the solution root directory to ensure the correct build context.

# Navigate to the root folder
cd d:\Works\DWS\dws-system
# Start the environment
docker-compose up -d --build
Services Started:
Service	Access URL	Description
Dws.Api	http://localhost:8080/swagger	Main PLC Controller API
MinIO Console	http://localhost:9001	S3 Storage UI (User: minio, Pass: minio123)
NATS	http://localhost:8222	NATS Monitoring Page
Postgres	localhost:5432	Database (User/Pass: dws/dws)
🧪 2. Verification Steps
Step A: Verify All Containers are Healthy
docker ps
Ensure all 5 containers (api, vision, nats, db, minio) are up.

Step B: Trigger a Scan (Simulated)
The Dws.Api service automatically simulates PLC scans every few seconds. You don't need to manually trigger them.

Step C: Check the Database for Captured Images
Wait about 10 seconds after startup, then run this command to see the results in the database:

docker exec dws-system-db-1 psql -U dws -d dws -c "SELECT scan_id, image_status, image_path FROM dws_scans ORDER BY scan_id DESC LIMIT 10;"
Expected Result: You should see records where image_status is Captured and image_path points to a MinIO URL like: http://minio:9000/dws-images/.../87_top.jpg.

Step D: View Logs for Event Flow
Monitor the interaction between services:

# View API logs (Processing arrival and capture events)
docker logs -f dws-system-api-1
# View Vision logs (Processing images and uploading to S3)
docker logs -f dws-system-vision-1
Step E: Test Error Handling (PLC Error)
To verify that hardware errors are correctly published to `shipment.error`:

1.  **Modify Configuration**: Open [Dws.Api/appsettings.json](file:///d:/Works/DWS/dws-system/Dws.Api/appsettings.json) and set `Mode` to `"REAL"` and `Ip` to an invalid address (e.g., `"1.1.1.1"`).
2.  **Restart API**: Run `docker-compose restart api`.
3.  **Monitor Logs**: Run `docker logs -f dws-system-api-1`.
4.  **Expected Result**: You should see:
    - Log entry: `Error reading from PLC`
    - Log entry: `Published PLC Error for Scan 0 to shipment.error: Connection refused` (or similar network error).

---

🛠️ Troubleshooting
Build Failures: Ensure you are running docker-compose from the root (d:\Works\DWS\dws-system), not from the Dws.Api folder.
MinIO Timeout: On first run, MinIO might take a few seconds to initialize its storage. The services are configured to retry, but if it fails, simply run docker-compose restart vision api.
Database Connection Error: The api service uses a 
wait-for-postgres.sh
 script to ensure DB is ready. If it hangs, check docker logs dws-system-db-1.
🧹 Cleanup
To stop and remove the environment:

docker-compose down -v
(The -v flag removes volumes, which resets the database and MinIO storage.)