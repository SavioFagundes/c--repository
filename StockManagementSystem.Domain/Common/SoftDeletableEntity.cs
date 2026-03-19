namespace StockManagementSystem.Domain.Common;

public abstract class SoftDeletableEntity : AuditableEntity
{
    public bool SoftDelete { get; set; }
}
