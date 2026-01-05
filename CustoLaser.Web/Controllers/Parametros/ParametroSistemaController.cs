using CustoLaser.Application.DTOs.Parametros.ParametroSistema;
using CustoLaser.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CustoLaser.Web.Controllers.Parametros;

public class ParametroSistemaController : Controller
{
    private readonly IParametroSistemaService _parametroService;
    private readonly ICategoriaParametroService _categoriaService;

    public ParametroSistemaController(
        IParametroSistemaService parametroService,
        ICategoriaParametroService categoriaService)
    {
        _parametroService = parametroService;
        _categoriaService = categoriaService;
    }

    // ---------------- INDEX ----------------
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var lista = await _parametroService.GetAllAsync();
        return View(lista);
    }

    // ---------------- DETAILS ----------------
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var parametro = await _parametroService.GetByIdAsync(id);
        if (parametro is null)
            return NotFound();

        return View(parametro);
    }

    // ---------------- CREATE ----------------
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCategoriasAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateParametroSistemaDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriasAsync(dto.CategoriaParametroId);
            return View(dto);
        }

        await _parametroService.CreateAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // ---------------- EDIT ----------------
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var parametro = await _parametroService.GetByIdAsync(id);
        if (parametro is null)
            return NotFound();

        var dto = new UpdateParametroSistemaDto
        {
            ParametroSistemaId = parametro.ParametroSistemaId,
            CategoriaParametroId = parametro.CategoriaParametroId,
            Nome = parametro.Nome,
            TipoValor = parametro.TipoValor,
            ValorDecimal = parametro.ValorDecimal,
            ValorInteiro = parametro.ValorInteiro,
            ValorTexto = parametro.ValorTexto,
            ValorBooleano = parametro.ValorBooleano
        };

        await LoadCategoriasAsync(dto.CategoriaParametroId);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateParametroSistemaDto dto)
    {
        if (id != dto.ParametroSistemaId)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadCategoriasAsync(dto.CategoriaParametroId);
            return View(dto);
        }

        await _parametroService.UpdateAsync(id, dto);
        return RedirectToAction(nameof(Index));
    }

    // ---------------- DELETE ----------------
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var parametro = await _parametroService.GetByIdAsync(id);
        if (parametro is null)
            return NotFound();

        return View(parametro);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _parametroService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // ---------------- AUX ----------------
    private async Task LoadCategoriasAsync(int? selectedCategoriaId = null)
    {
        var categorias = await _categoriaService.GetAllAsync();

        ViewBag.Categorias = new SelectList(
            categorias,
            "CategoriaParametroId",
            "Nome",
            selectedCategoriaId
        );
    }
}


