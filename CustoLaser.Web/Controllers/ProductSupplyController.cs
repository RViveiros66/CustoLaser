using CustoLaser.Application.DTOs.ProductSupplies;
using CustoLaser.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CustoLaser.Web.Controllers;

public class ProductSupplyController : Controller
{
    private readonly IProductSupplyService _produtoInsumoService;

    public ProductSupplyController(IProductSupplyService produtoInsumoService)
    {
        _produtoInsumoService = produtoInsumoService;
    }

    // POST: /ProdutoInsumo/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductSupplyDto dto)
    {
        if (!ModelState.IsValid)
            return RedirectToAction("Composicao", "Produto", new { id = dto.ProductId });

        await _produtoInsumoService.CreateAsync(dto);

        return RedirectToAction("Composicao", "Produto", new { id = dto.ProductId });
    }

    // POST: /ProdutoInsumo/Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(UpdateProductSupplyDto dto)
    {
        if (!ModelState.IsValid)
            return RedirectToAction("Index", "Produto");

        var existing = await _produtoInsumoService.GetByIdAsync(dto.ProductSupplyId);
        if (existing is null)
            return NotFound();

        await _produtoInsumoService.UpdateAsync(dto);

        return RedirectToAction("Composicao", "Produto", new { id = existing.ProductId });
    }

    // POST: /ProdutoInsumo/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _produtoInsumoService.GetByIdAsync(id);
        if (item is null)
            return NotFound();

        await _produtoInsumoService.DeleteAsync(id);

        return RedirectToAction("Composicao", "Produto", new { id = item.ProductId });
    }
}



