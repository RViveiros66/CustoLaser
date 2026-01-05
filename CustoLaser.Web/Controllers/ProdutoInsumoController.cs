using CustoLaser.Application.DTOs.ProdutoInsumos;
using CustoLaser.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CustoLaser.Web.Controllers;

public class ProdutoInsumoController : Controller
{
    private readonly IProdutoInsumoService _produtoInsumoService;

    public ProdutoInsumoController(IProdutoInsumoService produtoInsumoService)
    {
        _produtoInsumoService = produtoInsumoService;
    }

    // POST: /ProdutoInsumo/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProdutoInsumoDto dto)
    {
        if (!ModelState.IsValid)
            return RedirectToAction("Composicao", "Produto", new { id = dto.ProdutoId });

        await _produtoInsumoService.CreateAsync(dto);

        return RedirectToAction("Composicao", "Produto", new { id = dto.ProdutoId });
    }

    // POST: /ProdutoInsumo/Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(UpdateProdutoInsumoDto dto)
    {
        if (!ModelState.IsValid)
            return RedirectToAction("Index", "Produto");

        var existing = await _produtoInsumoService.GetByIdAsync(dto.ProdutoInsumoId);
        if (existing is null)
            return NotFound();

        await _produtoInsumoService.UpdateAsync(dto);

        return RedirectToAction("Composicao", "Produto", new { id = existing.ProdutoId });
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

        return RedirectToAction("Composicao", "Produto", new { id = item.ProdutoId });
    }
}



