
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register NATS JetStream services
builder.Services.AddSingleton<Dws.Core.Services.NatsJetStreamService>();
builder.Services.AddSingleton<INatsPublisher, Dws.Core.Services.NatsPublisherService>();
builder.Services.AddHostedService<NatsConsumerService>();

// Choose PLC reader implementation based on config
var plcMode = builder.Configuration.GetSection("Plc:Mode").Value ?? "SIMULATOR";
if (plcMode.ToUpperInvariant() == "SIMULATOR")
{
    builder.Services.AddSingleton<IPlcReader, SimulatedPlcReader>();
}
else
{
    builder.Services.AddSingleton<IPlcReader, RealPlcReader>();
}
// Register health checks and logging for all modes
builder.Services.AddHealthChecks().AddCheck<PlcHealthCheck>("plc");
builder.Services.AddLogging();
builder.Services.AddSingleton<DwsRepository>();
builder.Services.AddSingleton<LeaderElection>();
builder.Services.AddHostedService<DwsWorker>();

var app = builder.Build();

// Initialize NATS JetStream using the app's service provider
var natsService = app.Services.GetRequiredService<Dws.Core.Services.NatsJetStreamService>();
await natsService.InitializeAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();


// API endpoint to display all DwsScan records
app.MapGet("/scans", async (DwsRepository repo) =>
{
    var scans = await repo.GetAllAsync();
    return Results.Ok(scans);
})
.WithName("GetAllScans")
.WithOpenApi();


// Health check endpoint
app.MapHealthChecks("/health");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
