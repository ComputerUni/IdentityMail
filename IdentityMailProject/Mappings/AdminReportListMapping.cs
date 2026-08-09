using AutoMapper;
using IdentityMailProject.DTOs.AdminDtos;
using IdentityMailProject.Entities;

namespace IdentityMailProject.Mappings
{
    public class AdminReportListMapping : Profile
    {
        public AdminReportListMapping()
        {
            CreateMap<Report, AdminReportListDto>()
                .ForMember(dest => dest.SenderName, opt => opt.Ignore())
                .ForMember(dest => dest.ReporterName, opt => opt.Ignore())
                .ForMember(dest => dest.MessageSubject, opt => opt.Ignore())
                .ForMember(dest => dest.MessageBody, opt => opt.Ignore());
        }
    }
}
