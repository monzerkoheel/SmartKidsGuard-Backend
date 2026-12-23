using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Helper_Model.Monitoring;
using SmartKidsGuard.Core.Helper_Model.Monitoring.Sub_Models;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Service.Services
{
    public class MonitoringService : IMonitoringService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MonitoringService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<ChildMonitoringModel>> GetChildrenStatusAsync()
        {
            var statuses = await _unitOfWork.Repository<ChildStatus>()
                .ListAsync(new BaseSpecification<ChildStatus>());

            var result = new List<ChildMonitoringModel>();

            foreach (var status in statuses)
            {
                var child = await _unitOfWork.Repository<Child>().GetByIdAsync(status.ChildId);
                var deviceSpec = new BaseSpecification<Device>(d => d.ChildId == child.Id);
                var device = (await _unitOfWork.Repository<Device>().ListAsync(deviceSpec)).FirstOrDefault();
                var locationSpic = new BaseSpecification<DeviceLocation>(l => l.DeviceId == device.Id);
                locationSpic.AddOrderByDes(l => l.Timestamp);
                var lastLocation = (await _unitOfWork.Repository<DeviceLocation>().ListAsync(locationSpic)).FirstOrDefault();
                result.Add(new ChildMonitoringModel
                {
                    ChildId = status.ChildId,
                    FullName = child.FullName,
                    IsInSafeZone = (status.LocationState == LocationState.InsideSafeZone),
                    IsSignalLost = (status.SignalState == SignalState.Lost),
                    BatteryLevel = lastLocation.BatteryLevel ?? null
                });
            }

            return result;
        }

        public async Task<IReadOnlyList<ChildMonitoringModel>> GetCriticalAlertsAsync()
        {
            var statuses = await _unitOfWork.Repository<ChildStatus>()
                .ListAsync(new BaseSpecification<ChildStatus>(s => s.SignalState == SignalState.Lost));

            var result = new List<ChildMonitoringModel>();

            foreach (var status in statuses)
            {
                var child = await _unitOfWork.Repository<Child>().GetByIdAsync(status.ChildId);

                var deviceSpec = new BaseSpecification<Device>(d => d.ChildId == child.Id);
                var device = (await _unitOfWork.Repository<Device>().ListAsync(deviceSpec)).FirstOrDefault();
                var locationSpic = new BaseSpecification<DeviceLocation>(l => l.DeviceId == device.Id);
                locationSpic.AddOrderByDes(l => l.Timestamp);
                var lastLocation = (await _unitOfWork.Repository<DeviceLocation>().ListAsync(locationSpic)).FirstOrDefault();
                result.Add(new ChildMonitoringModel
                {
                    ChildId = status.ChildId,
                    FullName = child.FullName,
                    IsInSafeZone = (status.LocationState == LocationState.InsideSafeZone),
                    IsSignalLost = (status.SignalState == SignalState.Lost),
                    BatteryLevel = lastLocation.BatteryLevel ?? null
                });
            }

            return result;
        }

        public async Task<IReadOnlyList<ChildMonitoringModel>> GetWarningsAsync()
        {
            var statuses = await _unitOfWork.Repository<ChildStatus>()
                .ListAsync(new BaseSpecification<ChildStatus>(s => s.LocationState != LocationState.InsideSafeZone && s.SignalState != SignalState.Lost));

            var result = new List<ChildMonitoringModel>();

            foreach (var status in statuses)
            {
                var child = await _unitOfWork.Repository<Child>().GetByIdAsync(status.ChildId);

                var deviceSpec = new BaseSpecification<Device>(d => d.ChildId == child.Id);
                var device = (await _unitOfWork.Repository<Device>().ListAsync(deviceSpec)).FirstOrDefault();
                var locationSpic = new BaseSpecification<DeviceLocation>(l => l.DeviceId == device.Id);
                locationSpic.AddOrderByDes(l => l.Timestamp);
                var lastLocation = (await _unitOfWork.Repository<DeviceLocation>().ListAsync(locationSpic)).FirstOrDefault();
                result.Add(new ChildMonitoringModel
                {
                    ChildId = status.ChildId,
                    FullName = child.FullName,
                    IsInSafeZone = (status.LocationState == LocationState.InsideSafeZone),
                    IsSignalLost = (status.SignalState == SignalState.Lost),
                    BatteryLevel = lastLocation.BatteryLevel ?? null
                });
            }

            return result;
        }

        public async Task<IReadOnlyList<DeviceMonitoringModel>> GetDevicesStatusAsync()
        {
            var devices = await _unitOfWork.Repository<Device>()
                .ListAsync(new BaseSpecification<Device>());
            List <DeviceMonitoringModel> devicesStatus = new List < DeviceMonitoringModel >();
            foreach (var device in devices) 
            {
                var locationSpic = new BaseSpecification<DeviceLocation>(l => l.DeviceId == device.Id);
                locationSpic.AddOrderByDes(l => l.Timestamp);
                var lastLocation = (await _unitOfWork.Repository<DeviceLocation>().ListAsync(locationSpic)).FirstOrDefault();
                int? batteryLevel = null;
                if (lastLocation != null)
                    batteryLevel = lastLocation.BatteryLevel;
                devicesStatus.Add(new DeviceMonitoringModel {
                    DeviceIdentifier = device.DeviceIdentifier,
                    Status = device.Status.ToString(),
                    BatteryLevel = batteryLevel
                });
            }
            return devicesStatus;
        }

        public async Task<IReadOnlyList<LocationMonitoringModel>> GetLastLocationsAsync()
        {
            var locations = await _unitOfWork.Repository<DeviceLocation>()
                .ListAsync(new BaseSpecification<DeviceLocation>());

            var grouped = locations
                .GroupBy(l => l.DeviceId)
                .Select(g => g.OrderByDescending(x => x.Timestamp).First());

            var result = new List<LocationMonitoringModel>();

            foreach (var loc in grouped)
            {
                var device = await _unitOfWork.Repository<Device>().GetByIdAsync(loc.DeviceId);
                var child = await _unitOfWork.Repository<Child>().GetByIdAsync(device.ChildId.Value);

                result.Add(new LocationMonitoringModel
                {
                    ChildId = child.Id,
                    FullName = child.FullName,
                    Latitude = (double)loc.Latitude,
                    Longitude = (double)loc.Longitude,
                    Timestamp = loc.Timestamp
                });
            }

            return result;
        }

        public async Task<LastChildLocationMonitoringModel> GetLastChildLocationAsync(string studentId)
        {
            var childSpec = new BaseSpecification<Child>(c => c.StudentId == studentId);
            childSpec.AddInclude(c => c.School);
            childSpec.AddInclude(c => c.Device);
            childSpec.AddInclude(c => c.ChildStatus);
            var child = (await _unitOfWork.Repository<Child>().ListAsync(childSpec)).FirstOrDefault();
            if (child == null)
                throw new KeyNotFoundException("Child Not Found");
            var status = new ChildStatusMonitoringModel 
            {
                LocationState = child.ChildStatus.LocationState,
                LocationStateTime = child.ChildStatus.LocationStateTime,
                SignalState = child.ChildStatus.SignalState,
                SignalStateTime = child.ChildStatus.SignalStateTime,
                BraceletState = child.ChildStatus.BraceletState,
                BraceletStateTime = child.ChildStatus.BraceletStateTime,
            };


            var locationSpec = new BaseSpecification<DeviceLocation>(l => l.DeviceId == child.Device.Id);
            locationSpec.AddOrderByDes(l => l.Timestamp);
            var lastLocation = (await _unitOfWork.Repository<DeviceLocation>().ListAsync(locationSpec)).FirstOrDefault();
            if (lastLocation == null)
                throw new Exception("Device Didn't work");
            var location = new DeviceLocationMonitoringModel 
            {
                Latitude = lastLocation.Latitude,
                Longitude = lastLocation.Longitude,
                Timestamp = lastLocation.Timestamp,
                BatteryLevel = lastLocation.BatteryLevel,
                IsProcessed = lastLocation.IsProcessed,
            };


            var notificationSpec = new BaseSpecification<Notification>(n => n.ChildId == child.Id);
            notificationSpec.AddOrderByDes(n => n.CreatedAt);
            var lastNotification = (await _unitOfWork.Repository<Notification>().ListAsync(notificationSpec)).FirstOrDefault();
            if (lastNotification == null)
                throw new Exception("Child is New");
            var notification = new NotificationMonitoringModel
            {
                Title = lastNotification.Title,
                Type = lastNotification.Type,
                Details = lastNotification.Details,
                CreatedAt = lastNotification.CreatedAt,
                IsSend = lastNotification.IsSend,
                EventId = lastNotification.EventId,
            };


            return new LastChildLocationMonitoringModel
            {
                FullName = child.FullName,
                ChildId = child.Id,
                SchoolName = child.School.Name,
                DeviceId = child.Device.Id,
                ChildDeviceState = child.Device.Status,
                ChildStatus = status,
                LastLocation = location,
                LastNotification = notification
            };
        }
    }
}
