using Microsoft.AspNetCore.Mvc;
using SmsDeliverySystem.Core.Interfaces;
using SmsDeliverySystem.Core.Models;

namespace SmsDeliverySystem.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SmsDeliveryController : ControllerBase
    {
        private readonly IQueueService _queueService;
        private readonly IValidationService<SmsMessage> _validator;

        public SmsDeliveryController(IQueueService queueService, IValidationService<SmsMessage> validator)
        {
            _queueService = queueService;
            _validator = validator;
        }

        [HttpPost]
        public async Task<ActionResult> SendSms(SmsMessage smsMessage, CancellationToken cancellationToken)
        {
            var validation = _validator.Validate(smsMessage);
            if (!validation.IsValid)
                return BadRequest(validation.ErrorMessage);

            await _queueService.EnqueueAsync(smsMessage, cancellationToken);

            return Accepted(new { smsMessage.MessageId, Status = "Queued" });
        }
    }
}
