using CustoLaser.Application.DTOs.Parameters.SystemParameters;
using CustoLaser.Domain.Common;
using CustoLaser.Web.ViewModels.Parameters;
using Microsoft.AspNetCore.Mvc;

namespace CustoLaser.Web.Controllers.Parameters;

public class CostParametersController : Controller
{
    private readonly ISystemParameterService _parameterService;

    public CostParametersController(ISystemParameterService parameterService)
    {
        _parameterService = parameterService;
    }

    // GET: /CostParameters
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var machineCost =
            await _parameterService.GetDecimalValueByKeyAsync(
                ParametroChaves.CustoMaquinaHora) ?? 0m;

        var laborCost =
            await _parameterService.GetDecimalValueByKeyAsync(
                ParametroChaves.CustoMaoObraHora) ?? 0m;

        var model = new CostParametersPerHourViewModel
        {
            MachineCostPerHour = machineCost,
            LaborCostPerHour = laborCost
        };

        return View(model);
    }

    // POST: /CostParameters
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CostParametersPerHourViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var machineParam = await _parameterService.GetByKeyAsync(ParametroChaves.CustoMaquinaHora);
        if (machineParam is not null)
        {
            var dto = new UpdateSystemParameterDto
            {
                ParametroSistemaId = machineParam.ParametroSistemaId,
                ValorDecimal = model.MachineCostPerHour
            };

            await _parameterService.UpdateAsync(machineParam.ParametroSistemaId, dto);
        }

        var laborParam = await _parameterService.GetByKeyAsync(ParametroChaves.CustoMaoObraHora);
        if (laborParam is not null)
        {
            var dto = new UpdateSystemParameterDto
            {
                ParametroSistemaId = laborParam.ParametroSistemaId,
                ValorDecimal = model.LaborCostPerHour
            };

            await _parameterService.UpdateAsync(laborParam.ParametroSistemaId, dto);
        }

        TempData["SuccessMessage"] = "Parameters updated successfully.";

        return RedirectToAction(nameof(Index));
    }

}



