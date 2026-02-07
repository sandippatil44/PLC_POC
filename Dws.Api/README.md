# Dws.Api

This project is part of the DWS System. It contains the API and related services for the DWS application.

## Project Structure
- **BackgroundTasks/**: Background worker services and leader election logic.
- **Models/**: Data models and database initialization scripts.
- **Plc/**: PLC reader interfaces and implementations.
- **Repository/**: Data access and repository logic.

## Configuration
- `appsettings.json` and `appsettings.Development.json` contain environment-specific settings.
- `Dockerfile` is provided for containerization.

## Getting Started
1. Restore dependencies:
   ```sh
   dotnet restore
   ```
2. Build the project:
   ```sh
   dotnet build
   ```
3. Run the API:
   ```sh
   dotnet run
   ```

## Testing
See `Testing Guide.md` for instructions on running and writing tests.

## Database
- Initialization scripts are in `Models/db/init.sql` and `Plc/db/init.sql`.

## License
Specify your license here.
