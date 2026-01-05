using AutoMapper;
using CustoLaser.Application.DTOs.ProdutoInsumos;
using CustoLaser.Application.DTOs.Produtos;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Mappings;

public class ProdutoProfile : Profile
{
    public ProdutoProfile()
    {
        CreateMap<Produto, ProdutoDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.MaquinaNome,
                opt => opt.MapFrom(src => src.Maquina != null ? src.Maquina.Nome : null))
            .ForMember(dest => dest.Insumos,
                opt => opt.MapFrom(src => src.Insumos));

        CreateMap<ProdutoInsumo, ProdutoInsumoDto>();
    }
}

