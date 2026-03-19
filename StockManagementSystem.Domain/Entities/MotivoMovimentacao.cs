using StockManagementSystem.Domain.Common;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Domain.Entities;

public class MotivoMovimentacao : AuditableEntity
{
    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public TipoMovimentacaoEstoque TipoMovimentacao { get; set; }

    public bool Critico { get; set; }

    public bool RequerDocumentoReferencia { get; set; }

    public bool Ativo { get; set; } = true;
}
