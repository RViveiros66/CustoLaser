using AutoMapper;
using CustoLaser.Application.DTOs.Supplies;

public class SupplyProfile : Profile
{
    public SupplyProfile()
    {
        CreateMap<Supply, SupplyDto>();
        CreateMap<CreateSupplyDto, Supply>();
        CreateMap<UpdateSupplyDto, Supply>();
    }
}


