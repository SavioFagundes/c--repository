using Microsoft.AspNetCore.Identity;

namespace StockManagementSystem.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string NomeCompleto { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataAtualizacao { get; set; }

    public ICollection<MovimentacaoEstoque> MovimentacoesResponsaveis { get; set; } = new List<MovimentacaoEstoque>();

    public ICollection<InventarioEstoque> InventariosResponsaveis { get; set; } = new List<InventarioEstoque>();

    public ICollection<AuditoriaSistema> Auditorias { get; set; } = new List<AuditoriaSistema>();
}
