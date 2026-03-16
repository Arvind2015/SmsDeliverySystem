using Azure.Messaging.ServiceBus;
using SmsDeliverySystem.Core.Interfaces;
using SmsDeliverySystem.Core.Models;
using System.Text.Json;

namespace SmsDeliverySystem.Api.Services
{
    public class AzureServiceBusQueueService : IQueueService
    {
        private readonly ServiceBusSender _sender;

        public AzureServiceBusQueueService(ServiceBusSender sender)
        {
            _sender = sender;
        }

        public async Task EnqueueAsync(SmsMessage message, CancellationToken cancellationToken = default)
        {
            var json = JsonSerializer.Serialize(message);
            var serviceBusMessage = new ServiceBusMessage(json)
            {
                MessageId = message.MessageId.ToString(),
                ContentType = "application/json"
            };

            await _sender.SendMessageAsync(serviceBusMessage, cancellationToken);
        }
    }
}
