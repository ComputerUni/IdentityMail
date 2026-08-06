using AutoMapper;
using IdentityMailProject.DTOs.UserMessageDtos;
using IdentityMailProject.Entities;

namespace IdentityMailProject.Mappings
{
    public class DraftMailMapping : Profile
    {
        public DraftMailMapping()
        {
            CreateMap<UserMessage, DraftMailDto>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
