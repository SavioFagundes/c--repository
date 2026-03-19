using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace StockManagementSystem.Web.ViewModels;

public class PaginationViewModel
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public int TotalCount { get; init; }
}

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public class DashboardViewModel
{
    public int TotalProdutos { get; init; }
    public int TotalProdutosAtivos { get; init; }
    public int ProdutosAbaixoMinimo { get; init; }
    public int ProdutosSemMovimentacaoRecente { get; init; }
    public decimal EntradasPeriodo { get; init; }
    public decimal SaidasPeriodo { get; init; }
    public decimal VolumePerdasEAvarias { get; init; }
    public int QuantidadeAjustes { get; init; }
    public IReadOnlyCollection<KeyValuePair<string, decimal>> ProdutosMaiorGiro { get; init; } = [];
    public IReadOnlyCollection<KeyValuePair<string, int>> DistribuicaoPorCategoria { get; init; } = [];
    public IReadOnlyCollection<KeyValuePair<string, int>> DistribuicaoPorLocalizacao { get; init; } = [];
}

public class LookupListsViewModel
{
    public List<SelectListItem> Categorias { get; init; } = [];
    public List<SelectListItem> Fornecedores { get; init; } = [];
    public List<SelectListItem> UnidadesMedida { get; init; } = [];
    public List<SelectListItem> Localizacoes { get; init; } = [];
    public List<SelectListItem> Produtos { get; init; } = [];
    public List<SelectListItem> MotivosMovimentacao { get; init; } = [];
    public List<SelectListItem> TiposAjuste { get; init; } = [];
}
