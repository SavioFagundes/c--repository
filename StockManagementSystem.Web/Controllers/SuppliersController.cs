using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "Administracao")]
public class SuppliersController(IFornecedorService service) : Controller
{
    public async Task<IActionResult> Index(string? termo, bool? ativo, int pagina = 1)
    {
        var result = await service.GetPagedAsync(termo, ativo, pagina, 10);
        return View(new SupplierIndexViewModel
        {
            Termo = termo,
            Ativo = ativo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount }
        });
    }

    public IActionResult Create() => View("Form", new SupplierFormViewModel());

    public async Task<IActionResult> Edit(Guid id)
    {
        var item = await service.GetByIdAsync(id);
        if (item is null) return NotFound();
        return View("Form", new SupplierFormViewModel { Id = item.Id, RazaoSocial = item.RazaoSocial, NomeFantasia = item.NomeFantasia, Cnpj = item.Cnpj, Email = item.Email, Telefone = item.Telefone, Ativo = item.Ativo });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(SupplierFormViewModel model)
    {
        var result = await service.SaveAsync(new SaveSupplierCommand(model.Id, model.RazaoSocial, model.NomeFantasia, model.Cnpj, model.Email, model.Telefone, model.Ativo), User.GetUserId());
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First());
            return View("Form", model);
        }

        TempData.SetSuccess("Fornecedor salvo com sucesso.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(Guid id)
    {
        var result = await service.ToggleStatusAsync(id, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Status do fornecedor atualizado." : result.Errors.First();
        return RedirectToAction(nameof(Index));
    }
}
