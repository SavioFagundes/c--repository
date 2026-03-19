using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Domain.Enums;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "VisualizacaoGestao")]
public class ReportsController(
    IRelatorioService reportService,
    IProdutoService productService,
    ICategoryService categoryService,
    IFornecedorService supplierService,
    ILocalizacaoEstoqueService locationService) : Controller
{
    public async Task<IActionResult> Index(DateTime? dataInicio, DateTime? dataFim, Guid? produtoId, Guid? categoriaId, Guid? fornecedorId, TipoMovimentacaoEstoque? tipoMovimentacao, Guid? localizacaoId, bool apenasEstoqueBaixo = false, bool apenasProdutosInativos = false)
    {
        var filter = new ReportFilterCommand(dataInicio, dataFim, produtoId, categoriaId, fornecedorId, tipoMovimentacao, localizacaoId, null, apenasEstoqueBaixo, apenasProdutosInativos);
        var result = await reportService.GerarAsync(filter);

        return View(new ReportsViewModel
        {
            Filter = filter,
            Result = result,
            Lookups = new LookupListsViewModel
            {
                Produtos = (await productService.GetActiveLookupAsync()).ToSelectList(produtoId, "Todos os produtos"),
                Categorias = (await categoryService.GetActiveLookupAsync()).ToSelectList(categoriaId, "Todas as categorias"),
                Fornecedores = (await supplierService.GetActiveLookupAsync()).ToSelectList(fornecedorId, "Todos os fornecedores"),
                Localizacoes = (await locationService.GetActiveLookupAsync()).ToSelectList(localizacaoId, "Todas as localizacoes")
            }
        });
    }
}
