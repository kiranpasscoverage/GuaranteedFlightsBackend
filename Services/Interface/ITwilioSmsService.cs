using Domain.DTO.Twilio;

namespace Services.Interface
{
    public interface ITwilioSmsService
    {
        /// <summary>
        /// Send SMS to users via Twilio channel.
        /// </summary>
        /// <param name="twilioSMSInputDTO"></param>
        /// <returns></returns>
        bool SmsSend(TwilioSMSInputDTO twilioSMSInputDTO);
    }
}
