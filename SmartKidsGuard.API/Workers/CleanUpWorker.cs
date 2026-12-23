using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Helper_Model;
using SmartKidsGuard.Core.Models;
using System.Text.Json;

namespace SmartKidsGuard.API.Workers
{
    public class CleanUpWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public CleanUpWorker(IServiceScopeFactory scopeFactory)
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

                    var Locationtime = DateTime.UtcNow.AddDays(-7);
                    bool check = true;
                    while (check) 
                    {
                        var LocationsSpec = new BaseSpecification<DeviceLocation>(l => l.Timestamp < Locationtime);
                        LocationsSpec.ApllayPagination(0,1000);
                        var OutDatedLocations = await _unitOfWork.Repository<DeviceLocation>().ListAsync(LocationsSpec);
                        if (!OutDatedLocations.Any())
                        {
                            check = false;
                            break;
                        }
                        else
                        {
                            _unitOfWork.Repository<DeviceLocation>().DeleteRange(OutDatedLocations);
                            await _unitOfWork.CompleteAsync();
                        }
                    }
                    check = true;
                    await Task.Delay(200);
                    var EventAndNotificaionsTime = DateTime.UtcNow.AddMonths(-1);
                    while (check)
                    {
                        var EventSpec = new BaseSpecification<ChildEvent>(l => l.CreatedAt < EventAndNotificaionsTime);
                        EventSpec.ApllayPagination(0, 1000);
                        var OutDatedEvents = await _unitOfWork.Repository<ChildEvent>().ListAsync(EventSpec);
                        if (!OutDatedEvents.Any())
                        {
                            check = false;
                            break;
                        }
                        else
                        {
                            _unitOfWork.Repository<ChildEvent>().DeleteRange(OutDatedEvents);
                            await _unitOfWork.CompleteAsync();
                        }
                    }
                    check = true;
                    await Task.Delay(200);
                    while (check)
                    {
                        var NotificationsSpec = new BaseSpecification<Notification>(l => l.CreatedAt < EventAndNotificaionsTime);
                        NotificationsSpec.ApllayPagination(0, 1000);
                        var OutDatedNotifications = await _unitOfWork.Repository<Notification>().ListAsync(NotificationsSpec);
                        if (!OutDatedNotifications.Any())
                        {
                            check = false;
                            break;
                        }
                        else
                        {
                            _unitOfWork.Repository<Notification>().DeleteRange(OutDatedNotifications);
                            await _unitOfWork.CompleteAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"A7eh");
                    Console.WriteLine($"CleanUpWorker Error: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
}
