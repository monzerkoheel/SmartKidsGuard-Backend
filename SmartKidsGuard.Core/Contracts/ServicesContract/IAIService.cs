using SmartKidsGuard.Core.Helper_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface IAIService
    {
        Task<bool> ProcessAIResultAsync(AIResponseModel model);
    }
}
