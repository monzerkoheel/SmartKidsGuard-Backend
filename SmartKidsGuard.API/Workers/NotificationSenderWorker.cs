using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Identity;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.Workers
{
    public class NotificationSenderWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationSenderWorker(IServiceScopeFactory scopeFactory)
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
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Parent>>();

                    var yesterday = DateTime.UtcNow.AddDays(-1);
                    var spec = new BaseSpecification<SmartKidsGuard.Core.Models.Notification>(n => !n.IsSend && n.RetryCount < 3 && n.CreatedAt > yesterday);
                    spec.Includes.Add(n => n.Child);

                    var notifications = await unitOfWork.Repository<SmartKidsGuard.Core.Models.Notification>().ListAsync(spec);

                    foreach (var notif in notifications)
                    {
                        try
                        {
                            var relationSpec = new BaseSpecification<ParentChild>(pc => pc.ChildId == notif.ChildId);
                            var parents = await unitOfWork.Repository<ParentChild>().ListAsync(relationSpec);

                            foreach (var parentLink in parents)
                            {
                                var parent = await userManager.FindByIdAsync(parentLink.ParentId);

                                if (parent == null ||
                                    string.IsNullOrEmpty(parent.DeviceToken) ||
                                    !parent.IsNotificationsEnabled)
                                    continue;

                                try
                                {
                                    await FirebaseMessaging.DefaultInstance.SendAsync(new Message()
                                    {
                                        Token = parent.DeviceToken,

                                        Notification = new FirebaseAdmin.Messaging.Notification
                                        {
                                            Title = notif.Title,
                                            Body = notif.Details
                                        },

                                        Data = new Dictionary<string, string>
                                            {
                                                { "type", notif.Type.ToString() },
                                                { "childId", notif.ChildId.ToString() }
                                            }
                                    });
                                }
                                catch (FirebaseMessagingException ex)
                                {
                                    if (ex.MessagingErrorCode == MessagingErrorCode.Unregistered ||
                                        ex.MessagingErrorCode == MessagingErrorCode.InvalidArgument)
                                    {
                                        parent.DeviceToken = null;
                                        await userManager.UpdateAsync(parent);
                                    }

                                    throw;
                                }
                            }

                            notif.IsSend = true;
                        }
                        catch (Exception ex)
                        {
                            notif.RetryCount++;
                            Console.WriteLine($"Retry {notif.RetryCount} - Error: {ex.Message}");
                        }

                        unitOfWork.Repository<SmartKidsGuard.Core.Models.Notification>().Update(notif);
                    }

                    await unitOfWork.CompleteAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"A7eh");
                    Console.WriteLine($"Worker Error: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}