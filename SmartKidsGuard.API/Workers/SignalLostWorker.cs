using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Repository.UnitOfWork;

namespace SmartKidsGuard.API.Workers
{
    public class SignalLostWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public SignalLostWorker(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try { 
                    await using var scope = _scopeFactory.CreateAsyncScope();

                    var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                    var deviceSpec = new BaseSpecification<Device>(x => x.ChildId != null);
                    var devices = await _unitOfWork.Repository<Device>().ListAsync(deviceSpec);

                    foreach (var device in devices)
                    {
                        var childId = device.ChildId;
                        if (childId == null)
                            continue;

                        var locationSpec = new BaseSpecification<DeviceLocation>(x => x.DeviceId == device.Id);
                        locationSpec.ApllayPagination(0, 1);

                        locationSpec.AddOrderByDes(x => x.Timestamp);

                        var lastLocation = (await _unitOfWork.Repository<DeviceLocation>().ListAsync(locationSpec)).FirstOrDefault();

                        if (lastLocation == null)
                            continue;

                        var isLost = DateTime.UtcNow - lastLocation.Timestamp >= TimeSpan.FromMinutes(10);
                        var statusSpec = new BaseSpecification<ChildStatus>(x => x.ChildId == device.ChildId);
                        var childStatuses = (await _unitOfWork.Repository<ChildStatus>().ListAsync(statusSpec)).FirstOrDefault();

                        if (isLost && (childStatuses.SignalState is null || childStatuses.SignalState == SignalState.Normal))
                        {
                            var lostEvent = new ChildEvent
                            {
                                ChildId = childId.Value,
                                EventType = EventType.SignalLost,
                                CreatedAt = DateTime.UtcNow
                            };

                            await _unitOfWork.Repository<ChildEvent>().AddAsync(lostEvent);
                            childStatuses.SignalState = SignalState.Lost;
                            childStatuses.SignalStateTime = DateTime.UtcNow;
                            childStatuses.LocationState = null;
                            childStatuses.LocationStateTime = DateTime.UtcNow;
                            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
                        }

                        if (!isLost && childStatuses.SignalState is not null && childStatuses.SignalState == SignalState.Lost)
                        {
                            var restoredEvent = new ChildEvent
                            {
                                ChildId = childId.Value,
                                EventType = EventType.SignalRestored,
                                CreatedAt = DateTime.UtcNow
                            };

                            await _unitOfWork.Repository<ChildEvent>().AddAsync(restoredEvent);
                            childStatuses.SignalState = SignalState.Normal;
                            childStatuses.SignalStateTime = DateTime.UtcNow;
                            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
                        }
                    }

                    await _unitOfWork.CompleteAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"A7eh");
                    Console.WriteLine($"EventWorker Error: {ex.Message}");
                }
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
