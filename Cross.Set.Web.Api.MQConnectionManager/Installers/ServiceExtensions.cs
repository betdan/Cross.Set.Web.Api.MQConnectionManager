namespace Core.ACCT.Web.Api.MQConnectionManager.Installers
{
    using MassTransit;
    using System.Text.Json;
    using Prometheus.SystemMetrics;
    using Microsoft.OpenApi.Models;
    using API.CrossCutting.Metrics;
    using API.CrossCutting.Xml;
    using ScheduledableCreditCard.Application.Contracts.Services;
    using global::MQConnectionManager.Application.Services;
    using global::MQConnectionManager.MassTransit.Contracts;
    using global::MQConnectionManager.DataAccess.Contracts.Connections;
    using global::MQConnectionManager.DataAccess.Connections;
    using global::MQConnectionManager.DataAccess.Contracts.Executions;
    using global::MQConnectionManager.DataAccess.Executions;

    public static class ServiceExtensions
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            // Registro de servicios mediante inyección de dependencias
            services.AddTransient<MetricCollector>();
            services.AddSystemMetrics(); // Registro de recolector de métricas
            services.AddScoped<IMQConnectionManagerServices, MQConnectionManagerServices>();
            services.AddScoped<IMQConnectionManagerExecute, MQConnectionManagerExecute>();
            services.AddScoped<IMQConnectionManagerConnect, MQConnectionManagerConnect>();
        }

        public static void RegisterHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSystemMetrics(); // Registro de recolector de métricas

            services.AddHealthChecks().AddCheck<CustomHealthCheck>("OK");
        }

        public static void RegisterMassTransit(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<MQConnectionManagerConsumer>()
                    .Endpoint(e => e.Name = configuration["RabbitMqQueueName:MQConnectionManager"]!);

                x.UsingRabbitMq((context, configuracionRabbitMQ) =>
                {
                    configuracionRabbitMQ.ConfigureJsonSerializerOptions(_ => new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    configuracionRabbitMQ.UseRawJsonSerializer(RawSerializerOptions.AddTransportHeaders | RawSerializerOptions.CopyHeaders);

                    configuracionRabbitMQ.Host(new Uri(configuration["RabbitMq:Hostname"]!), h =>
                    {
                        h.Username(configuration["RabbitMq:UserName"]!);
                        h.Password(configuration["RabbitMq:Password"]!);
                    });

                    configuracionRabbitMQ.ConfigureEndpoints(context);
                });
            });
        }

        public static void RegisterSwagger(IServiceCollection services, IConfiguration configuration)
        {
            var xmlFile = "Cross.Set.Web.Api.MQConnectionManager.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            CreateXml.Xml(xmlPath);

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Cross.Set.Web.Api.MQConnectionManager",
                    Description = "API Rest - MQConnectionManager",
                    TermsOfService = new Uri(configuration["ExternalLinks:TermsOfService"]!),
                    Contact = new OpenApiContact
                    {
                        Name = "Contacto de soporte a integraciones",
                        Email = "crhelpdesk@davivienda.cr",
                        Url = new Uri(configuration["ExternalLinks:IntegrationSupport"]!),
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Usar bajo licencia",
                        Url = new Uri(configuration["ExternalLinks:License"]!),
                    }
                });
                c.IncludeXmlComments(xmlPath);

            });
        }
    }
}

