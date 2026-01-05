using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Common;
using CustoLaser.Web.Models;
using CustoLaser.Web.Models.Orcamentos;
using Microsoft.AspNetCore.Mvc;

namespace CustoLaser.Web.Controllers;

public class OrcamentoController : Controller
{
    private readonly IProdutoService _productService;
    private readonly IProdutoPrecoService _priceService;
    private readonly IInsumoService _supplyService;
    private readonly IParametroSistemaService _parameterService;

    public OrcamentoController(
        IProdutoService productService,
        IProdutoPrecoService priceService,
        IInsumoService supplyService,
        IParametroSistemaService parameterService)
    {
        _productService = productService;
        _priceService = priceService;
        _supplyService = supplyService;
        _parameterService = parameterService;
    }

    // ----------------------- INDEX -----------------------
    [HttpGet]
    public async Task<IActionResult> Index(OrcamentoModo mode = OrcamentoModo.Existente)
    {
        var model = new OrcamentoViewModel
        {
            Modo = mode
        };

        model.Quantidades = EnsureThree(model.Quantidades);
        model.Margens = EnsureThree(model.Margens);
        model.NovoProduto ??= new OrcamentoNovoProdutoViewModel();
        model.NovoProduto.Itens ??= new List<OrcamentoNovoProdutoInsumoViewModel>();

        model.InsumosDisponiveis = await LoadSuppliesAsync();
        model.Produtos = new List<OrcamentoProdutoOpcaoViewModel>();

        return View(model);
    }

    // ----------------------- SEARCH -----------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(OrcamentoViewModel model)
    {
        model.Erros ??= new();
        model.Resultados = new();

        model.Quantidades = EnsureThree(model.Quantidades);
        model.Margens = EnsureThree(model.Margens);
        model.NovoProduto ??= new();
        model.NovoProduto.Itens ??= new();

        if (!string.IsNullOrWhiteSpace(model.Busca))
        {
            var product = await _productService.GetProdutoByNomeAsync(model.Busca);
            if (product != null)
            {
                model.ProdutoInfo = new ProdutoInfoViewModel
                {
                    Nome = product.Nome,
                    Tamanho = $"{product.LarguraMm} x {product.AlturaMm} mm",
                    UltimoPrecoVenda = product.UltimoPrecoVenda
                };
            }
            else
            {
                model.Erros.Add("Product not found.");
            }
        }

        return View("Index", model);
    }

    // ----------------------- CALCULATE -----------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(OrcamentoViewModel model)
    {
        model.Erros ??= new();
        model.Resultados = new();

        model.Quantidades = EnsureThree(model.Quantidades);
        model.Margens = EnsureThree(model.Margens);
        model.NovoProduto ??= new();
        model.NovoProduto.Itens ??= new();

        model.InsumosDisponiveis = await LoadSuppliesAsync();

        model.Produtos = model.Modo == OrcamentoModo.Existente
            ? await LoadProductsAsync(model.Busca)
            : new();

        var quantities = model.Quantidades.Where(q => q is > 0).Select(q => q!.Value).Distinct().ToList();
        var margins = model.Margens.Where(m => m is > 0).Select(m => m!.Value).Distinct().ToList();

        if (!quantities.Any()) model.Erros.Add("Provide at least one quantity greater than zero.");
        if (!margins.Any()) model.Erros.Add("Provide at least one margin greater than zero.");

        if (model.Modo == OrcamentoModo.Existente && !model.ProdutoId.HasValue)
            model.Erros.Add("Select an existing product.");
        else if (model.Modo == OrcamentoModo.Novo && model.NovoProduto?.TempoCortePadraoMinutos <= 0)
            model.Erros.Add("Provide cutting time for new product.");

        if (model.Erros.Any())
            return View("Index", model);

        if (model.Modo == OrcamentoModo.Existente)
            await CalculateExistingProductAsync(model, quantities, margins);
        else
            await CalculateNewProductAsync(model, quantities, margins);

        return View("Index", model);
    }

    // ----------------------- AJAX -----------------------
    [HttpGet]
    public async Task<IActionResult> GetProductInfo(int productId)
    {
        var product = await _productService.ObterPorIdAsync(productId);
        if (product == null) return NotFound();

        return Json(new
        {
            product.Nome,
            Tamanho = $"{product.LarguraMm} x {product.AlturaMm} mm",
            UltimoValorVenda = product.UltimoPrecoVenda ?? 0m
        });
    }

