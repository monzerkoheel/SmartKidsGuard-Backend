using Microsoft.EntityFrameworkCore;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.Specifications.Device_Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using SmartKidsGuard.Repository.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Twilio.Rest.Verify.V2;

namespace SmartKidsGuard.Service.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly AppDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;

        public DeviceService(AppDbContext dbcontext,IUnitOfWork unitOfWork)
        {
            _dbContext = dbcontext;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResultModel> AddMultiDeviceAsync(List<Device> devices)
        {
            var serials = devices.Select(d => d.SerialNumber).ToList();
            var identifiers = devices.Select(d => d.DeviceIdentifier).ToList();
            
            var existingSerials = await _dbContext.Devices
                .Where(d => serials.Contains(d.SerialNumber))
                .Select(d => d.SerialNumber)
                .ToListAsync();
            var existingIdentifiers = await _dbContext.Devices
                .Where(d => identifiers.Contains(d.DeviceIdentifier))
                .Select(d => d.DeviceIdentifier)
                .ToListAsync();

            var newDevices = new List<Device>();
            var usedSerials = new HashSet<string>();
            var usedIdentifiers = new HashSet<string>();

            foreach (var device in devices)
            {
                if (!usedSerials.Add(device.SerialNumber) ||
                    !usedIdentifiers.Add(device.DeviceIdentifier))
                    continue;
                if (existingSerials.Contains(device.SerialNumber) ||
                    existingIdentifiers.Contains(device.DeviceIdentifier))
                    continue;
                newDevices.Add(new Device
                {
                    SerialNumber = device.SerialNumber,
                    DeviceIdentifier = device.DeviceIdentifier,
                    Status = DeviceState.PendingActivation,
                    ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    SecurityKey = CreateSecurityKey()
                });
            }

            if (newDevices.Count > 0)
            {
                await _dbContext.Devices.AddRangeAsync(newDevices);
                await _dbContext.SaveChangesAsync();
            }

            return new OperationResultModel
            {
                IsSuccess = true,
                Message = $"{newDevices.Count} devices have been added successfully."
            };
        }

        public async Task<OperationResultModel> AddSingleDeviceAsync(Device device)
        {
            if (await _dbContext.Devices.AnyAsync(d => d.SerialNumber == device.SerialNumber))
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Device with this Serial Number already exists."
                };
            }
            if (await _dbContext.Devices.AnyAsync(d => d.DeviceIdentifier == device.DeviceIdentifier))
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Device with this Identifier already exists."
                };
            }
            var SK = CreateSecurityKey();
            var newDevice = new Device
            {
                SerialNumber = device.SerialNumber,
                DeviceIdentifier = device.DeviceIdentifier,
                Status = DeviceState.PendingActivation,
                ManufactureDate = DateOnly.FromDateTime(DateTime.UtcNow),
                SecurityKey = SK
            };
            await _dbContext.Devices.AddAsync(newDevice);
            var result = await _dbContext.SaveChangesAsync();
            if(result == 0)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Server error"
                };
            }
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Device has been added successfully."
            };
        }

        public async Task<PaginationModel<Device>> GetDevicesAsync(DeviceSpecParams deviceSpec)
        {
            var spec = new DeviceSpecification(deviceSpec);

            var countSpec = new DeviceSpecification(deviceSpec);
            countSpec.IsPaginationEnabled = false;

            var totalCount = await _unitOfWork.Repository<Device>().CountAsync(countSpec);

            var devices = await _unitOfWork.Repository<Device>().ListAsync(spec);

            var result = new PaginationModel<Device>
            (
                pageIndex: deviceSpec.PageIndex,
                pageSize: deviceSpec.PageSize,
                totalCount: totalCount,
                data: devices
            );

            return result;
        }

        public async Task<Device?> GetDeviceAsync(int deviceId)
        {
            var device = await _unitOfWork.Repository<Device>().GetByIdAsync(deviceId); 
            return device;
        }

        public async Task<OperationResultModel?> UpdateStatusAsync(int deviceId, DeviceState status)
        {
            var device = await _unitOfWork.Repository<Device>().GetByIdAsync(deviceId);
            if (device == null)
            {
                return null;
            }
            device.Status = status;
            _unitOfWork.Repository<Device>().Update(device);
            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
            {
                return new OperationResultModel { IsSuccess = false, Message = string.Empty};
            }
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Status updated successfully"
            };

        }

        public async Task<IReadOnlyList<Device>?> SchoolPairAsync(int schoolId, int count)
        {
            var spec = new BaseSpecification<Device>
            (
                d => d.Status == DeviceState.PendingActivation && d.SchoolId == null
            );

            spec.ApllayPagination(0, count);

            var devices = await _unitOfWork.Repository<Device>().ListAsync(spec);

            if (devices.Count < count)
            {
                return null;
            }

            var schoolDevices = new List<Device>();

            foreach (var device in devices)
            {
                device.SchoolId = schoolId;
                _unitOfWork.Repository<Device>().Update(device);

                schoolDevices.Add(new Device
                {
                    Id = device.Id,
                    SerialNumber = device.SerialNumber,
                    DeviceIdentifier = device.DeviceIdentifier
                });
            }

            var result = await _unitOfWork.CompleteAsync();
            if (result == 0) 
            {
                throw new Exception("Server Error");
            }
            return schoolDevices;
        }

        public async Task<OperationResultModel?> UnpairFromSchoolAsync(int deviceId)
        {
            var device = await _unitOfWork.Repository<Device>().GetByIdAsync(deviceId);

            if (device == null)
                return null;

            if (device.ChildId != null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Device must be unpaired from child first."
                };
            }

            device.SchoolId = null;

            _unitOfWork.Repository<Device>().Update(device);

            var result = await _unitOfWork.CompleteAsync();

            if (result == 0)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Server error"
                };
            }

            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Device successfully unpaired from school."
            };
        }

        public async Task<OperationResultModel?> DeleteAsync(int deviceId)
        {
            var device = await _unitOfWork.Repository<Device>().GetByIdAsync(deviceId);
            if (device == null)
            {
                return null;
            }
            if(device.ChildId is not null)
            {
                return new OperationResultModel { IsSuccess = false, Message = "You must Unpair device first" };
            }
            _unitOfWork.Repository<Device>().Delete(device);
            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
            {
                return new OperationResultModel { IsSuccess = false, Message = string.Empty };
            }
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Device has been deleted"
            };
        }

        public async Task<OperationResultModel> UnpairChildAsync(int deviceId)
        {

            var device = await _unitOfWork.Repository<Device>().GetByIdAsync(deviceId);
            if (device == null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Device not found"
                };
            }
            if (device.ChildId == null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Device is not linked to any child"
                };
            }
            var childId = device.ChildId.Value;
            device.ChildId = null;
            device.Status = DeviceState.PendingActivation;

            var spec = new BaseSpecification<ParentChild>(pc => pc.ChildId == childId);

            var relation = await _unitOfWork.Repository<ParentChild>().ListAsync(spec);

            foreach(var link in relation) 
            {
                _unitOfWork.Repository<ParentChild>().Delete(link);
            }

            

            var child = await _unitOfWork.Repository<Child>().GetByIdAsync(childId);
            if (child == null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Child not found"
                };
            }
            _unitOfWork.Repository<Child>().Delete(child);

            var result = await _unitOfWork.CompleteAsync();

            if (result == 0)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Server error"
                };
            }

            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Device unpaired successfully"
            };
        }

        #region Helper Methods
        private string CreateSecurityKey()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var data = new byte[16];

            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(data);

            var result = new char[16];
            for (int i = 0; i < 16; i++)
            {
                result[i] = chars[data[i] % chars.Length];
            }
            return new string(result);
        }

        public async Task SaveFileAsync(string FileName, string FilePath, int SchoolId)
        {
            var file = new SchoolDevicesFile
            {
                FileName = FileName,
                FilePath = FilePath,
                SchoolId = SchoolId,
            };

            await _unitOfWork.Repository<SchoolDevicesFile>().AddAsync(file);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IReadOnlyList<SchoolDevicesFile>> GetAllFilesAsync()
        {
            return await _unitOfWork.Repository<SchoolDevicesFile>().GetAllAsync();
        }
        #endregion
    }
}
