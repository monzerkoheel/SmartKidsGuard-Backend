using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface ITwilioSmsService
    {
        Task SendAsync(string to, string otp);
    }
}
