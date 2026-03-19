using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "Administracao")]
public class UnitsController(IUnidadeMedidaService service) : Controller
{
    public async Task<IActionResult> Index(string? termo, bool? ativo, int pagina = 1)
    {
        var result = await service.GetPagedAsync(termo, ativo, pagina, 10);
        return View(new UnitIndexViewModel
        {
            Termo = termo,
            Ativo = ativo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount }
        });
    }

    public IActionResult Create() => View("Form", new UnitFormViewModel());

    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await service.GetByIdAsync(id);
        if (result.Data is null) return NotFound();
        return View("Form", new UnitFormViewModel { Id = result.Data.Id, Nome = result.Data.Nome, Sigla = result.Data.Sigla, Descricao = result.Data.Descricao, Ativo = result.Data.Ativo });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(UnitFormViewModel model)
    {
        var result = await service.SaveAsync(new SaveUnitCommand(model.Id, model.Nome, model.Sigla, model.Descricao, model.Ativo), User.GetUserId());
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View("Form", model);
        }

        TempData.SetSuccess("Unidade salva com sucesso.");
        return RedirectToAction(nameof(Index));
    }
}
