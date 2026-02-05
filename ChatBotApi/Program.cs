using ChatBotApi.Configuration;
using ChatBotApi.Services;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Configure Agent settings from environment variables and appsettings
builder.Configuration.AddEnvironmentVariables();

builder.Services.Configure<AgentConfiguration>(options =>
{
    // Read from configuration first (appsettings.json), then override with environment variables if present
    var agentSection = builder.Configuration.GetSection("Agent");
    
    options.MockMode = builder.Configuration.GetValue<bool>("AGENT_MOCK_MODE", agentSection.GetValue<bool>("MockMode", true));
    options.MockResponseDelayMs = builder.Configuration.GetValue<int>("MOCK_RESPONSE_DELAY_MS", agentSection.GetValue<int>("MockResponseDelayMs", 500));
    options.AzureAIProjectEndpoint = builder.Configuration.GetValue<string>("AZURE_AI_PROJECT_ENDPOINT") ?? agentSection.GetValue<string>("AzureAIProjectEndpoint");
    options.AgentName = builder.Configuration.GetValue<string>("AGENT_NAME") ?? agentSection.GetValue<string>("AgentName");
    options.AzureAIModelId = builder.Configuration.GetValue<string>("AZURE_AI_MODEL_ID") ?? agentSection.GetValue<string>("AzureAIModelId");
});

// Register the appropriate agent service based on mock mode
var agentSection = builder.Configuration.GetSection("Agent");
var mockMode = builder.Configuration.GetValue<bool>("AGENT_MOCK_MODE", agentSection.GetValue<bool>("MockMode", true));
if (mockMode)
{
    builder.Services.AddScoped<IAgentService, MockAgentService>();
    builder.Logging.AddConsole();
    builder.Logging.AddDebug();
    Console.WriteLine("⚠️  Running in MOCK mode - using simulated agent responses");
}
else
{
    // Use singleton for Azure service to enable connection pooling and thread caching
    builder.Services.AddSingleton<IAgentService, AzureAgentService>();
    Console.WriteLine("✓ Running in AZURE mode - connecting to Azure AI Foundry");
}

// Add services to the container
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ChatBot API",
        Version = "v1",
        Description = "ASP.NET Core Web API for Azure AI Foundry Agent integration",
        Contact = new OpenApiContact
        {
            Name = "ChatBot API"
        }
    });

    // Include XML comments for better API documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Add CORS if needed
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ChatBot API v1");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Log the current mode
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("ChatBot API starting in {Mode} mode", mockMode ? "MOCK" : "AZURE");

app.Run();
