namespace StockManagementSystem.Application.DTOs;

public record ProductListItemDto(
    Guid Id,
    string Nome,
    string CodigoInterno,
    string Sku,
    string Categoria,
    string UnidadeMedida,
    string? Fornecedor,
    decimal SaldoTotal,
    decimal QuantidadeMinima,
    decimal QuantidadeMaxima,
    bool Ativo,
    bool Bloqueado);

public class ProductFormDto
{
    public Guid? Id { get; init; }

    public string Nome { get; init; } = string.Empty;

    public string? Descricao { get; init; }

    public string CodigoInterno { get; init; } = string.Empty;

    public string Sku { get; init; } = string.Empty;

    public string? CodigoBarras { get; init; }

    public Guid CategoriaId { get; init; }

    public Guid UnidadeMedidaId { get; init; }

    public Guid? FornecedorPrincipalId { get; init; }

    public decimal QuantidadeMinima { get; init; }

    public decimal QuantidadeMaxima { get; init; }

    public decimal EstoqueIdeal { get; init; }

    public bool Perecivel { get; init; }

    public bool ControlaValidade { get; init; }

    public bool Ativo { get; init; } = true;

    public bool BloqueadoParaMovimentacao { get; init; }
}

public record StockBalanceItemDto(
    Guid ProdutoId,
    string Produto,
    string CodigoInterno,
    string Categoria,
    string Localizacao,
    decimal QuantidadeAtual,
    decimal QuantidadeReservada,
    decimal QuantidadeDisponivel,
    decimal QuantidadeMinima,
    decimal QuantidadeMaxima,
    DateTime? UltimaMovimentacaoEm);
