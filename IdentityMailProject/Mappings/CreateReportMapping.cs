using AutoMapper;
using IdentityMailProject.DTOs.ReportDtos;
using IdentityMailProject.Entities;

namespace IdentityMailProject.Mappings
{
    public class CreateReportMapping : Profile
    {
        public CreateReportMapping()
        {
            CreateMap<CreateReportDto, Report>();
        }
    }
}
