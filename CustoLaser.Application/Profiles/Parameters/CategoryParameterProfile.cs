using AutoMapper;
using CustoLaser.Application.DTOs.Parameters.ParameterCategories;
using CustoLaser.Domain.Models;

public class CategoryParameterProfile : Profile
{
    public CategoryParameterProfile()
    {
        CreateMap<CategorieParameter, ParameterCategoryDto>(MemberList.Destination);

        CreateMap<CreateParameterCategoryDto, CategorieParameter>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.MapFrom(_ => true))
            .ForMember(d => d.Parametros, o => o.Ignore());

        CreateMap<UpdateParameterCategoryDto, CategorieParameter>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.Ignore())
            .ForMember(d => d.DataCadastro, o => o.Ignore())
            .ForMember(d => d.Parametros, o => o.Ignore());
    }
}



