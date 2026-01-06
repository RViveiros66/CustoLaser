using AutoMapper;
using CustoLaser.Application.DTOs.ProductSupplies;

public class ProductSupplyProfile : Profile
{
    public ProductSupplyProfile()
    {
        CreateMap<ProductSupply, ProductSupplyDto>()
            .ForMember(dest => dest.ProductSupplyId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.InsumoNome, opt => opt.MapFrom(src => src.Insumo!.Nome))
            .ForMember(dest => dest.Unidade, opt => opt.MapFrom(src => src.Insumo!.Unidade.ToString()));
    }
}

