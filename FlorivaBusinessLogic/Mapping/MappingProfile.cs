using AutoMapper;
using FlorivaBusinessLogic.DTO;
using FlorivaDataAccess.Models;

namespace FlorivaBusinessLogic.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Role, RoleDTO>();
            CreateMap<RoleCreateDTO, Role>();

            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.RoleIds, opt => opt.MapFrom(src => src.UserRoles.Select(x => x.RoleId)))
                .ForMember(dest => dest.RoleNames, opt => opt.MapFrom(src => src.UserRoles.Select(x => x.Role.RoleName)));
            CreateMap<UserCreateDTO, User>();
            CreateMap<RegisterDTO, UserCreateDTO>();
            CreateMap<UserUpdateDTO, User>();
            CreateMap<ProfileUpdateDTO, User>();

            CreateMap<Nursery, NurseryDTO>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.User.FullName));
            CreateMap<NurseryCreateDTO, Nursery>();
            CreateMap<NurseryUpdateDTO, Nursery>();

            CreateMap<GardeningService, GardeningServiceDTO>()
                .ForMember(dest => dest.NurseryName, opt => opt.MapFrom(src => src.Nursery.NurseryName));
            CreateMap<GardeningServiceCreateDTO, GardeningService>();
            CreateMap<GardeningServiceUpdateDTO, GardeningService>();

            CreateMap<ServiceBooking, ServiceBookingDTO>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.CustomerPhone, opt => opt.MapFrom(src => src.User.PhoneNumber))
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.GardeningService.ServiceName))
                .ForMember(dest => dest.NurseryId, opt => opt.MapFrom(src => src.GardeningService.NurseryId))
                .ForMember(dest => dest.NurseryName, opt => opt.MapFrom(src => src.GardeningService.Nursery.NurseryName));
            CreateMap<ServiceBookingCreateDTO, ServiceBooking>();
            CreateMap<ServiceBookingUpdateDTO, ServiceBooking>();
        }
    }
}