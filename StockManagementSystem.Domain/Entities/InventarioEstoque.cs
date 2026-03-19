using StockManagementSystem.Domain.Common;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Domain.Entities;

public class InventarioEstoque : AuditableEntity
{
    public string Nome { get; set; } = string.Empty;

    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;

    public DateTime? DataFechamento { get; set; }

    public StatusInventario Status { get; set; } = StatusInventario.Aberto;

    public Guid UsuarioResponsavelId { get; set; }

    public string? Observacao { get; set; }

    public bool RequerAprovacaoGestor { get; set; }

    public ApplicationUser? UsuarioResponsavel { get; set; }

    public ICollection<InventarioItem> Itens { get; set; } = new List<InventarioItem>();
}
