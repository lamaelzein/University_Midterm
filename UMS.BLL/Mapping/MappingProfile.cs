using AutoMapper;
using UMS.BLL.Dto;
using UMS.DAL.Models;

namespace UMS.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentResponseDto>();

            CreateMap<Parent, ParentResponseDto>();

            CreateMap<StudentRequestDto, Student>()
                .ForMember(d => d.Id,
                    o => o.Ignore())
                .ForMember(d => d.Parent,
                    o => o.Ignore())
                .ForMember(d => d.TenantId,
                    o => o.Ignore())
                .ForMember(d => d.CreatedBy,
                    o => o.Ignore())
                .ForMember(d => d.CreationDate,
                    o => o.Ignore())
                .ForMember(d => d.ModifiedBy,
                    o => o.Ignore())
                .ForMember(d => d.ModificationDate,
                    o => o.Ignore());
        }
    }
}