using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "EstoqueLeitura")]
public class StockController(
    IEstoqueService stockService,
    ICategoryService categoryService,
    ILocalizacaoEstoqueService locationService) : Controller
{
    public async Task<IActionResult> Index(string? termo, Guid? categoriaId, Guid? localizacaoId, bool? apenasBaixo, int pagina = 1)
    {
        var result = await stockService.GetPagedAsync(termo, categoriaId, localizacaoId, apenasBaixo, pagina, 12);
        return View(new StockIndexViewModel
        {
            Termo = termo,
            CategoriaId = categoriaId,
            LocalizacaoId = localizacaoId,
            ApenasBaixo = apenasBaixo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount },
            Categorias = (await categoryService.GetActiveLookupAsync()).ToSelectList(categoriaId, "Todas as categorias"),
            Localizacoes = (await locationService.GetActiveLookupAsync()).ToSelectList(localizacaoId, "Todas as localizacoes")
        });
    }
}
