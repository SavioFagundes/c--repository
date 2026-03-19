using System.ComponentModel.DataAnnotations.Schema;
using StockManagementSystem.Domain.Common;

namespace StockManagementSystem.Domain.Entities;

public class ProdutoEstoque : AuditableEntity
{
    public Guid ProdutoId { get; set; }

    public Guid LocalizacaoEstoqueId { get; set; }

    public decimal QuantidadeAtual { get; set; }

    public decimal QuantidadeReservada { get; set; }

    public DateTime? UltimaMovimentacaoEm { get; set; }

    [NotMapped]
    public decimal QuantidadeDisponivel => QuantidadeAtual - QuantidadeReservada;

    public Produto? Produto { get; set; }

    public LocalizacaoEstoque? LocalizacaoEstoque { get; set; }
}
