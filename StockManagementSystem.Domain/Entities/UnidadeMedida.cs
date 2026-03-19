using StockManagementSystem.Domain.Common;

namespace StockManagementSystem.Domain.Entities;

public class UnidadeMedida : AuditableEntity
{
    public string Nome { get; set; } = string.Empty;

    public string Sigla { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
