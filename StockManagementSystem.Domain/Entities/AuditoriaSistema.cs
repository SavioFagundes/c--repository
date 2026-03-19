using StockManagementSystem.Domain.Common;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Domain.Entities;

public class AuditoriaSistema : BaseEntity
{
    public Guid? UsuarioId { get; set; }

    public TipoAcaoAuditoria Acao { get; set; }

    public string Entidade { get; set; } = string.Empty;

    public string RegistroId { get; set; } = string.Empty;

    public DateTime DataAcao { get; set; } = DateTime.UtcNow;

    public string ResumoAlteracao { get; set; } = string.Empty;

    public ApplicationUser? Usuario { get; set; }
}
