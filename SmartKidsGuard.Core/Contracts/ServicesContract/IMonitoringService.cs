using SmartKidsGuard.Core.Helper_Model.Monitoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface IMonitoringService
    {
        Task<IReadOnlyList<ChildMonitoringModel>> GetChildrenStatusAsync();

        Task<IReadOnlyList<ChildMonitoringModel>> GetCriticalAlertsAsync();

        Task<IReadOnlyList<ChildMonitoringModel>> GetWarningsAsync();

        Task<IReadOnlyList<DeviceMonitoringModel>> GetDevicesStatusAsync();

        Task<IReadOnlyList<LocationMonitoringModel>> GetLastLocationsAsync();
        Task<LastChildLocationMonitoringModel> GetLastChildLocationAsync(string studentId);
    }
}
