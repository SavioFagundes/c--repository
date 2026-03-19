using StockManagementSystem.Domain.Common;

namespace StockManagementSystem.Domain.Entities;

public class Produto : SoftDeletableEntity
{
    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public string CodigoInterno { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public string? CodigoBarras { get; set; }

    public Guid CategoriaId { get; set; }

    public Guid UnidadeMedidaId { get; set; }

    public Guid? FornecedorPrincipalId { get; set; }

    public decimal QuantidadeMinima { get; set; }

    public decimal QuantidadeMaxima { get; set; }

    public decimal EstoqueIdeal { get; set; }

    public bool Perecivel { get; set; }

    public bool ControlaValidade { get; set; }

    public bool Ativo { get; set; } = true;

    public bool BloqueadoParaMovimentacao { get; set; }

    public Categoria? Categoria { get; set; }

    public UnidadeMedida? UnidadeMedida { get; set; }

    public Fornecedor? FornecedorPrincipal { get; set; }

    public ICollection<ProdutoEstoque> Estoques { get; set; } = new List<ProdutoEstoque>();

    public ICollection<MovimentacaoEstoque> Movimentacoes { get; set; } = new List<MovimentacaoEstoque>();

    public ICollection<InventarioItem> InventarioItens { get; set; } = new List<InventarioItem>();
}
