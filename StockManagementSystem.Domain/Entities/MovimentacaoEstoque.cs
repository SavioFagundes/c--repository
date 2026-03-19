using StockManagementSystem.Domain.Common;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Domain.Entities;

public class MovimentacaoEstoque : AuditableEntity
{
    public Guid ProdutoId { get; set; }

    public TipoMovimentacaoEstoque TipoMovimentacao { get; set; }

    public Guid? LocalizacaoOrigemId { get; set; }

    public Guid? LocalizacaoDestinoId { get; set; }

    public decimal Quantidade { get; set; }

    public DateTime DataMovimentacao { get; set; } = DateTime.UtcNow;

    public Guid UsuarioResponsavelId { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public string? DocumentoReferencia { get; set; }

    public string? Observacao { get; set; }

    public Guid? MotivoMovimentacaoId { get; set; }

    public Guid? InventarioEstoqueId { get; set; }

    public Guid? TipoAjusteCadastroId { get; set; }

    public DateTime? DataValidade { get; set; }

    public bool ExigiuAprovacao { get; set; }

    public bool Aprovado { get; set; } = true;

    public Produto? Produto { get; set; }

    public LocalizacaoEstoque? LocalizacaoOrigem { get; set; }

    public LocalizacaoEstoque? LocalizacaoDestino { get; set; }

    public ApplicationUser? UsuarioResponsavel { get; set; }

    public InventarioEstoque? InventarioEstoque { get; set; }

    public MotivoMovimentacao? MotivoMovimentacaoCadastro { get; set; }

    public TipoAjusteCadastro? TipoAjusteCadastro { get; set; }
}
