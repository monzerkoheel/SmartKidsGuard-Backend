using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Twilio.Types;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using SmartKidsGuard.Core.Contracts.ServicesContract;

namespace SmartKidsGuard.Service.Services
{
    public class TwilioSmsService : ITwilioSmsService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _fromPhoneNumber;

        public TwilioSmsService(IConfiguration configuration)
        {
            _accountSid = configuration["TwilioSettings:AccountSid"]!;
            _authToken = configuration["TwilioSettings:AuthToken"]!;
            _fromPhoneNumber = configuration["TwilioSettings:FromPhoneNumber"]!;

            TwilioClient.Init(_accountSid, _authToken);
        }

        public async Task SendAsync(string to, string otp)
        {
            var messageOptions = new CreateMessageOptions(
                new PhoneNumber(to));

            messageOptions.From = new PhoneNumber(_fromPhoneNumber);
            messageOptions.Body = $"Your OTP code is: {otp}";

            await MessageResource.CreateAsync(messageOptions);
        }
    }
}
