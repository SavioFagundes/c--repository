using StockManagementSystem.Domain.Common;

namespace StockManagementSystem.Domain.Entities;

public class LocalizacaoEstoque : AuditableEntity
{
    public string Nome { get; set; } = string.Empty;

    public string Codigo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<ProdutoEstoque> Estoques { get; set; } = new List<ProdutoEstoque>();
}
