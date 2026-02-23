using Domain.DTO.Twilio;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Services.Interface;
using System.Text;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Services.Implementation
{
    public class TwilioSmsService : ITwilioSmsService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<TwilioSmsService> _logger;
        
        public TwilioSmsService(IConfiguration config, ILogger<TwilioSmsService> logger)
        {
            _config = config;
            _logger = logger;   
        }

        /// <summary>
        /// Send SMS to users via Twilio channel.
        /// </summary>
        /// <param name="twilioSMSInputDTO"></param>
        /// <returns></returns>
        public bool SmsSend(TwilioSMSInputDTO twilioSMSInputDTO)
        {
            try
            {
                var accountSid = _config["TwilioSms:AccountSid"];
                var authToken = _config["TwilioSms:AuthToken"];
                TwilioClient.Init(accountSid, authToken);

                var messageOptions = new CreateMessageOptions(
                    new PhoneNumber(_config["TwilioSms:RegisterdNo"]))
                {
                    From = new PhoneNumber(_config["TwilioSms:TwilioNo"])
                };

                var msgBody = new StringBuilder();

                msgBody.AppendFormat("This is a confirmation message regarding your flight booking. We're pleased to inform you that your booking for flight {0}{1} from {2} to {3} on {4} has been successfully confirmed.",
                    twilioSMSInputDTO.FlightNumber,
                    twilioSMSInputDTO.OriginCity,
                    twilioSMSInputDTO.DestinationCity,
                    twilioSMSInputDTO.TravelDate,
                    Environment.NewLine);
                msgBody.AppendFormat("Please make sure to arrive at the airport at least two hours prior to departure for smooth check-in procedures.{0}",
                    Environment.NewLine);
                msgBody.AppendFormat("If you have any further queries or require assistance, feel free to reach out to us.{0}",
                    Environment.NewLine);
                msgBody.AppendFormat("Thank you for choosing {0}. We look forward to serving you on board.{1}",
                    twilioSMSInputDTO.AirlineName,
                    Environment.NewLine);
                msgBody.AppendFormat("Safe travels!{0}",
                    Environment.NewLine);
                msgBody.AppendFormat("Best regards,{0}",
                    Environment.NewLine);
                msgBody.AppendFormat("Passcovrage,{0}",
                    Environment.NewLine);
                messageOptions.Body = new String(msgBody.ToString());

                var message = MessageResource.Create(messageOptions);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There is an error encountered in the TwilioSmsService while executing the SmsSend function.");
                return false;            
            }
        }
    }
}
