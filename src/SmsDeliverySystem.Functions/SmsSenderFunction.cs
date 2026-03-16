using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SmsDeliverySystem.Core.Interfaces;
using SmsDeliverySystem.Core.Models;

namespace SmsDeliverySystem.Functions
{
    public class SmsSenderFunction
    {
        private readonly ISmsProvider _smsProvider;
        private readonly ILogger<SmsSenderFunction> _logger;

        public SmsSenderFunction(ISmsProvider smsProvider, ILogger<SmsSenderFunction> logger)
        {
            _smsProvider = smsProvider;
            _logger = logger;
        }

        [Function(nameof(SmsSenderFunction))]
        public async Task Run(
            [ServiceBusTrigger("sms-messages", Connection = "ServiceBusConnection")] string messageBody,
            CancellationToken cancellationToken)
        {
            var smsMessage = JsonSerializer.Deserialize<SmsMessage>(messageBody);

            if (smsMessage == null)
            {
                _logger.LogError("Failed to deserialize message from queue");
                return;
            }

            _logger.LogInformation("Processing SMS {MessageId} for {CallerAppId}",
                smsMessage.MessageId, smsMessage.CallerAppId);

            await _smsProvider.SendAsync(smsMessage.PhoneNumber, smsMessage.Body, cancellationToken);

            _logger.LogInformation("SMS {MessageId} sent successfully", smsMessage.MessageId);
        }
    }
}
