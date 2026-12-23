using SmartKidsGuard.Core.Contracts.Specifications.Device_Specifications;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface IDeviceService
    {
        Task<OperationResultModel> AddSingleDeviceAsync(Device device);
        Task<OperationResultModel> AddMultiDeviceAsync(List<Device> devices);
        Task<PaginationModel<Device>> GetDevicesAsync(DeviceSpecParams deviceSpec);
        Task<Device?> GetDeviceAsync(int deviceId);
        Task<OperationResultModel?> UpdateStatusAsync(int deviceId, DeviceState status);
        Task<IReadOnlyList<Device>?> SchoolPairAsync(int schoolId, int count);
        Task<OperationResultModel?> UnpairFromSchoolAsync(int deviceId);
        Task<OperationResultModel?> DeleteAsync(int deviceId);
        Task<OperationResultModel> UnpairChildAsync(int deviceId);

        Task SaveFileAsync(string FileName, string FilePath,int SchoolId);
        Task<IReadOnlyList<SchoolDevicesFile>> GetAllFilesAsync();
    }
}
