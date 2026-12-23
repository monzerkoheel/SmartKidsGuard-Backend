using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface ILocationService
    {
        Task<int> CheckDeviceInfoAsync(string deviceIdentifier);
        Task<DeviceLocation> SaveLocationAsync(DeviceLocation location);
        Task CheckBatteryLevelAsync(DeviceLocation location);
        Task<bool> HandleBraceletStatusAsync(string deviceIdentifier, bool IsWorn);
    }
}
