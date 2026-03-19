using StockManagementSystem.Domain.Common;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Domain.Entities;

public class TipoAjusteCadastro : AuditableEntity
{
    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public TipoAjusteEstoque Natureza { get; set; }

    public bool ExigeJustificativa { get; set; }

    public bool RequerAprovacaoGestor { get; set; }

    public bool Ativo { get; set; } = true;
}
