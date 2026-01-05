using ClosedXML.Excel;
using CustoLaser.Application.Interfaces;
using CustoLaser.Web.Models.Produtos;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace CustoLaser.Web.Controllers;

public class ProdutoPrecoController : Controller
{
    private readonly IProdutoPrecoService _produtoPrecoService;

    public ProdutoPrecoController(IProdutoPrecoService produtoPrecoService)
    {
        _produtoPrecoService = produtoPrecoService;
    }

    // GET: /ProdutoPreco?margemPercentual=30
    [HttpGet]
    public async Task<IActionResult> Index(decimal margemPercentual = 30m)
    {
        var margem = Math.Max(0m, margemPercentual);

        var itens = await _produtoPrecoService.CalculatePricesAsync(margem);

        var model = new ProdutosPrecoListaViewModel
        {
            MargemPercentual = margem,
            Itens = itens
        };

        return View(model);
    }

    // GET: /ProdutoPreco/ExportExcel?margemPercentual=30
    [HttpGet]
    public async Task<IActionResult> ExportExcel(decimal margemPercentual = 30m)
    {
        var margem = Math.Max(0m, margemPercentual);
        var itens = await _produtoPrecoService.CalculatePricesAsync(margem);

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("ProductPrices");

        // Headers
        ws.Cell(1, 1).Value = "ProductId";
        ws.Cell(1, 2).Value = "Name";
        ws.Cell(1, 3).Value = "InputCost";
        ws.Cell(1, 4).Value = "TimeCost";
        ws.Cell(1, 5).Value = "TotalCost";
        ws.Cell(1, 6).Value = "MarginPercent";
        ws.Cell(1, 7).Value = "SuggestedPrice";
        ws.Cell(1, 8).Value = "EstimatedProfit";

        var row = 2;
        foreach (var item in itens)
        {
            ws.Cell(row, 1).Value = item.ProdutoId;
            ws.Cell(row, 2).Value = item.Nome;
            ws.Cell(row, 3).Value = item.CustoInsumos;
            ws.Cell(row, 4).Value = item.CustoTempo;
            ws.Cell(row, 5).Value = item.CustoTotal;
            ws.Cell(row, 6).Value = margem;
            ws.Cell(row, 7).Value = item.PrecoSugerido;
            ws.Cell(row, 8).Value = item.LucroEstimado;
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var marginText = margem.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', '_');
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        var fileName = $"ProductPrices_{marginText}pct_{timestamp}.xlsx";

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }
}

