using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "OperacaoEstoque")]
public class InventoriesController(
    IInventarioService inventoryService,
    IProdutoService productService,
    ILocalizacaoEstoqueService locationService,
    ITipoAjusteService adjustmentTypeService) : Controller
{
    public async Task<IActionResult> Index(string? termo, int pagina = 1)
    {
        var result = await inventoryService.GetPagedAsync(termo, pagina, 10);
        return View(new InventoryIndexViewModel
        {
            Termo = termo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount }
        });
    }

    public IActionResult Create() => View(new InventoryFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InventoryFormViewModel model)
    {
        var result = await inventoryService.AbrirAsync(new CreateInventoryCommand(model.Nome, model.Observacao, User.GetUserId()));
        if (!result.Success || result.Data == Guid.Empty)
        {
            ModelState.AddModelError(string.Empty, result.Errors.FirstOrDefault() ?? "Nao foi possivel abrir o inventario.");
            return View(model);
        }

        TempData.SetSuccess("Inventario aberto com sucesso.");
        return RedirectToAction(nameof(Details), new { id = result.Data });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var details = await inventoryService.GetDetalhesAsync(id);
        if (details is null) return NotFound();

        var model = new InventoryDetailsViewModel
        {
            Inventory = details,
            CountForm = new InventoryCountItemViewModel
            {
                InventarioId = id,
                Lookups = await BuildLookupsAsync(null, null)
            }
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Count(InventoryCountItemViewModel model)
    {
        var result = await inventoryService.RegistrarContagemAsync(
            new CountInventoryItemCommand(model.InventarioId, model.ProdutoId, model.LocalizacaoEstoqueId, model.QuantidadeContada, model.MotivoAjuste, model.TipoAjusteCadastroId),
            User.GetUserId());

        if (!result.Success)
        {
            TempData.SetError(result.Errors.First());
        }
        else
        {
            TempData.SetSuccess("Contagem registrada com sucesso.");
        }

        return RedirectToAction(nameof(Details), new { id = model.InventarioId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Finalize(Guid id, bool aprovadoPorGestor = false)
    {
        var result = await inventoryService.FinalizarAsync(new FinalizeInventoryCommand(id, User.GetUserId(), aprovadoPorGestor));
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Inventario finalizado com sucesso." : result.Errors.First();
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<LookupListsViewModel> BuildLookupsAsync(Guid? produtoId, Guid? localizacaoId)
    {
        return new LookupListsViewModel
        {
            Produtos = (await productService.GetActiveLookupAsync()).ToSelectList(produtoId),
            Localizacoes = (await locationService.GetActiveLookupAsync()).ToSelectList(localizacaoId),
            TiposAjuste = (await adjustmentTypeService.GetActiveAsync()).ToSelectList(null, "Selecione o tipo de ajuste")
        };
    }
}
