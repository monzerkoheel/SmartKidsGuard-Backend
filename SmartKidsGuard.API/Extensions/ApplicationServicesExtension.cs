using Microsoft.AspNetCore.Identity;
using SmartKidsGuard.API.Helper;
using SmartKidsGuard.API.Workers;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Repository.Data;
using SmartKidsGuard.Repository.UnitOfWork;
using SmartKidsGuard.Service.Services;
using System.Text.Json.Serialization;

namespace SmartKidsGuard.API.Extensions
{
    public static class ApplicationServicesExtension
    {
        public static IServiceCollection AddApplicationSevices(this IServiceCollection services) 
        {
            services.AddIdentity<Parent, IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
            services.AddScoped(typeof(ITwilioSmsService), typeof(TwilioSmsService));
            services.AddScoped(typeof(IAuthService), typeof(AuthService));
            services.AddScoped(typeof(IParentService), typeof(ParentService));
            services.AddScoped(typeof(IDeviceService), typeof(DeviceService));
            services.AddScoped(typeof(ISchoolService), typeof(SchoolService));
            services.AddScoped(typeof(IChildService), typeof(ChildService));
            services.AddScoped(typeof(ISafeZoneService), typeof(SafeZoneService));
            services.AddScoped(typeof(ILocationService), typeof(LocationService));
            services.AddScoped(typeof(IRFIDService), typeof(RFIDService));
            services.AddScoped(typeof(IAIService), typeof(AIService));
            services.AddScoped(typeof(IMonitoringService), typeof(MonitoringService));

            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddAutoMapper(typeof(MappingProfile));

            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters
                    .Add(new JsonStringEnumConverter());
            });

            services.AddSignalR();
            services.AddHostedService<LocationAnalyzerWorker>();
            services.AddHostedService<SignalLostWorker>();
            services.AddHostedService<AIWorker>();
            services.AddHttpClient();
            services.AddHostedService<NotificationWorker>();
            services.AddHostedService<NotificationSenderWorker>();
            services.AddHostedService<CleanUpWorker>();
            return services;
        }
    }
}
