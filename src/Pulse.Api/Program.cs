using System.Text.Json.Serialization;
using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Pulse.AI.Services;
using Pulse.Api.Hubs;
using Pulse.Api.Services;
using Pulse.Core.Interfaces;
using Pulse.Core.Models;
using Pulse.Infrastructure.Connectors;
using Pulse.Infrastructure.Data;
using Pulse.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<PulseDbContext>(options =>
{
    var storageProvider = builder.Configuration["StorageProvider"];
    var useInMemory = string.Equals(storageProvider, "InMemory", StringComparison.OrdinalIgnoreCase)
        || (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(storageProvider));

    if (useInMemory)
    {
        options.UseInMemoryDatabase("PulseDev");
    }
    else
    {
        options.UseSqlite(builder.Configuration.GetConnectionString("Default"));
    }
});
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IAppStateRepository, AppStateRepository>();
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.Configure<UserProfile>(builder.Configuration.GetSection("UserProfile"));
builder.Services.AddScoped<IMessageAnalyzer>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    return new MessageAnalyzer(
        configuration["OpenAI:ApiKey"] ?? string.Empty,
        configuration["OpenAI:Model"],
        serviceProvider.GetRequiredService<ILogger<MessageAnalyzer>>());
});
builder.Services.AddSingleton(Channel.CreateBounded<RawMessage>(
    new BoundedChannelOptions(500)
    {
        FullMode = BoundedChannelFullMode.Wait,
        SingleReader = true,
        SingleWriter = false
    }));
builder.Services.AddSingleton(Channel.CreateUnbounded<Guid>(
    new UnboundedChannelOptions
    {
        SingleReader = false,
        SingleWriter = true
    }));
builder.Services.AddHttpClient();
builder.Services.AddSingleton<GmailConnector>();
builder.Services.AddSingleton<SlackConnector>();
builder.Services.AddSingleton<IConnectorService>(serviceProvider => serviceProvider.GetRequiredService<GmailConnector>());
builder.Services.AddSingleton<IConnectorService>(serviceProvider => serviceProvider.GetRequiredService<SlackConnector>());
builder.Services.AddHostedService(serviceProvider => serviceProvider.GetRequiredService<GmailConnector>());
builder.Services.AddHostedService(serviceProvider => serviceProvider.GetRequiredService<SlackConnector>());
builder.Services.AddHostedService<MessageProcessingService>();
builder.Services.AddSignalR();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ViteDevServer", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    if (app.Configuration.GetValue<bool>("SeedDatabase"))
    {
        using var scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().SeedAsync();
    }
}

app.UseCors("ViteDevServer");
app.MapControllers();
app.MapHub<PulseHub>("/hubs/pulse");

app.Run();
