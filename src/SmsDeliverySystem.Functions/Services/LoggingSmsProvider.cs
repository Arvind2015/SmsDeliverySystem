using Microsoft.Extensions.Logging;
using SmsDeliverySystem.Core.Interfaces;

namespace SmsDeliverySystem.Functions.Services
{
    public class LoggingSmsProvider : ISmsProvider
    {
        private readonly ILogger<LoggingSmsProvider> _logger;

        public LoggingSmsProvider(ILogger<LoggingSmsProvider> logger)
        {
            _logger = logger;
        }

        public Task SendAsync(string phoneNumber, string messageBody, CancellationToken cancellationToken = default)
        {
            // Placeholder — replace with real provider (Twilio, MessageBird, etc.)
            _logger.LogInformation("SMS sent to {PhoneNumber}: {MessageBody}", phoneNumber, messageBody);
            return Task.CompletedTask;
        }
    }
}
