using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Domain.Enums;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "OperacaoEstoque")]
public class MovementsController(
    IMovimentacaoEstoqueService movementService,
    IProdutoService productService,
    ILocalizacaoEstoqueService locationService,
    IMotivoMovimentacaoService movementReasonService,
    ITipoAjusteService adjustmentTypeService) : Controller
{
    public async Task<IActionResult> Index(DateTime? dataInicio, DateTime? dataFim, Guid? produtoId, Guid? localizacaoId, string? usuario, string? tipoMovimentacao, int pagina = 1)
    {
        var result = await movementService.GetPagedAsync(dataInicio, dataFim, produtoId, localizacaoId, usuario, tipoMovimentacao, pagina, 12);
        return View(new MovementIndexViewModel
        {
            DataInicio = dataInicio,
            DataFim = dataFim,
            ProdutoId = produtoId,
            LocalizacaoId = localizacaoId,
            Usuario = usuario,
            TipoMovimentacao = tipoMovimentacao,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount },
            Produtos = (await productService.GetActiveLookupAsync()).ToSelectList(produtoId, "Todos os produtos"),
            Localizacoes = (await locationService.GetActiveLookupAsync()).ToSelectList(localizacaoId, "Todas as localizacoes")
        });
    }

    public async Task<IActionResult> Entry()
    {
        var model = new MovementFormViewModel { TipoMovimentacao = TipoMovimentacaoEstoque.Entrada };
        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    public async Task<IActionResult> Output()
    {
        var model = new MovementFormViewModel { TipoMovimentacao = TipoMovimentacaoEstoque.Saida };
        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    public async Task<IActionResult> Transfer()
    {
        var model = new MovementFormViewModel { TipoMovimentacao = TipoMovimentacaoEstoque.Transferencia };
        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    public async Task<IActionResult> Adjustment()
    {
        var model = new MovementFormViewModel { TipoMovimentacao = TipoMovimentacaoEstoque.AjusteManual };
        await PopulateLookupsAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(MovementFormViewModel model)
    {
        var result = await movementService.RegistrarAsync(
            new CreateMovementCommand(
                model.TipoMovimentacao,
                model.ProdutoId,
                model.LocalizacaoOrigemId,
                model.LocalizacaoDestinoId,
                model.Quantidade,
                model.Motivo,
                model.MotivoMovimentacaoId,
                model.TipoAjusteCadastroId,
                model.DocumentoReferencia,
                model.Observacao,
                model.DataValidade,
                model.AprovadoPorGestor,
                User.GetUserId()));

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            await PopulateLookupsAsync(model);
            return View("Form", model);
        }

        TempData.SetSuccess("Movimentacao registrada com sucesso.");
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLookupsAsync(MovementFormViewModel model)
    {
        model.Lookups = new LookupListsViewModel
        {
            Produtos = (await productService.GetActiveLookupAsync()).ToSelectList(model.ProdutoId),
            Localizacoes = (await locationService.GetActiveLookupAsync()).ToSelectList(model.LocalizacaoOrigemId),
            TiposAjuste = (await adjustmentTypeService.GetActiveAsync()).ToSelectList(model.TipoAjusteCadastroId, "Selecione o tipo de ajuste"),
            MotivosMovimentacao = (await movementReasonService.GetByTypeAsync(model.TipoMovimentacao.ToString())).ToSelectList(model.MotivoMovimentacaoId, "Selecione o motivo")
        };
    }
}
