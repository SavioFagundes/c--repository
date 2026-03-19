using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "EstoqueLeitura")]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index(DateTime? dataInicio, DateTime? dataFim)
    {
        var dto = await dashboardService.GetAsync(dataInicio, dataFim);
        return View(new DashboardViewModel
        {
            TotalProdutos = dto.TotalProdutos,
            TotalProdutosAtivos = dto.TotalProdutosAtivos,
            ProdutosAbaixoMinimo = dto.ProdutosAbaixoMinimo,
            ProdutosSemMovimentacaoRecente = dto.ProdutosSemMovimentacaoRecente,
            EntradasPeriodo = dto.EntradasPeriodo,
            SaidasPeriodo = dto.SaidasPeriodo,
            VolumePerdasEAvarias = dto.VolumePerdasEAvarias,
            QuantidadeAjustes = dto.QuantidadeAjustes,
            ProdutosMaiorGiro = dto.ProdutosMaiorGiro,
            DistribuicaoPorCategoria = dto.DistribuicaoPorCategoria,
            DistribuicaoPorLocalizacao = dto.DistribuicaoPorLocalizacao
        });
    }
}
