using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Repository.UnitOfWork;

namespace SmartKidsGuard.API.Workers
{
    public class LocationAnalyzerWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public LocationAnalyzerWorker(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                

                    var dlSpec = new BaseSpecification<DeviceLocation>(dl => dl.IsProcessed == false);
                    var locations = await _unitOfWork.Repository<DeviceLocation>().ListAsync(dlSpec);
                    var devicesLocations = locations.GroupBy(l => l.DeviceId);

                    foreach (var deviceGroup in devicesLocations)
                    {
                        var deviceId = deviceGroup.Key;

                        var deviceLocations = deviceGroup.ToList();

                        var device = await _unitOfWork.Repository<Device>().GetByIdAsync(deviceId);

                        var childId = device.ChildId;
                        if (childId == null)
                        {
                            continue;
                        }  
                        var safeZoneSpec = new BaseSpecification<SafeZone>(sz => sz.ChildId == childId);
                        var childSafeZones = await _unitOfWork.Repository<SafeZone>().ListAsync(safeZoneSpec);

                        int? currentSafeZoneId = null;

                        foreach (var safeZone in childSafeZones)
                        {
                            int insideCount = 0;

                            foreach (var location in deviceLocations)
                            {
                                double R = 6371000;

                                double lat1 = (double)location.Latitude * Math.PI / 180;
                                double lat2 = (double)safeZone.CenterLatitude * Math.PI / 180;

                                double deltaLat = ((double)safeZone.CenterLatitude - (double)location.Latitude) * Math.PI / 180;
                                double deltaLon = ((double)safeZone.CenterLongitude - (double)location.Longitude) * Math.PI / 180;

                                double a =
                                    Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                                    Math.Cos(lat1) * Math.Cos(lat2) *
                                    Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

                                double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

                                double distance = R * c;

                                if (distance <= safeZone.Radius)
                                {
                                    insideCount++;
                                }
                            }

                            double percentage = (double)insideCount / deviceLocations.Count;

                            if (percentage >= 0.7)
                            {
                                currentSafeZoneId = safeZone.Id;
                                break;
                            }
                        }

                        var statusSpec = new BaseSpecification<ChildStatus>(x => x.ChildId == device.ChildId);
                        var childStatuses = (await _unitOfWork.Repository<ChildStatus>().ListAsync(statusSpec)).FirstOrDefault();

                        if (childStatuses == null)
                        {
                            childStatuses = new ChildStatus
                            {
                                ChildId = childId.Value
                            };

                            await _unitOfWork.Repository<ChildStatus>().AddAsync(childStatuses);
                        }

                        if (childStatuses != null && childStatuses.LocationState == LocationState.InsideSafeZone && childStatuses.SignalState == SignalState.Normal)
                        {

                            var lastSafeEnterSpec = new BaseSpecification<ChildEvent>(ce => ce.ChildId == childId && ce.EventType == EventType.EnterZone);
                            lastSafeEnterSpec.AddOrderByDes(e => e.CreatedAt);
                            var lastSafeEnter = (await _unitOfWork.Repository<ChildEvent>().ListAsync(lastSafeEnterSpec)).FirstOrDefault();

                            if (lastSafeEnter != null && lastSafeEnter.SafeZoneId == currentSafeZoneId) 
                            { 
                                foreach (var location in deviceLocations)
                                {
                                    location.IsProcessed = true;
                                    _unitOfWork.Repository<DeviceLocation>().Update(location);
                                }
                                await _unitOfWork.CompleteAsync();
                                continue;
                            }    
                        }

                        var signalCheck = (childStatuses.SignalState is null || childStatuses.SignalState == SignalState.Normal);

                        // EnterZone
                        if (currentSafeZoneId is not null && signalCheck && (childStatuses.LocationState is null || childStatuses.LocationState != LocationState.InsideSafeZone))
                        {
                            var enterEvent = new ChildEvent
                            {
                                ChildId = childId ?? 0,
                                EventType = EventType.EnterZone,
                                SafeZoneId = currentSafeZoneId,
                                CreatedAt = DateTime.UtcNow
                            };
                            await _unitOfWork.Repository<ChildEvent>().AddAsync(enterEvent);
                            childStatuses.LocationState = LocationState.InsideSafeZone;
                            childStatuses.LocationStateTime = DateTime.UtcNow;
                            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
                        }
                        // ExitZone
                        else if (currentSafeZoneId is null && signalCheck && childStatuses.LocationState == LocationState.InsideSafeZone)
                        {
                            var eventSpec = new BaseSpecification<ChildEvent>(x => x.ChildId == device.ChildId && x.EventType == EventType.EnterZone);
                            eventSpec.AddOrderByDes(e => e.CreatedAt);
                            var lastEnterSafeZoneEvent = (await _unitOfWork.Repository<ChildEvent>().ListAsync(eventSpec)).FirstOrDefault();
                            var exitEvent = new ChildEvent
                            {
                                ChildId = childId ?? 0,
                                EventType = EventType.ExitZone,
                                SafeZoneId = lastEnterSafeZoneEvent.SafeZoneId ?? null,
                                CreatedAt = DateTime.UtcNow
                            };

                            await _unitOfWork.Repository<ChildEvent>().AddAsync(exitEvent);
                            childStatuses.LocationState = LocationState.OutsideSafeZone;
                            childStatuses.LocationStateTime = DateTime.UtcNow;
                            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
                        }
                        // UnknownLocation
                        else if (currentSafeZoneId is null && signalCheck && childStatuses.LocationState == LocationState.OutsideSafeZone && childStatuses.LocationStateTime <= DateTime.UtcNow.AddHours(-1))
                        {
                            var unknownEvent = new ChildEvent
                            {
                                ChildId = childId ?? 0,
                                EventType = EventType.UnknownLocation,
                                SafeZoneId = null,
                                CreatedAt = DateTime.UtcNow
                            };

                            await _unitOfWork.Repository<ChildEvent>().AddAsync(unknownEvent);
                            childStatuses.LocationState = LocationState.Unknown;
                            childStatuses.LocationStateTime = DateTime.UtcNow;
                            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
                        }
                        // StayedInUnknownLocation
                        else if (currentSafeZoneId is null && signalCheck && childStatuses.LocationState == LocationState.Unknown && childStatuses.LocationStateTime <= DateTime.UtcNow.AddHours(-1))
                        {
                            var unknown2Event = new ChildEvent
                            {
                                ChildId = childId ?? 0,
                                EventType = EventType.StayedInUnknownLocation,
                                SafeZoneId = null,
                                CreatedAt = DateTime.UtcNow
                            };

                            await _unitOfWork.Repository<ChildEvent>().AddAsync(unknown2Event);
                            childStatuses.LocationState = LocationState.UnknownFromTowHours;
                            childStatuses.LocationStateTime = DateTime.UtcNow;
                            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
                        }
                        // ExtendedStayInUnknownLocation
                        else if (currentSafeZoneId is null && signalCheck && childStatuses.LocationState == LocationState.UnknownFromTowHours && childStatuses.LocationStateTime <= DateTime.UtcNow.AddHours(-4))
                        {
                            var unknown2Event = new ChildEvent
                            {
                                ChildId = childId ?? 0,
                                EventType = EventType.ExtendedStayInUnknownLocation,
                                SafeZoneId = null,
                                CreatedAt = DateTime.UtcNow
                            };

                            await _unitOfWork.Repository<ChildEvent>().AddAsync(unknown2Event);
                            childStatuses.LocationState = LocationState.UnknownFromSixHours;
                            childStatuses.LocationStateTime = DateTime.UtcNow;
                            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
                        }
                        
                        foreach (var location in deviceLocations)
                        {
                            location.IsProcessed = true;
                            _unitOfWork.Repository<DeviceLocation>().Update(location);
                        }

                        await _unitOfWork.CompleteAsync();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"A7eh");
                    Console.WriteLine($"EventWorker Error: {ex.Message}");
                }
                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);

            }
        }
    }
}
