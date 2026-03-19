using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.DTOs;
using StockManagementSystem.Domain.Enums;

namespace StockManagementSystem.Application.Interfaces.Services;

public interface IEstoqueService
{
    Task<PagedResult<StockBalanceItemDto>> GetPagedAsync(string? termo, Guid? categoriaId, Guid? localizacaoId, bool? apenasBaixo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
}

public interface IMovimentacaoEstoqueService
{
    Task<PagedResult<MovementListItemDto>> GetPagedAsync(DateTime? dataInicio, DateTime? dataFim, Guid? produtoId, Guid? localizacaoId, string? usuario, string? tipoMovimentacao, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult> RegistrarAsync(CreateMovementCommand command, CancellationToken cancellationToken = default);
}

public interface IInventarioService
{
    Task<PagedResult<InventoryListItemDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<Guid>> AbrirAsync(CreateInventoryCommand command, CancellationToken cancellationToken = default);
    Task<ServiceResult> RegistrarContagemAsync(CountInventoryItemCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult> FinalizarAsync(FinalizeInventoryCommand command, CancellationToken cancellationToken = default);
    Task<InventoryDetailsDto?> GetDetalhesAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(DateTime? dataInicio, DateTime? dataFim, CancellationToken cancellationToken = default);
}

public interface IRelatorioService
{
    Task<ReportResultDto> GerarAsync(ReportFilterCommand command, CancellationToken cancellationToken = default);
}

public interface IAuditoriaService
{
    Task RegistrarAsync(Guid? usuarioId, string entidade, string registroId, string resumo, TipoAcaoAuditoria acao, CancellationToken cancellationToken = default);
    Task<PagedResult<AuditLogDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
}
