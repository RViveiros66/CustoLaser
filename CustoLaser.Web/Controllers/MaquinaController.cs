using CustoLaser.Application.DTOs.Maquinas;
using CustoLaser.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CustoLaser.Web.Controllers
{
    public class MaquinaController : Controller
    {
        private readonly IMaquinaService _maquinaService;

        public MaquinaController(IMaquinaService maquinaService)
        {
            _maquinaService = maquinaService;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var maquinas = await _maquinaService.GetAllAsync();
            return View(maquinas);
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMaquinaDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _maquinaService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var maquina = await _maquinaService.GetByIdAsync(id);
            if (maquina == null)
                return NotFound();

            var dto = new UpdateMaquinaDto
            {
                Nome = maquina.Nome,
                Description = maquina.Description
            };

            ViewBag.MaquinaId = maquina.Id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMaquinaDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _maquinaService.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var maquina = await _maquinaService.GetByIdAsync(id);
            if (maquina == null)
                return NotFound();

            return View(maquina);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _maquinaService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var maquina = await _maquinaService.GetByIdAsync(id);
            if (maquina == null)
                return NotFound();

            return View(maquina);
        }
    }
}


