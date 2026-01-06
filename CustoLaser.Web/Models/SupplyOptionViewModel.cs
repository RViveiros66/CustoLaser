using CustoLaser.Domain.Enums;

namespace CustoLaser.Web.Models;

public class SupplyOptionViewModel
{
    public int SupplyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public UnidadeMedida BaseUnit { get; set; }
    public GrandezaMedida MeasurementDimension { get; set; }
}


