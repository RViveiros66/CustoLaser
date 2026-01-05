using AutoMapper;
using CustoLaser.Application.DTOs.Insumos;

public class InsumoProfile : Profile
{
    public InsumoProfile()
    {
        CreateMap<Insumo, InsumoDto>();
        CreateMap<CreateInsumoDto, Insumo>();
        CreateMap<UpdateInsumoDto, Insumo>();
    }
}


