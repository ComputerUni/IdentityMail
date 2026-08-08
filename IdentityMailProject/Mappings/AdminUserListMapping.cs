using AutoMapper;
using IdentityMailProject.DTOs.AdminDtos;
using IdentityMailProject.Entities;

namespace IdentityMailProject.Mappings
{
    public class AdminUserListMapping : Profile
    {
        public AdminUserListMapping()
        {
            CreateMap<AppUser, AdminUserListDto>().ForMember(dest => dest.IsLocked, opt => opt.MapFrom(src => src.LockoutEnd.HasValue && src.LockoutEnd > DateTimeOffset.Now));
        }
    }
}
