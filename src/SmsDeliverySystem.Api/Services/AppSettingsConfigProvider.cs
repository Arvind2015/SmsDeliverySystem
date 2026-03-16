using SmsDeliverySystem.Core.Interfaces;

namespace SmsDeliverySystem.Api.Services
{
    public class AppSettingsConfigProvider : IConfigProvider
    {
        private readonly IConfiguration _configuration;

        public AppSettingsConfigProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string ServiceBusConnectionString => _configuration["ServiceBus:ConnectionString"]!;
        public string QueueName => _configuration["ServiceBus:QueueName"]!;
    }
}
