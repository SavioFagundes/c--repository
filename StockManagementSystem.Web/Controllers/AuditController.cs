using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "VisualizacaoGestao")]
public class AuditController(IAuditoriaService auditService) : Controller
{
    public async Task<IActionResult> Index(string? termo, int pagina = 1)
    {
        var result = await auditService.GetPagedAsync(termo, pagina, 15);
        return View(new AuditIndexViewModel
        {
            Termo = termo,
            Items = result.Items,
            Pagination = new PaginationViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalPages = result.TotalPages, TotalCount = result.TotalCount }
        });
    }
}
