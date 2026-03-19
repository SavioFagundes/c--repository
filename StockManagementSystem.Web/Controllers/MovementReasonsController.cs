using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "Administracao")]
public class MovementReasonsController(IMotivoMovimentacaoService service) : Controller
{
    public async Task<IActionResult> Index(string? termo, int pagina = 1)
    {
        var result = await service.GetPagedAsync(termo, pagina, 10);
        return View(new MovementReasonIndexViewModel
        {
            Termo = termo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount }
        });
    }

    public IActionResult Create() => View("Form", new MovementReasonFormViewModel());

    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await service.GetByIdAsync(id);
        if (result.Data is null) return NotFound();
        Enum.TryParse(result.Data.TipoMovimentacao, out StockManagementSystem.Domain.Enums.TipoMovimentacaoEstoque tipo);
        return View("Form", new MovementReasonFormViewModel
        {
            Id = result.Data.Id,
            Nome = result.Data.Nome,
            TipoMovimentacao = tipo,
            Critico = result.Data.Critico,
            RequerDocumentoReferencia = result.Data.RequerDocumentoReferencia,
            Ativo = result.Data.Ativo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(MovementReasonFormViewModel model)
    {
        var result = await service.SaveAsync(new SaveMovementReasonCommand(model.Id, model.Nome, model.Descricao, model.TipoMovimentacao, model.Critico, model.RequerDocumentoReferencia, model.Ativo), User.GetUserId());
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View("Form", model);
        }

        TempData.SetSuccess("Motivo de movimentacao salvo com sucesso.");
        return RedirectToAction(nameof(Index));
    }
}
