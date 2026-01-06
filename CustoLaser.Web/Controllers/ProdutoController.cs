using CustoLaser.Application.DTOs.Produtos;
using CustoLaser.Application.DTOs.ProdutoInsumos;
using CustoLaser.Application.Interfaces;
using CustoLaser.Web.Models;
using CustoLaser.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CustoLaser.Web.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly IProdutoService _produtoService;
        private readonly ISuppplyService _insumoService;
        private readonly IProdutoInsumoService _produtoInsumoService;
        private readonly IMaquinaService _maquinaService;

        public ProdutoController(
            IProdutoService produtoService,
            ISuppplyService insumoService,
            IProdutoInsumoService produtoInsumoService,
            IMaquinaService maquinaService)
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
        public async Task<IActionResult> Create(CreateProdutoDto dto)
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

            var dto = new UpdateProdutoDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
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
        public async Task<IActionResult> Edit(int id, UpdateProdutoDto dto)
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

            var itens = await _produtoInsumoService.GetByProdutoAsync(id);
            var custoTotal = await _produtoInsumoService.CalculateTotalCostAsync(id);
            var insumos = await _insumoService.GetAllAsync();

            var viewModel = new ProdutoComposicaoViewModel
            {
                ProdutoId = produto.Id,
                ProdutoNome = produto.Nome,
                Itens = itens,
                CustoTotal = custoTotal,

                InsumosDisponiveis = insumos
                    .Select(i => new InsumoOpcaoViewModel
                    {
                        InsumoId = i.Id,
                        Nome = i.Nome,
                        UnidadeBase = i.Unidade,
                        Grandeza = UnidadeMedidaHelper.ObterGrandeza(i.Unidade)
                    })
                    .OrderBy(x => x.Nome)
                    .ToList(),

                NovoItem = new CreateProdutoInsumoDto
                {
                    ProdutoId = produto.Id
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddInsumo(ProdutoComposicaoViewModel model)
        {
            if (model.NovoItem.Quantidade <= 0)
                return RedirectToAction(nameof(Composicao), new { id = model.ProdutoId });

            var insumo = await _insumoService.GetByIdAsync(model.NovoItem.InsumoId);
            if (insumo is null)
                return NotFound();

            model.NovoItem.UnidadeMedida = insumo.Unidade;

            await _produtoInsumoService.CreateAsync(model.NovoItem);
            return RedirectToAction(nameof(Composicao), new { id = model.ProdutoId });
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



