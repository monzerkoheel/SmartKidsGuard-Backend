using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Service.Services
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CheckDeviceInfoAsync(string deviceIdentifier)
        {
            var spec = new BaseSpecification<Device>(d => d.DeviceIdentifier == deviceIdentifier);
            var device = (await _unitOfWork.Repository<Device>().ListAsync(spec)).FirstOrDefault();
            if (device == null) 
            {
                throw new KeyNotFoundException("Device not found");
            }
            if (device.Status != DeviceState.Active)
            {
                throw new InvalidOperationException("Invalid device");
            }
            if (device.ChildId == null)
            {
                throw new InvalidOperationException("Device is not linked to any child.");
            }
            return device.Id;
        }

        public async Task<DeviceLocation> SaveLocationAsync(DeviceLocation location)
        {
            var result = await _unitOfWork.Repository<DeviceLocation>().AddAsync(location);
            var check = await _unitOfWork.CompleteAsync();
            if (check == 0)
            {
                throw new Exception("Server Error");
            }
            return result;
        } 

        public async Task CheckBatteryLevelAsync(DeviceLocation location)
        {
            var device = await _unitOfWork.Repository<Device>().GetByIdAsync(location.DeviceId);
            var statuseSpec = new BaseSpecification<ChildStatus>(s => s.ChildId == device.ChildId);
            var childStatuse = (await _unitOfWork.Repository<ChildStatus>().ListAsync(statuseSpec)).FirstOrDefault();
            if (location.BatteryLevel <= 20 && childStatuse is not null && (childStatuse.BatteryState == null || childStatuse.BatteryState == BatteryState.Normal)) 
            {
                var newBatteryEvent = new ChildEvent
                {
                    ChildId = device.ChildId.Value,
                    CreatedAt = DateTime.UtcNow,
                    EventType = EventType.BatteryLow
                };
                await _unitOfWork.Repository<ChildEvent>().AddAsync(newBatteryEvent);
                childStatuse.BatteryState = BatteryState.Critical;
                childStatuse.BatteryStateTime = DateTime.UtcNow;
                _unitOfWork.Repository<ChildStatus>().Update(childStatuse);
            }
            else if (location.BatteryLevel > 20 && childStatuse is not null && (childStatuse.BatteryState == null || childStatuse.BatteryState == BatteryState.Critical))
            {
                childStatuse.BatteryState = BatteryState.Normal;
                childStatuse.BatteryStateTime = DateTime.UtcNow;
                _unitOfWork.Repository<ChildStatus>().Update(childStatuse);
            }
            await _unitOfWork.CompleteAsync();
        }

        public async Task<bool> HandleBraceletStatusAsync(string deviceIdentifier , bool IsWorn)
        {
            var deviceSpec = new BaseSpecification<Device>(d => d.DeviceIdentifier == deviceIdentifier);
            var device = (await _unitOfWork.Repository<Device>().ListAsync(deviceSpec)).FirstOrDefault();

            if (device == null || device.ChildId == null)
                throw new InvalidOperationException("Invalid device");

            var childId = device.ChildId.Value;

            var statusSpec = new BaseSpecification<ChildStatus>(s => s.ChildId == childId);
            var childStatus = (await _unitOfWork.Repository<ChildStatus>().ListAsync(statusSpec)).FirstOrDefault();

            if (childStatus == null)
            {
                childStatus = new ChildStatus
                {
                    ChildId = childId
                };

                await _unitOfWork.Repository<ChildStatus>().AddAsync(childStatus);
            }

            var newState = IsWorn ? BraceletState.Worn : BraceletState.Removed;

            // ❗ no duplicate events
            if (childStatus.BraceletState == newState)
                return false;

            var braceletEvent = new ChildEvent
            {
                ChildId = childId,
                EventType = IsWorn ? EventType.BraceletWorn : EventType.BraceletRemoved,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<ChildEvent>().AddAsync(braceletEvent);

            childStatus.BraceletState = newState;
            childStatus.BraceletStateTime = DateTime.UtcNow;

            _unitOfWork.Repository<ChildStatus>().Update(childStatus);

            var result = await _unitOfWork.CompleteAsync();

            return result > 0;
        }
    }
}
