using SmsDeliverySystem.Core.Models;

namespace SmsDeliverySystem.Core.Interfaces
{
    public interface IQueueService
    {
        Task EnqueueAsync(SmsMessage message, CancellationToken cancellationToken = default);
    }
}
