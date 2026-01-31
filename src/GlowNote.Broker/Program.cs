using GlowNote.Broker;
using GlowNote.Broker.Models;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MQTTnet;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDefaultServiceProvider(config => config.ValidateOnBuild = true);
var configurationSection = builder.Configuration.GetSection("GlowNote");
builder.Services.Configure<GlowNoteConfiguration>(configurationSection);
var configuration = configurationSection.Get<GlowNoteConfiguration>()!;

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks()
	// Add a default liveness check to ensure app is responsive
	.AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddControllers();

var mqttFactory = new MqttClientFactory();

var mqttClient = mqttFactory.CreateMqttClient();
var mqttClientOptions = new MqttClientOptionsBuilder()
	.WithTcpServer(configuration.MqttBroker.Host, configuration.MqttBroker.Port)
	.WithCredentials(configuration.MqttBroker.Username, configuration.MqttBroker.Password)
	.WithClientId(configuration.MqttBroker.ClientId)
	.Build();

await mqttClient.ConnectAsync(mqttClientOptions, CancellationToken.None);

builder.Services.AddSingleton(mqttClient);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();
// app.UseExceptionHandler();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
