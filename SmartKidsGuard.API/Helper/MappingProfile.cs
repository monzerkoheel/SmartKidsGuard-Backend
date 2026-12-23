using AutoMapper;
using SmartKidsGuard.API.DTOs;
using SmartKidsGuard.API.DTOs.Child;
using SmartKidsGuard.API.DTOs.Device;
using SmartKidsGuard.API.DTOs.Parent;
using SmartKidsGuard.API.DTOs.RFID;
using SmartKidsGuard.API.DTOs.SafeZone;
using SmartKidsGuard.API.DTOs.School;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;

namespace SmartKidsGuard.API.Helper
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<Device, DeviceDto>();
            CreateMap<School, SchoolDto>().ReverseMap();
            CreateMap<CreateSchoolDto, School>().ReverseMap();
            CreateMap<School, SimpleSchoolDto>();
            CreateMap<SafeZoneDto, SafeZone>().ReverseMap();
            CreateMap<CreateSafeZoneDto, SafeZone>().ReverseMap();
            CreateMap<RFIDReader, RFIDReaderDto>().ReverseMap();
            CreateMap<RFIDEvent, RFIDEventDto>().ReverseMap();
            CreateMap<Notification, NotificationDto>().ReverseMap();
            CreateMap<ChildStatusDto, ChildStatus>().ReverseMap();
            CreateMap<Parent, ParentProfileDto>()
                    .ForMember(dest => dest.ImageUrl,
                        opt => opt.MapFrom((src, dest, destMember, context) =>
                        {
                            if (string.IsNullOrEmpty(src.ImageUrl))
                                return null;

                            var baseUrl = context.Items["BaseUrl"]?.ToString();
                            return $"{baseUrl}{src.ImageUrl}";
                        }));

            CreateMap<Child, ChildDto>()
                .ForMember(dest => dest.School, opt => opt.MapFrom(src => src.School.Name))
                .ForMember(dest => dest.ImageUrl,
                        opt => opt.MapFrom((src, dest, destMember, context) =>
                        {
                            if (string.IsNullOrEmpty(src.ImageUrl))
                                return null;

                            var baseUrl = context.Items["BaseUrl"]?.ToString();
                            return $"{baseUrl}{src.ImageUrl}";
                        }));
            CreateMap<PaginationModel<Child>, PaginationModel<ChildDto>>()
                .ForMember(dest => dest.Data, opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Mapper.Map<IReadOnlyList<ChildDto>>(src.Data)
                ));

            CreateMap<Child, FullChildInformationsDto>()
                    .ForMember(dest => dest.ChildId,
                        opt => opt.MapFrom(src => src.Id))

                    .ForMember(dest => dest.SchoolName,
                        opt => opt.MapFrom(src => src.School.Name))

                    .ForMember(dest => dest.SchoolAdministrationPhoneNumber,
                        opt => opt.MapFrom(src => src.School.SchoolAdministrationPhoneNumber))

                    .ForMember(dest => dest.SupervisorBusPhoneNumber,
                        opt => opt.MapFrom(src => src.School.SupervisorBusPhoneNumber))

                    .ForMember(dest => dest.SchoolSecurityPhoneNumber,
                        opt => opt.MapFrom(src => src.School.SchoolSecurityPhoneNumber))

                    // Image Full URL
                    .ForMember(dest => dest.ImageUrl,
                        opt => opt.MapFrom((src, dest, destMember, context) =>
                        {
                            if (string.IsNullOrEmpty(src.ImageUrl))
                                return null;

                            var baseUrl = context.Items["BaseUrl"]?.ToString();
                            return $"{baseUrl}{src.ImageUrl}";
                        }))

                    // ChildState Logic
                    .ForMember(dest => dest.ChildState,
                        opt => opt.MapFrom(src =>

                            // Offline أولاً (أعلى أولوية)
                            src.ChildStatus.SignalState == SignalState.Lost
                                ? ChildState.Offline

                            // Warning
                            : (
                                src.ChildStatus.LocationState == LocationState.Unknown ||
                                src.ChildStatus.LocationState == LocationState.UnknownFromTowHours ||
                                src.ChildStatus.LocationState == LocationState.UnknownFromSixHours ||

                                src.ChildStatus.BraceletState == BraceletState.Removed ||

                                src.ChildStatus.BatteryState == BatteryState.Critical
                              )
                                ? ChildState.Warning

                                // Default
                                : ChildState.Normal
                        ));
        }
    }
}
