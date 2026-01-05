using AutoMapper;
using CustoLaser.Application.DTOs.Parametros.CategoriaParametro;
using CustoLaser.Domain.Models;

public class CategoriaParametroProfile : Profile
{
    public CategoriaParametroProfile()
    {
        CreateMap<CategoriaParametro, CategoriaParametroDto>(MemberList.Destination);

        CreateMap<CreateCategoriaParametroDto, CategoriaParametro>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.MapFrom(_ => true))
            .ForMember(d => d.Parametros, o => o.Ignore());

        CreateMap<UpdateCategoriaParametroDto, CategoriaParametro>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.Ignore())
            .ForMember(d => d.DataCadastro, o => o.Ignore())
            .ForMember(d => d.Parametros, o => o.Ignore());
    }
}



