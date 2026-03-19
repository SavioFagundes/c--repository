namespace StockManagementSystem.Domain.Common;

public abstract class AuditableEntity : BaseEntity
{
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataAtualizacao { get; set; }
}
