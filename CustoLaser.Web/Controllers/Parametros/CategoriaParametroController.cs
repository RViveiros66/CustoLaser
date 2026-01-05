using CustoLaser.Application.DTOs.Parametros.CategoriaParametro;
using CustoLaser.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CustoLaser.Web.Controllers.Parametros
{
    public class CategoriaParametroController : Controller
    {
        private readonly ICategoriaParametroService _service;

        public CategoriaParametroController(ICategoriaParametroService service)
        {
            _service = service;
        }

        // LIST
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categorias = await _service.GetAllAsync();
            return View(categorias);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoriaParametroDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _service.CreateAsync(dto);
            TempData["MensagemSucesso"] = "Categoria criada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria is null)
                return NotFound();

            var dto = new UpdateCategoriaParametroDto
            {
                CategoriaParametroId = categoria.CategoriaParametroId,
                Nome = categoria.Nome
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCategoriaParametroDto dto)
        {
            if (id != dto.CategoriaParametroId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(dto);

            await _service.UpdateAsync(id, dto);
            TempData["MensagemSucesso"] = "Categoria atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria is null)
                return NotFound();

            return View(categoria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            TempData["MensagemSucesso"] = "Categoria removida com sucesso.";
            return RedirectToAction(nameof(Index));
        }
    }
}


