using AutoMapper;
using CustoLaser.Application.DTOs.Supplies;

public class SupplyProfile : Profile
{
    public SupplyProfile()
    {
        CreateMap<Insumo, SupplyDto>();
        CreateMap<CreateSupplyDto, Insumo>();
        CreateMap<UpdateSupplyDto, Insumo>();
    }
}


