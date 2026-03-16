using Microsoft.Extensions.Logging;
using SmsDeliverySystem.Core.Interfaces;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Microsoft.Extensions.Configuration;

namespace SmsDeliverySystem.Functions.Services
{
    public class TwilioSmsProvider : ISmsProvider
    {
        private readonly ILogger<TwilioSmsProvider> _logger;
        private readonly string _fromNumber;

        public TwilioSmsProvider(IConfiguration configuration, ILogger<TwilioSmsProvider> logger)
        {
            _logger = logger;

            var accountSid = configuration["Twilio:AccountSid"]!;
            var authToken = configuration["Twilio:AuthToken"]!;
            _fromNumber = configuration["Twilio:FromNumber"]!;

            TwilioClient.Init(accountSid, authToken);
        }

        public async Task SendAsync(string phoneNumber, string messageBody, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Sending SMS to {PhoneNumber} via Twilio", phoneNumber);

            var message = await MessageResource.CreateAsync(
                to: new Twilio.Types.PhoneNumber(phoneNumber),
                from: new Twilio.Types.PhoneNumber(_fromNumber),
                body: messageBody
            );

            _logger.LogInformation("Twilio SMS sent. SID: {MessageSid}, Status: {Status}",
                message.Sid, message.Status);
        }
    }
}
