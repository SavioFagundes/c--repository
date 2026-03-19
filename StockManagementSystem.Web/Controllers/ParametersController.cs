using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.Interfaces.Services;
using StockManagementSystem.Web.Helpers;
using StockManagementSystem.Web.ViewModels;

namespace StockManagementSystem.Web.Controllers;

[Authorize(Policy = "Administracao")]
public class ParametersController(IParametroSistemaService service) : Controller
{
    public async Task<IActionResult> Index()
    {
        var dto = await service.GetAsync();
        return View(new ParametersViewModel
        {
            LimiteAjusteSemAprovacao = dto.LimiteAjusteSemAprovacao,
            DiasSemMovimentacaoParaAlerta = dto.DiasSemMovimentacaoParaAlerta,
            PermitirMovimentacaoProdutoInativo = dto.PermitirMovimentacaoProdutoInativo,
            ExigirJustificativaEmAjuste = dto.ExigirJustificativaEmAjuste,
            Ativo = dto.Ativo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ParametersViewModel model)
    {
        var result = await service.SaveAsync(new SaveSystemParametersCommand(model.LimiteAjusteSemAprovacao, model.DiasSemMovimentacaoParaAlerta, model.PermitirMovimentacaoProdutoInativo, model.ExigirJustificativaEmAjuste, model.Ativo), User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Parametros atualizados com sucesso." : result.Errors.First();
        return RedirectToAction(nameof(Index));
    }
}
