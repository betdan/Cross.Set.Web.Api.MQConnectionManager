using Prometheus;
using Serilog;
using Hangfire;
using Framework.Services.ExceptionHandlerMiddleware.Middlewares.v1;
using Framework.Services.HeaderValidatorMiddleware;
using API.CrossCutting.Config;
using API.CrossCutting.Crypto;
using Core.ACCT.Web.Api.MQConnectionManager.Installers;
using Hangfire.MemoryStorage;

var builder = WebApplication.CreateBuilder(args);
IConfiguration configuration = builder.Configuration;

var logger = new LoggerConfiguration()
        .ReadFrom.Configuration(configuration)
        .CreateLogger();

builder.Host.UseSerilog(logger);
builder.Services.AddSingleton<ICrypto, Crypto>();
builder.Services.AddControllers();

Log.Information("Application Starting Up.");
// Add services to the container.
builder.Services.Configure<AppConfiguration>(configuration.GetSection("ServicesConfig"));
builder.Services.RegisterServices();
builder.Services.RegisterMassTransit(configuration);
builder.Services.RegisterHealthChecks(configuration);

builder.Services.AddHangfire(config => config.UseMemoryStorage());
builder.Services.AddHangfireServer();

ServiceExtensions.RegisterSwagger(builder.Services, configuration);

var app = builder.Build();

app.UseHttpsRedirection();
HealthCheckConfig.AddRegistration(app);
SwaggerConfig.AddRegistration(app);
app.UseMetricServer();
app.UseHttpMetrics();
app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseMiddleware<RequestHeaderValidationMiddleware>();

app.UseRouting();

app.MapHealthChecks("/health");
app.MapControllers();

await app.RunAsync();
