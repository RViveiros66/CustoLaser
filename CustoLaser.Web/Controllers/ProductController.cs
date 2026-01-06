using CustoLaser.Application.DTOs.Products;
using CustoLaser.Application.DTOs.ProductSupplies;
using CustoLaser.Application.Interfaces;
using CustoLaser.Web.Models;
using CustoLaser.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CustoLaser.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _produtoService;
        private readonly ISuppplyService _insumoService;
        private readonly IProductSupplyService _produtoInsumoService;
        private readonly IMachineService _maquinaService;

        public ProductController(
            IProductService produtoService,
            ISuppplyService insumoService,
            IProductSupplyService produtoInsumoService,
            IMachineService maquinaService)
        {
            _produtoService = produtoService;
            _insumoService = insumoService;
            _produtoInsumoService = produtoInsumoService;
            _maquinaService = maquinaService;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var produtos = await _produtoService.GetAllAsync();
            return View(produtos);
        }

        // CREATE
        public async Task<IActionResult> Create()
        {
            await LoadMachinesDropdownAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadMachinesDropdownAsync();
                return View(dto);
            }

            await _produtoService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var produto = await _produtoService.GetByIdAsync(id);
            if (produto is null)
                return NotFound();

            var dto = new UpdateProductDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Description = produto.Description,
                AlturaMm = produto.AlturaMm,
                LarguraMm = produto.LarguraMm,
                TempoCortePadraoMinutos = produto.TempoCortePadraoMinutos,
                MaquinaId = produto.MaquinaId
            };

            await LoadMachinesDropdownAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateProductDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadMachinesDropdownAsync();
                return View(dto);
            }

            await _produtoService.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var produto = await _produtoService.GetByIdAsync(id);
            if (produto is null)
                return NotFound();

            return View(produto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _produtoService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var produto = await _produtoService.GetByIdAsync(id);
            if (produto is null)
                return NotFound();

            return View(produto);
        }

        // ========= PRODUCT COMPOSITION =========

        public async Task<IActionResult> Composicao(int id)
        {
            var produto = await _produtoService.GetByIdAsync(id);
            if (produto is null)
                return NotFound();

            var itens = await _produtoInsumoService.GetByProductAsync(id);
            var custoTotal = await _produtoInsumoService.CalculateTotalCostAsync(id);
            var insumos = await _insumoService.GetAllAsync();

            var viewModel = new ProductCompositionViewModel
            {
                ProductId = produto.Id,
                ProductName = produto.Nome,
                Items = itens,
                TotalCost = custoTotal,

                AvailableSupplies = insumos
                    .Select(i => new SupplyOptionViewModel
                    {
                        SupplyId = i.Id,
                        Name = i.Nome,
                        BaseUnit = i.Unidade,
                        MeasurementDimension = UnidadeMedidaHelper.ObterGrandeza(i.Unidade)
                    })
                    .OrderBy(x => x.Name)
                    .ToList(),

                NewItem = new CreateProductSupplyDto
                {
                    ProductId = produto.Id
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddInsumo(ProductCompositionViewModel model)
        {
            if (model.NewItem.Quantidade <= 0)
                return RedirectToAction(nameof(Composicao), new { id = model.ProductId });

            var insumo = await _insumoService.GetByIdAsync(model.NewItem.SupplyId);
            if (insumo is null)
                return NotFound();

            model.NewItem.UnidadeMedida = insumo.Unidade;

            await _produtoInsumoService.CreateAsync(model.NewItem);
            return RedirectToAction(nameof(Composicao), new { id = model.ProductId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveInsumo(int produtoId, int produtoInsumoId)
        {
            await _produtoInsumoService.DeleteAsync(produtoInsumoId);
            return RedirectToAction(nameof(Composicao), new { id = produtoId });
        }

        // ========= AUX =========

        private async Task LoadMachinesDropdownAsync()
        {
            var maquinas = await _maquinaService.GetAllAsync();
            ViewBag.Maquinas = new SelectList(maquinas, "Id", "Nome");
        }
    }
}



