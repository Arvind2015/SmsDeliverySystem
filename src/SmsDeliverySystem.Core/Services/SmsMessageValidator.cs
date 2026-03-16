using System.Text.RegularExpressions;
using SmsDeliverySystem.Core.Interfaces;
using SmsDeliverySystem.Core.Models;

namespace SmsDeliverySystem.Core.Services
{
    public class SmsMessageValidator : IValidationService<SmsMessage>
    {
        private static readonly Regex E164Regex = new(@"^\+[1-9]\d{1,14}$", RegexOptions.Compiled);

        public ValidationResult Validate(SmsMessage message)
        {
            if (string.IsNullOrWhiteSpace(message.CallerAppId))
                return ValidationResult.Failure("CallerAppId is required");

            if (string.IsNullOrWhiteSpace(message.PhoneNumber))
                return ValidationResult.Failure("Phone number is required");

            if (!E164Regex.IsMatch(message.PhoneNumber))
                return ValidationResult.Failure("Phone number must be in E.164 format (e.g. +447123456789)");

            if (string.IsNullOrWhiteSpace(message.Body))
                return ValidationResult.Failure("Message body is required");

            if (message.Body.Length > 160)
                return ValidationResult.Failure("Message body must not exceed 160 characters");

            return ValidationResult.Success();
        }
    }
}
