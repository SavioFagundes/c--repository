using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "Administracao")]
public class AdjustmentTypesController(ITipoAjusteService service) : Controller
{
    public async Task<IActionResult> Index(string? termo, int pagina = 1)
    {
        var result = await service.GetPagedAsync(termo, pagina, 10);
        return View(new AdjustmentTypeIndexViewModel
        {
            Termo = termo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount }
        });
    }

    public IActionResult Create() => View("Form", new AdjustmentTypeFormViewModel());

    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await service.GetByIdAsync(id);
        if (result.Data is null) return NotFound();
        Enum.TryParse(result.Data.Natureza, out StockManagementSystem.Domain.Enums.TipoAjusteEstoque natureza);
        return View("Form", new AdjustmentTypeFormViewModel
        {
            Id = result.Data.Id,
            Nome = result.Data.Nome,
            Natureza = natureza,
            ExigeJustificativa = result.Data.ExigeJustificativa,
            RequerAprovacaoGestor = result.Data.RequerAprovacaoGestor,
            Ativo = result.Data.Ativo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AdjustmentTypeFormViewModel model)
    {
        var result = await service.SaveAsync(new SaveAdjustmentTypeCommand(model.Id, model.Nome, model.Descricao, model.Natureza, model.ExigeJustificativa, model.RequerAprovacaoGestor, model.Ativo), User.GetUserId());
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View("Form", model);
        }

        TempData.SetSuccess("Tipo de ajuste salvo com sucesso.");
        return RedirectToAction(nameof(Index));
    }
}
