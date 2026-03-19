using StockManagementSystem.Application.Commands;
using StockManagementSystem.Application.DTOs;

namespace StockManagementSystem.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<PagedResult<CategoryListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<CategoryListItemDto>> SaveAsync(SaveCategoryCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult> ToggleStatusAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<CategoryListItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default);
}

public interface IFornecedorService
{
    Task<PagedResult<SupplierListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<SupplierListItemDto>> SaveAsync(SaveSupplierCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult> ToggleStatusAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<SupplierListItemDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default);
}

public interface IUnidadeMedidaService
{
    Task<PagedResult<UnitListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<UnitListItemDto>> SaveAsync(SaveUnitCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult<UnitListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default);
}

public interface ILocalizacaoEstoqueService
{
    Task<PagedResult<LocationListItemDto>> GetPagedAsync(string? termo, bool? ativo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<LocationListItemDto>> SaveAsync(SaveLocationCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult<LocationListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default);
}

public interface IMotivoMovimentacaoService
{
    Task<PagedResult<MovementReasonListItemDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<MovementReasonListItemDto>> SaveAsync(SaveMovementReasonCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult<MovementReasonListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LookupDto>> GetByTypeAsync(string tipoMovimentacao, CancellationToken cancellationToken = default);
}

public interface ITipoAjusteService
{
    Task<PagedResult<AdjustmentTypeListItemDto>> GetPagedAsync(string? termo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdjustmentTypeListItemDto>> SaveAsync(SaveAdjustmentTypeCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult<AdjustmentTypeListItemDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LookupDto>> GetActiveAsync(CancellationToken cancellationToken = default);
}

public interface IProdutoService
{
    Task<PagedResult<ProductListItemDto>> GetPagedAsync(string? termo, Guid? categoriaId, bool? ativo, bool? estoqueBaixo, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProductFormDto?>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProductFormDto>> SaveAsync(SaveProductCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ServiceResult> ToggleStatusAsync(Guid id, Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<LookupDto>> GetActiveLookupAsync(CancellationToken cancellationToken = default);
}

public interface IParametroSistemaService
{
    Task<SaveSystemParametersCommand> GetAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveAsync(SaveSystemParametersCommand command, Guid usuarioId, CancellationToken cancellationToken = default);
}
