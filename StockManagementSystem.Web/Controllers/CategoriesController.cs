using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "Administracao")]
public class CategoriesController(ICategoryService service) : Controller
{
    public async Task<IActionResult> Index(string? termo, bool? ativo, int pagina = 1)
    {
        var result = await service.GetPagedAsync(termo, ativo, pagina, 10);
        return View(new CategoryIndexViewModel
        {
            Termo = termo,
            Ativo = ativo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount }
        });
    }

    public IActionResult Create() => View("Form", new CategoryFormViewModel());

    public async Task<IActionResult> Edit(Guid id)
    {
        var item = await service.GetByIdAsync(id);
        if (item is null) return NotFound();
        return View("Form", new CategoryFormViewModel { Id = item.Id, Nome = item.Nome, Descricao = item.Descricao, Ativo = item.Ativo });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CategoryFormViewModel model)
    {
        var result = await service.SaveAsync(new SaveCategoryCommand(model.Id, model.Nome, model.Descricao, model.Ativo), User.GetUserId());
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View("Form", model);
        }

        TempData.SetSuccess("Categoria salva com sucesso.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(Guid id)
    {
        var result = await service.ToggleStatusAsync(id, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Status da categoria atualizado." : result.Errors.First();
        return RedirectToAction(nameof(Index));
    }
}
