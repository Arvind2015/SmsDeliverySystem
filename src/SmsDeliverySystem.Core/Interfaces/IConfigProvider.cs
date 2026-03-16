namespace SmsDeliverySystem.Core.Interfaces
{
    public interface IConfigProvider
    {
        string ServiceBusConnectionString { get; }
        string QueueName { get; }
    }
}
