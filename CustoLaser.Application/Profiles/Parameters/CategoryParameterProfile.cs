using AutoMapper;
using CustoLaser.Application.DTOs.Parameters.ParameterCategories;
using CustoLaser.Domain.Models;

public class CategoryParameterProfile : Profile
{
    public CategoryParameterProfile()
    {
        CreateMap<CategoryParameter, ParameterCategoryDto>(MemberList.Destination);

        CreateMap<CreateParameterCategoryDto, CategoryParameter>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.MapFrom(_ => true))
            .ForMember(d => d.Parametros, o => o.Ignore());

        CreateMap<UpdateParameterCategoryDto, CategoryParameter>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.Ignore())
            .ForMember(d => d.DataCadastro, o => o.Ignore())
            .ForMember(d => d.Parametros, o => o.Ignore());
    }
}



