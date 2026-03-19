using System.ComponentModel.DataAnnotations.Schema;
using StockManagementSystem.Domain.Common;

namespace StockManagementSystem.Domain.Entities;

public class InventarioItem : AuditableEntity
{
    public Guid InventarioEstoqueId { get; set; }

    public Guid ProdutoId { get; set; }

    public Guid LocalizacaoEstoqueId { get; set; }

    public decimal QuantidadeSistema { get; set; }

    public decimal QuantidadeContada { get; set; }

    public string? MotivoAjuste { get; set; }

    public bool Ajustado { get; set; }

    public bool RequerAprovacaoGestor { get; set; }

    public Guid? TipoAjusteCadastroId { get; set; }

    public Guid? MovimentacaoAjusteId { get; set; }

    [NotMapped]
    public decimal Divergencia => QuantidadeContada - QuantidadeSistema;

    public InventarioEstoque? InventarioEstoque { get; set; }

    public Produto? Produto { get; set; }

    public LocalizacaoEstoque? LocalizacaoEstoque { get; set; }

    public TipoAjusteCadastro? TipoAjusteCadastro { get; set; }
}
