using CustoLaser.Application.DTOs.Supplies;
using CustoLaser.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CustoLaser.Web.Controllers
{
    public class SupplyController : Controller
    {
        private readonly ISuppplyService _insumoService;

        public SupplyController(ISuppplyService insumoService)
        {
            _insumoService = insumoService;
        }

        // LIST
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var insumos = await _insumoService.GetAllAsync();
            return View(insumos);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSupplyDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _insumoService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var insumo = await _insumoService.GetByIdAsync(id);
            if (insumo is null)
                return NotFound();

            var dto = new UpdateSupplyDto
            {
                Nome = insumo.Nome,
                Tipo = insumo.Tipo,
                Unidade = insumo.Unidade,
                PrecoUnitario = insumo.PrecoUnitario,
                Estoque = insumo.Estoque,
                Observacao = insumo.Observacao
            };

            ViewBag.SupplyId = insumo.Id; // 🔥 padronizado
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSupplyDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _insumoService.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var insumo = await _insumoService.GetByIdAsync(id);
            if (insumo is null)
                return NotFound();

            return View(insumo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _insumoService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}


