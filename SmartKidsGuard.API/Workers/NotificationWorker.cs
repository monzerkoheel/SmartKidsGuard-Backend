using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.Workers
{
    public class NotificationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationWorker(IServiceScopeFactory scopeFactory)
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
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                    var eventSpec = new BaseSpecification<ChildEvent>(e => e.IsProcessed == false);
                    eventSpec.Includes.Add(e => e.SafeZone);
                    eventSpec.Includes.Add(e => e.Child);
                    var events = await unitOfWork.Repository<ChildEvent>().ListAsync(eventSpec);

                    foreach (var ev in events)
                    {
                        // Anti-duplicate check
                        var notifSpec = new BaseSpecification<Notification>(n => n.EventId == ev.Id);
                        var existing = (await unitOfWork.Repository<Notification>().ListAsync(notifSpec)).FirstOrDefault();

                        if (existing != null)
                            continue;


                        var graceTime = ev.EventType switch
                        {
                            EventType.ExitZone => TimeSpan.FromMinutes(3),
                            EventType.BraceletRemoved => TimeSpan.FromMinutes(2),
                            _ => TimeSpan.Zero
                        };

                        if (DateTime.UtcNow - ev.CreatedAt < graceTime)
                            continue;


                        var reverseSpec = new BaseSpecification<ChildEvent>(e => e.ChildId == ev.ChildId && e.CreatedAt > ev.CreatedAt);

                        var laterEvents = await unitOfWork.Repository<ChildEvent>().ListAsync(reverseSpec);

                        if (ev.EventType == EventType.ExitZone && laterEvents.Any(e => e.EventType == EventType.EnterZone))
                        {
                            ev.IsProcessed = true;
                            unitOfWork.Repository<ChildEvent>().Update(ev);
                            continue;
                        }

                        
                        if (ev.EventType == EventType.BraceletRemoved && laterEvents.Any(e => e.EventType == EventType.BraceletWorn))
                        {
                            ev.IsProcessed = true;
                            unitOfWork.Repository<ChildEvent>().Update(ev);
                            continue;
                        }

                        if (ev.EventType == EventType.BraceletWorn)
                        {
                            var prevSpec = new BaseSpecification<ChildEvent>(e =>  e.ChildId == ev.ChildId && e.CreatedAt < ev.CreatedAt);

                            prevSpec.AddOrderByDes(e => e.CreatedAt);
                            prevSpec.ApllayPagination(0, 1);

                            var prevEvent = (await unitOfWork.Repository<ChildEvent>().ListAsync(prevSpec)).FirstOrDefault();

                            if (prevEvent != null && prevEvent.EventType == EventType.BraceletWorn)
                            {
                                ev.IsProcessed = true;
                                unitOfWork.Repository<ChildEvent>().Update(ev);
                                continue;
                            }
                        }

                        var lastNotifSpec = new BaseSpecification<Notification>(n =>n.ChildId == ev.ChildId);
                        lastNotifSpec.AddOrderByDes(n => n.CreatedAt);
                        lastNotifSpec.ApllayPagination(0, 1);
                        var lastNotif = (await unitOfWork.Repository<Notification>().ListAsync(lastNotifSpec)).FirstOrDefault();

                        if (lastNotif != null)
                        {
                            var lastNotifEvent = await unitOfWork.Repository<ChildEvent>().GetByIdAsync(lastNotif.EventId);

                            if (lastNotifEvent != null && ev.EventType == lastNotifEvent.EventType)
                            {
                                ev.IsProcessed = true;
                                unitOfWork.Repository<ChildEvent>().Update(ev);
                                continue;
                            }
                        }

                        // Build Notification
                        var notification = new Notification
                        {
                            Title = GetTitle(ev),
                            Details = GetDetails(ev),
                            Type = GetType(ev.EventType),
                            CreatedAt = DateTime.UtcNow,
                            ChildId = ev.ChildId,
                            EventId = ev.Id,
                            IsSend = false
                        };

                        await unitOfWork.Repository<Notification>().AddAsync(notification);

                        // Mark processed
                        ev.IsProcessed = true;
                        unitOfWork.Repository<ChildEvent>().Update(ev);
                    }

                    await unitOfWork.CompleteAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"A7eh");
                    Console.WriteLine("NotificationWorker Error: " + ex.Message);
                }

                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }

        #region Mapping

        private NotificationType GetType(EventType type)
        {
            return type switch
            {
                EventType.EnterZone => NotificationType.Info,
                EventType.ExitZone => NotificationType.Info,
                EventType.SignalRestored => NotificationType.Info,
                EventType.EnteredBus => NotificationType.Info,
                EventType.ExitedBus => NotificationType.Info,
                EventType.EnteredSchool => NotificationType.Info,
                EventType.ExitedSchool => NotificationType.Info,
                EventType.BraceletWorn => NotificationType.Info,
                EventType.AIAdvice => NotificationType.Info,

                EventType.UnknownLocation => NotificationType.Warning,
                EventType.StayedInUnknownLocation => NotificationType.Warning,
                EventType.AIWarning => NotificationType.Warning,

                EventType.ExtendedStayInUnknownLocation => NotificationType.Critical,
                EventType.SignalLost => NotificationType.Critical,
                EventType.BraceletRemoved => NotificationType.Critical,
                EventType.BatteryLow => NotificationType.Critical,

                _ => NotificationType.Info
            };
        }

        private string GetTitle(ChildEvent ev)
        {
            return ev.EventType switch
            {
                EventType.EnterZone => "Child Entered Safe Zone",
                EventType.ExitZone => "Child Left Safe Zone",
                EventType.SignalLost => "Signal Lost",
                EventType.SignalRestored => "Signal Restored",
                EventType.BatteryLow => "Battery Low",
                EventType.BraceletRemoved => "Bracelet Removed",
                _ => ev.EventType.ToString()
            };
        }

        private string GetDetails(ChildEvent ev)
        {
            return ev.EventType switch
            {
                // SafeZone
                EventType.EnterZone => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} entered {ev.SafeZone?.Name ?? "safe zone"}",
                EventType.ExitZone => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} left {ev.SafeZone?.Name ?? "safe zone"}",

                // Location حالات
                EventType.UnknownLocation => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} is in an unknown location",
                EventType.StayedInUnknownLocation => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} stayed too long in unknown location",
                EventType.ExtendedStayInUnknownLocation => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} stayed too long outside safe zones",

                // Signal
                EventType.SignalLost => $"No signal received from {(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} device",
                EventType.SignalRestored => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")}'s device signal is back to normal",

                // Battery
                EventType.BatteryLow => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")}'s device battery is below 20%",

                // Bracelet
                EventType.BraceletRemoved => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")}'s bracelet might be removed",
                EventType.BraceletWorn => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")}'s bracelet is worn again",

                // RFID - Bus
                EventType.EnteredBus => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} entered the bus",
                EventType.ExitedBus => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} exited the bus",

                // RFID - School
                EventType.EnteredSchool => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} entered the school",
                EventType.ExitedSchool => $"{(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")} exited the school",

                // AI
                EventType.AIAdvice => ev.Message ?? $"AI advice generated about {(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")}",
                EventType.AIWarning => ev.Message ?? $"AI warning generated about {(ev.Child?.FullName?.Split(" ").FirstOrDefault() ?? "Child")}",

                _ => "New event detected"
            };
        }

        #endregion
    }
}
