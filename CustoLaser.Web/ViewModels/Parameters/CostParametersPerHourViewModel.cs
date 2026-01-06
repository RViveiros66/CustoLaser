namespace CustoLaser.Web.ViewModels.Parameters;

public class CostParametersPerHourViewModel
{
    public decimal MachineCostPerHour { get; set; }
    public decimal LaborCostPerHour { get; set; }

    public decimal TotalCostPerHour =>
        MachineCostPerHour + LaborCostPerHour;
}

