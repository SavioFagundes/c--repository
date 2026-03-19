using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "Administracao")]
public class ProductsController(
    IProdutoService productService,
    ICategoryService categoryService,
    IFornecedorService supplierService,
    IUnidadeMedidaService unitService) : Controller
{
    public async Task<IActionResult> Index(string? termo, Guid? categoriaId, bool? ativo, bool? estoqueBaixo, int pagina = 1)
    {
        var result = await productService.GetPagedAsync(termo, categoriaId, ativo, estoqueBaixo, pagina, 10);
        var categorias = await categoryService.GetActiveLookupAsync();

        return View(new ProductIndexViewModel
        {
            Termo = termo,
            CategoriaId = categoriaId,
            Ativo = ativo,
            EstoqueBaixo = estoqueBaixo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount },
            Categorias = categorias.ToSelectList(categoriaId, "Todas as categorias")
        });
    }

    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel();
        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await productService.GetByIdAsync(id);
        if (result.Data is null) return NotFound();

        var model = new ProductFormViewModel
        {
            Id = result.Data.Id,
            Nome = result.Data.Nome,
            Descricao = result.Data.Descricao,
            CodigoInterno = result.Data.CodigoInterno,
            Sku = result.Data.Sku,
            CodigoBarras = result.Data.CodigoBarras,
            CategoriaId = result.Data.CategoriaId,
            UnidadeMedidaId = result.Data.UnidadeMedidaId,
            FornecedorPrincipalId = result.Data.FornecedorPrincipalId,
            QuantidadeMinima = result.Data.QuantidadeMinima,
            QuantidadeMaxima = result.Data.QuantidadeMaxima,
            EstoqueIdeal = result.Data.EstoqueIdeal,
            Perecivel = result.Data.Perecivel,
            ControlaValidade = result.Data.ControlaValidade,
            Ativo = result.Data.Ativo,
            BloqueadoParaMovimentacao = result.Data.BloqueadoParaMovimentacao
        };

        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ProductFormViewModel model)
    {
        var result = await productService.SaveAsync(
            new SaveProductCommand(
                model.Id,
                model.Nome,
                model.Descricao,
                model.CodigoInterno,
                model.Sku,
                model.CodigoBarras,
                model.CategoriaId,
                model.UnidadeMedidaId,
                model.FornecedorPrincipalId,
                model.QuantidadeMinima,
                model.QuantidadeMaxima,
                model.EstoqueIdeal,
                model.Perecivel,
                model.ControlaValidade,
                model.Ativo,
                model.BloqueadoParaMovimentacao),
            User.GetUserId());

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            await PopulateLookupsAsync(model);
            return View("Form", model);
        }

        TempData.SetSuccess("Produto salvo com sucesso.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(Guid id)
    {
        var result = await productService.ToggleStatusAsync(id, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Status do produto atualizado." : result.Errors.First();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLookupsAsync(ProductFormViewModel model)
    {
        model.Categorias = (await categoryService.GetActiveLookupAsync()).ToSelectList(model.CategoriaId);
        model.UnidadesMedida = (await unitService.GetActiveLookupAsync()).ToSelectList(model.UnidadeMedidaId);
        model.Fornecedores = (await supplierService.GetActiveLookupAsync()).ToSelectList(model.FornecedorPrincipalId, "Sem fornecedor principal");
    }
}
