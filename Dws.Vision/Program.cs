using Dws.Core.Models;
using Dws.Core.Interfaces;
using Dws.Core.Services;
using Dws.Vision.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Core Services
builder.Services.AddLogging();
builder.Services.AddHttpClient();

// NATS Services
builder.Services.AddSingleton<NatsJetStreamService>();
builder.Services.AddSingleton<INatsPublisher, NatsPublisherService>();

// Vision Services
builder.Services.AddSingleton<ICameraService, SimulatedCameraService>();
builder.Services.AddSingleton<S3StorageService>();

// Background Worker
builder.Services.AddHostedService<VisionNatsConsumer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => "Dws.Vision is running");

app.Run();
