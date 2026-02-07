# Dws.Vision

Dws.Vision is a .NET 8 application for vision-related services, including camera simulation and S3 storage integration.

## Configuration

The application uses `appsettings.json` and `appsettings.Development.json` for configuration. Key sections include:

- **S3 Storage**: Configure your S3 credentials and bucket.
- **Camera Service**: Set up camera simulation or real camera parameters.
- **NATS Consumer**: Configure NATS server connection if used.

Example `appsettings.json` snippet:

```json
{
  "S3": {
    "AccessKey": "your-access-key",
    "SecretKey": "your-secret-key",
    "BucketName": "your-bucket-name",
    "Region": "your-region"
  },
  "Camera": {
    "Type": "Simulated", // or "Real"
    "Parameters": {
      // camera-specific parameters
    }
  },
  "Nats": {
    "Url": "nats://localhost:4222",
    "Subject": "vision.events"
  }
}
```

## Running the Application

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- (Optional) Docker

### Build and Run

#### Using .NET CLI

```sh
# Restore dependencies
 dotnet restore

# Build the project
 dotnet build

# Run the application
 dotnet run
```

#### Using Docker

```sh
# Build the Docker image
 docker build -t dws-vision .

# Run the container
 docker run -p 5000:5000 --env-file .env dws-vision
```

## Sample Usage

### Simulated Camera Service
The application can simulate camera input. Configure the `Camera` section in `appsettings.json` as shown above.

### S3 Storage Service
Ensure your S3 credentials and bucket are set in the configuration. The service will upload images or data to the specified S3 bucket.

### NATS Consumer
If using NATS, set the `Nats` section. The application will subscribe to the specified subject for vision events.

## Project Structure

- `Program.cs`: Application entry point
- `Services/`: Contains service implementations (Camera, S3, NATS)
- `appsettings.json`: Main configuration file
- `Dockerfile`: For containerization

## License

Specify your license here.
