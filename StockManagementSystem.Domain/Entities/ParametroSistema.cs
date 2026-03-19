using StockManagementSystem.Domain.Common;

namespace StockManagementSystem.Domain.Entities;

public class ParametroSistema : AuditableEntity
{
    public decimal LimiteAjusteSemAprovacao { get; set; }

    public int DiasSemMovimentacaoParaAlerta { get; set; }

    public bool PermitirMovimentacaoProdutoInativo { get; set; }

    public bool ExigirJustificativaEmAjuste { get; set; }

    public bool Ativo { get; set; } = true;
}
