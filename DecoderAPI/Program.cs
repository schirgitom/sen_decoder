using FWGCentral;
using MessageBroker;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Prometheus;
using Serilog;
using Service;
using Service.Decoder;
using Service.MQTT;
using Utilities.Logging;
using Utils;
using Utils.Consul;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Host.UseSerilog();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Central FWG API",
        Version = "v1"
    });
});

builder.Services.AddHealthChecks();

builder.Services.AddSingleton<ISettings, DecoderSettings>();
builder.Services.AddSingleton<ISettingsHandler, ConsulSettingsHandler>();
builder.Services.AddSingleton<IDecoder, Decoder>();
builder.Services.AddSingleton<ICentralClient, CentralClient>();
builder.Services.AddSingleton<IMessageSender, MessageSender>();
builder.Services.AddSingleton<IMQTTClient, MQTTClient>();
//builder.Services.AddScoped<IAquariumLogger, AquariumLogger>();

builder.Services.AddScoped<IWrapper, Wrapper>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});




builder.Services.AddSwaggerGenNewtonsoftSupport();

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapMetrics();


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FWG Decoder API V1");
    // Optional: Legt den Startpfad fest, z.B. c.RoutePrefix = string.Empty; damit Swagger unter der Root-URL erreichbar ist.
});


// Configure the HTTP request pipeline.
using (var serviceScope = app.Services.CreateScope())
{
    var serviceProvider = serviceScope.ServiceProvider;

    ISettings Settings = serviceProvider.GetRequiredService<ISettings>();
    ISettingsHandler SettingsHandler = serviceProvider.GetRequiredService<ISettingsHandler>();
    await SettingsHandler.Load();
    // IAquariumLogger AquariumLogger = serviceProvider.GetRequiredService<IAquariumLogger>();


    DecoderLogger centralLogger = new DecoderLogger(Settings);
    await centralLogger.Init();
    
    IWrapper Wrapper = serviceProvider.GetRequiredService<IWrapper>();
    await Wrapper.Start();

}


app.UseAuthorization();

app.MapControllers();

app.UseCors("CorsPolicy");

app.Run();