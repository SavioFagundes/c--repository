using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.DTOs;

public record AuditLogDto(Guid Id, DateTime DataAcao, string Usuario, TipoAcaoAuditoria Acao, string Entidade, string RegistroId, string ResumoAlteracao);

public record ReportMovementDto(DateTime DataMovimentacao, string Produto, string Categoria, string? Fornecedor, string TipoMovimentacao, string? LocalizacaoOrigem, string? LocalizacaoDestino, decimal Quantidade, string UsuarioResponsavel, string Motivo);

public class ReportResultDto
{
    public IReadOnlyCollection<ReportMovementDto> Movimentacoes { get; init; } = [];

    public IReadOnlyCollection<StockBalanceItemDto> EstoquesCriticos { get; init; } = [];

    public int ProdutosInativos { get; init; }
}
