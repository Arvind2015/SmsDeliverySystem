namespace SmsDeliverySystem.Core.Interfaces
{
    public interface ISmsProvider
    {
        Task SendAsync(string phoneNumber, string messageBody, CancellationToken cancellationToken = default);
    }
}
