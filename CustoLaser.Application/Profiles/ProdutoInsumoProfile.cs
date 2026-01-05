using AutoMapper;
using CustoLaser.Application.DTOs.ProdutoInsumos;

public class ProdutoInsumoProfile : Profile
{
    public ProdutoInsumoProfile()
    {
        CreateMap<ProdutoInsumo, ProdutoInsumoDto>()
            .ForMember(dest => dest.ProdutoInsumoId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.InsumoNome, opt => opt.MapFrom(src => src.Insumo!.Nome))
            .ForMember(dest => dest.Unidade, opt => opt.MapFrom(src => src.Insumo!.Unidade.ToString()));
    }
}

