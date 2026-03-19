namespace StockManagementSystem.Application.DTOs;

public class DashboardDto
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
