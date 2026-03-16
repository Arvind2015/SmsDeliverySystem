using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmsDeliverySystem.Core.Interfaces;
using SmsDeliverySystem.Functions.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmsDeliverySystem.Functions.IoC
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddApplicationInsightsTelemetryWorkerService();
            services.ConfigureFunctionsApplicationInsights();

            services.AddSingleton<ISmsProvider>(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var providerName = configuration["SmsProvider"] ?? "Logging";

                var providerType = typeof(ISmsProvider).Assembly
                    .GetTypes()
                    .Concat(typeof(ServiceCollectionExtensions).Assembly.GetTypes())
                    .FirstOrDefault(t =>
                        typeof(ISmsProvider).IsAssignableFrom(t)
                        && !t.IsInterface
                        && t.Name.StartsWith(providerName, StringComparison.OrdinalIgnoreCase));

                providerType ??= typeof(LoggingSmsProvider);

                return (ISmsProvider)ActivatorUtilities.CreateInstance(sp, providerType);
            });

            return services;

        }
    }
}