    // ======================= PRIVATE =======================

    private async Task CalculateExistingProductAsync(
        OrcamentoViewModel model,
        List<decimal> quantities,
        List<decimal> margins)
    {
        foreach (var margin in margins)
        {
            var calc = await _priceService.CalcularPrecoAsync(model.ProdutoId!.Value, margin);

            foreach (var qty in quantities)
            {
                model.Resultados.Add(new OrcamentoResultadoViewModel
                {
                    ProdutoId = model.ProdutoId,
                    ProdutoNome = calc.Nome,
                    Quantidade = qty,
                    MargemPercentual = margin,
                    CustoUnitario = Round2(calc.CustoTotal),
                    PrecoUnitario = Round2(calc.PrecoSugerido),
                    LucroUnitario = Round2(calc.LucroEstimado),
                    CustoTotal = Round2(calc.CustoTotal * qty),
                    PrecoTotal = Round2(calc.PrecoSugerido * qty),
                    LucroTotal = Round2(calc.LucroEstimado * qty)
                });
            }
        }
    }

    private async Task CalculateNewProductAsync(
        OrcamentoViewModel model,
        List<decimal> quantities,
        List<decimal> margins)
    {
        var supplies = await _supplyService.GetAllAsync();
        var suppliesMap = supplies.ToDictionary(i => i.InsumoId);

        decimal costSupplies = 0m;

        foreach (var item in model.NovoProduto!.Itens!)
        {
            var supply = suppliesMap[item.InsumoId!.Value];
            costSupplies += item.Quantidade!.Value * supply.PrecoUnitario;
        }

        var hours = model.NovoProduto.TempoCortePadraoMinutos / 60m;
        var machine = await _parameterService.GetValorDecimalPorChaveAsync(ParametroChaves.CustoMaquinaHora) ?? 0;
        var labor = await _parameterService.GetValorDecimalPorChaveAsync(ParametroChaves.CustoMaoObraHora) ?? 0;

        var totalCost = costSupplies + hours * (machine + labor);

        foreach (var margin in margins)
        {
            var price = totalCost * (1 + margin / 100m);

            foreach (var qty in quantities)
            {
                model.Resultados.Add(new OrcamentoResultadoViewModel
                {
                    ProdutoId = null,
                    ProdutoNome = model.NovoProduto.NomeProduto ?? "New product",
                    Quantidade = qty,
                    MargemPercentual = margin,
                    CustoUnitario = Round2(totalCost),
                    PrecoUnitario = Round2(price),
                    LucroUnitario = Round2(price - totalCost),
                    CustoTotal = Round2(totalCost * qty),
                    PrecoTotal = Round2(price * qty),
                    LucroTotal = Round2((price - totalCost) * qty)
                });
            }
        }
    }

    private static decimal Round2(decimal v) =>
        Math.Round(v, 2, MidpointRounding.AwayFromZero);

    private static List<decimal?> EnsureThree(List<decimal?>? list)
    {
        list ??= new();
        while (list.Count < 3) list.Add(null);
        return list.Take(3).ToList();
    }

    private async Task<List<OrcamentoProdutoOpcaoViewModel>> LoadProductsAsync(string? search)
    {
        var products = await _productService.ObterTodosAsync();
        return products
            .Where(p => p.Nome.Contains(search ?? "", StringComparison.OrdinalIgnoreCase))
            .Select(p => new OrcamentoProdutoOpcaoViewModel
            {
                ProdutoId = p.Id,
                Nome = p.Nome,
                Tamanho = $"{p.LarguraMm} x {p.AlturaMm} mm",
                UltimoValorVenda = p.UltimoPrecoVenda ?? 0
            })
            .ToList();
    }

    private async Task<List<InsumoOpcaoViewModel>> LoadSuppliesAsync()
    {
        var supplies = await _supplyService.GetAllAsync();
        return supplies
            .Select(i => new InsumoOpcaoViewModel
            {
                InsumoId = i.InsumoId,
                Nome = i.Nome,
                UnidadeBase = i.Unidade,
                Grandeza = UnidadeMedidaHelper.ObterGrandeza(i.Unidade)
            })
            .ToList();
    }
}


