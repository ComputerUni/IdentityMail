using AutoMapper;
using IdentityMailProject.DTOs.UserProfileDtos;
using IdentityMailProject.Entities;

namespace IdentityMailProject.Mappings
{
    public class UserProfileMapping : Profile
    {
        public UserProfileMapping()
        {
            CreateMap<AppUser, UserProfileDto>().ReverseMap();
        }
    }
}
