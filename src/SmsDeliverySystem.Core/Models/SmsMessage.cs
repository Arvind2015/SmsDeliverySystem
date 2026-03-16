using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmsDeliverySystem.Core.Models
{
    public enum SmsStatus
    {
        Queued = 1,
        Sent = 2,
        Failed = 3
    }
    public class SmsMessage
    {
        public Guid MessageId { get; set; } = Guid.NewGuid();
        public string CallerAppId { get; set; } = string.Empty;     // which internal app sent this
        public string PhoneNumber { get; set; } = string.Empty;     // E.164 format: +447123456789
        public string Body { get; set; } = string.Empty;            // max 160 chars
        public SmsStatus Status { get; set; } = SmsStatus.Queued;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
