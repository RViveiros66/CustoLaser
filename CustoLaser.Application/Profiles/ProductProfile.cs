using AutoMapper;
using CustoLaser.Application.DTOs.ProductSupplies;
using CustoLaser.Application.DTOs.Products;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.MaquinaNome,
                opt => opt.MapFrom(src => src.Maquina != null ? src.Maquina.Nome : null))
            .ForMember(dest => dest.Insumos,
                opt => opt.MapFrom(src => src.Insumos));

        CreateMap<ProductSupply, ProductSupplyDto>();
    }
}

