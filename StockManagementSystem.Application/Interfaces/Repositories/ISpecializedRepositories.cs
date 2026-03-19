using StockManagementSystem.Domain.Entities;

namespace StockManagementSystem.Application.Interfaces.Repositories;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<Produto?> GetDetalhadoAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IProdutoEstoqueRepository : IRepository<ProdutoEstoque>
{
    Task<ProdutoEstoque?> ObterPorProdutoELocalizacaoAsync(Guid produtoId, Guid localizacaoId, CancellationToken cancellationToken = default);
}

public interface IMovimentacaoRepository : IRepository<MovimentacaoEstoque>
{
}

public interface IInventarioRepository : IRepository<InventarioEstoque>
{
    Task<InventarioEstoque?> GetDetalhadoAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IInventarioItemRepository : IRepository<InventarioItem>
{
    Task<InventarioItem?> ObterPorChavesAsync(Guid inventarioId, Guid produtoId, Guid localizacaoId, CancellationToken cancellationToken = default);
}

public interface IParametroSistemaRepository : IRepository<ParametroSistema>
{
    Task<ParametroSistema> ObterAtivoAsync(CancellationToken cancellationToken = default);
}

public interface IAuditRepository : IRepository<AuditoriaSistema>
{
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);
}
