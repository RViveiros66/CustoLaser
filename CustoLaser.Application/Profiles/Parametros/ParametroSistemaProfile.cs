using AutoMapper;
using CustoLaser.Application.DTOs.Parametros.ParametroSistema;
using CustoLaser.Domain.Enums;
using CustoLaser.Domain.Models;

public class ParametroSistemaProfile : Profile
{
    public ParametroSistemaProfile()
    {
        CreateMap<string, TipoValor>()
            .ConvertUsing(src => Enum.Parse<TipoValor>(src, true));

        CreateMap<TipoValor, string>()
            .ConvertUsing(src => src.ToString());

        CreateMap<ParametroSistema, ParametroSistemaDto>();

        CreateMap<CreateParametroSistemaDto, ParametroSistema>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CategoriaParametro, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.MapFrom(_ => true))
            .ForMember(d => d.DataAtualizacao, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateParametroSistemaDto, ParametroSistema>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CategoriaParametro, o => o.Ignore())
            .ForMember(d => d.Chave, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.Ignore())
            .ForMember(d => d.DataAtualizacao, o => o.MapFrom(_ => DateTime.UtcNow));
    }
}



