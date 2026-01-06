using AutoMapper;
using CustoLaser.Application.DTOs.Parameters.SystemParameters;
using CustoLaser.Domain.Enums;
using CustoLaser.Domain.Models;

public class SystemParameterProfile : Profile
{
    public SystemParameterProfile()
    {
        CreateMap<string, TipoValor>()
            .ConvertUsing(src => Enum.Parse<TipoValor>(src, true));

        CreateMap<TipoValor, string>()
            .ConvertUsing(src => src.ToString());

        CreateMap<ParameterSystem, SystemParameterDto>();

        CreateMap<CreateParametroSistemaDto, ParameterSystem>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CategoriaParametro, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.MapFrom(_ => true))
            .ForMember(d => d.DataAtualizacao, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateSystemParameterDto, ParameterSystem>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CategoriaParametro, o => o.Ignore())
            .ForMember(d => d.Chave, o => o.Ignore())
            .ForMember(d => d.Ativo, o => o.Ignore())
            .ForMember(d => d.DataAtualizacao, o => o.MapFrom(_ => DateTime.UtcNow));
    }
}



