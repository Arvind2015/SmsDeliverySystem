using Azure.Messaging.ServiceBus;
using SmsDeliverySystem.Api.Services;
using SmsDeliverySystem.Core.Interfaces;
using SmsDeliverySystem.Core.Models;
using SmsDeliverySystem.Core.Services;

namespace SmsDeliverySystem.Api.IoC
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddSingleton<IConfigProvider, AppSettingsConfigProvider>();

            services.AddSingleton(sp =>
            {
                var config = sp.GetRequiredService<IConfigProvider>();
                return new ServiceBusClient(config.ServiceBusConnectionString);
            });

            services.AddSingleton(sp =>
            {
                var config = sp.GetRequiredService<IConfigProvider>();
                return sp.GetRequiredService<ServiceBusClient>().CreateSender(config.QueueName);
            });

            services.AddSingleton<IQueueService, AzureServiceBusQueueService>();
            services.AddSingleton<IValidationService<SmsMessage>, SmsMessageValidator>();

            return services;
        }
    }
}
