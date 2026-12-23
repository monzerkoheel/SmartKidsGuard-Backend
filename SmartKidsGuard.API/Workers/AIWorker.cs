using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Helper_Model;
using SmartKidsGuard.Core.Models;
using System.Text.Json;

namespace SmartKidsGuard.API.Workers
{
    public class AIWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AIWorker(IServiceScopeFactory scopeFactory, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();

                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                    var deviceSpec = new BaseSpecification<Device>(x => x.ChildId != null);
                    var devices = await unitOfWork.Repository<Device>().ListAsync(deviceSpec);

                    var endTime = DateTime.UtcNow;
                    var startTime = endTime.AddMinutes(-1);
                    foreach (var device in devices)
                    {
                        var childId = device.ChildId;
                        if (childId == null)
                            continue;
                        var locationSpec = new BaseSpecification<DeviceLocation>(x => x.DeviceId == device.Id && x.Timestamp >= startTime && x.Timestamp <= endTime);
                        var locationsPerMinute = await unitOfWork.Repository<DeviceLocation>().ListAsync(locationSpec);

                        if (!locationsPerMinute.Any() || locationsPerMinute.Count() < 2)
                            continue;
                       
                        var firstPoint = locationsPerMinute.OrderBy(l => l.Timestamp).FirstOrDefault();
                        var lastPoint = locationsPerMinute.OrderBy(l => l.Timestamp).LastOrDefault();

                        if (firstPoint == null || lastPoint == null || firstPoint == lastPoint || (lastPoint.Timestamp - firstPoint.Timestamp) < TimeSpan.FromSeconds(30))
                            continue;


                        var safeZoneSpec = new BaseSpecification<SafeZone>(sz => sz.ChildId == childId);
                        var childSafeZones = await unitOfWork.Repository<SafeZone>().ListAsync(safeZoneSpec);

                        var eventSpec = new BaseSpecification<ChildEvent>(e => e.ChildId == childId && e.CreatedAt >= startTime.AddSeconds(30) && e.CreatedAt <= endTime.AddSeconds(30));
                        var lastChildEvent = (await unitOfWork.Repository<ChildEvent>().ListAsync(eventSpec)).LastOrDefault();

                        SafeZone? childHome = null;
                        SafeZone? childSchool = null;
                        SafeZone? eventSafeZone = null;
                        foreach (var safeZone in childSafeZones)
                        {
                            if (safeZone.Id == lastChildEvent?.SafeZoneId) 
                                eventSafeZone = safeZone;
                            if (safeZone.Type == SafeZoneType.Home)
                                childHome = safeZone;
                            if (safeZone.Type == SafeZoneType.School)
                                childSchool = safeZone;
                        }

                        double distanceFromHome = -1;
                        double distanceFromSchool = -1;
                        
                        if (childHome is not null) 
                        {
                            const double R = 6371000; // Earth radius in meters

                            double dLat = ((double)(childHome.CenterLatitude - lastPoint.Latitude)) * (Math.PI / 180);
                            double dLon = ((double)(childHome.CenterLongitude - lastPoint.Longitude)) * (Math.PI / 180);

                            double a =
                                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                                Math.Cos(((double)lastPoint.Latitude) * (Math.PI / 180)) *
                                Math.Cos(((double)childHome.CenterLatitude) * (Math.PI / 180)) *
                                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

                            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

                            distanceFromHome = R * c;
                        }

                        if (childSchool is not null)
                        {
                            const double R = 6371000; // Earth radius in meters

                            double dLat = ((double)(childSchool.CenterLatitude - lastPoint.Latitude)) * (Math.PI / 180);
                            double dLon = ((double)(childSchool.CenterLongitude - lastPoint.Longitude)) * (Math.PI / 180);

                            double a =
                                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                                Math.Cos(((double)lastPoint.Latitude) * (Math.PI / 180)) *
                                Math.Cos(((double)childSchool.CenterLatitude) * (Math.PI / 180)) *
                                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

                            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

                            distanceFromSchool = R * c;
                        }

                        string text = string.Empty;
                        if (lastChildEvent is not null)
                        {
                            if (eventSafeZone is not null)
                            {
                                if (lastChildEvent.EventType == EventType.EnterZone)
                                    text = $"Child is Inside_Zone ({eventSafeZone.Name})";
                                else
                                    text = $"Child is Exit_Zone ({eventSafeZone.Name})";
                            }
                            else if (lastChildEvent.EventType == EventType.AIAdvice || lastChildEvent.EventType == EventType.AIWarning)
                            {
                                text = string.Empty;
                            }
                            else
                            {
                                text = $"Child is {lastChildEvent.EventType}";
                            }
                        }
                        else 
                        {
                            text = string.Empty;
                        }

                        var summary = new AISummaryModel
                        {
                            ChildId = childId.Value,
                            StartLocation = new AISummaryModel.LocationPoint
                            {
                                Latitude = firstPoint.Latitude,
                                Longitude = firstPoint.Longitude,
                                Timestamp = firstPoint.Timestamp
                            },
                            EndLocation = new AISummaryModel.LocationPoint
                            {
                                Latitude = lastPoint.Latitude,
                                Longitude = lastPoint.Longitude,
                                Timestamp = lastPoint.Timestamp
                            },
                            DistanceFromHome = distanceFromHome == -1 ? null : distanceFromHome,
                            DistanceFromSchool = distanceFromSchool == -1 ? null : distanceFromSchool,
                            NewEvent = text
                        };

                        var client = _httpClientFactory.CreateClient();
                        string url = _configuration["AISettings:Url"]!;

                        try 
                        { 
                            await client.PostAsJsonAsync(url, summary, stoppingToken); 
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Lesa Mdfnash El Ai Url Elsa7");
                            Console.WriteLine(JsonSerializer.Serialize(summary, new JsonSerializerOptions
                            {
                                WriteIndented = true
                            })); 
                            Console.WriteLine($"AIWorker Error: {ex.Message}");
                        }

                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"A7eh");
                    Console.WriteLine($"AIWorker Error: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
