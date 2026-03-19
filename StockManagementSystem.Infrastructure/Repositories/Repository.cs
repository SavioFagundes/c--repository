using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Application.Interfaces.Repositories;
using StockManagementSystem.Domain.Common;
using StockManagementSystem.Domain.Entities;
using StockManagementSystem.Infrastructure.Data;

namespace StockManagementSystem.Infrastructure.Repositories;

public class Repository<TEntity>(StockManagementDbContext context) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly StockManagementDbContext Context = context;
    protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();

    public IQueryable<TEntity> Query(bool asNoTracking = true)
    {
        return asNoTracking ? DbSet.AsNoTracking() : DbSet;
    }

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await DbSet.AnyAsync(predicate, cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        var entry = Context.Entry(entity);
        if (entry.State == EntityState.Detached)
        {
            DbSet.Update(entity);
            return;
        }

        if (entry.State != EntityState.Added)
        {
            entry.State = EntityState.Modified;
        }
    }
}

public class ProdutoRepository(StockManagementDbContext context) : Repository<Produto>(context), IProdutoRepository
{
    public async Task<Produto?> GetDetalhadoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Include(x => x.Categoria)
            .Include(x => x.UnidadeMedida)
            .Include(x => x.FornecedorPrincipal)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}

public class ProdutoEstoqueRepository(StockManagementDbContext context) : Repository<ProdutoEstoque>(context), IProdutoEstoqueRepository
{
    public async Task<ProdutoEstoque?> ObterPorProdutoELocalizacaoAsync(Guid produtoId, Guid localizacaoId, CancellationToken cancellationToken = default)
    {
        return await Context.ProdutosEstoque
            .FirstOrDefaultAsync(x => x.ProdutoId == produtoId && x.LocalizacaoEstoqueId == localizacaoId, cancellationToken);
    }
}

public class MovimentacaoRepository(StockManagementDbContext context) : Repository<MovimentacaoEstoque>(context), IMovimentacaoRepository
{
}

public class InventarioRepository(StockManagementDbContext context) : Repository<InventarioEstoque>(context), IInventarioRepository
{
    public async Task<InventarioEstoque?> GetDetalhadoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Context.InventariosEstoque
            .Include(x => x.UsuarioResponsavel)
            .Include(x => x.Itens)
                .ThenInclude(x => x.Produto)
            .Include(x => x.Itens)
                .ThenInclude(x => x.LocalizacaoEstoque)
            .Include(x => x.Itens)
                .ThenInclude(x => x.TipoAjusteCadastro)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}

public class InventarioItemRepository(StockManagementDbContext context) : Repository<InventarioItem>(context), IInventarioItemRepository
{
    public async Task<InventarioItem?> ObterPorChavesAsync(Guid inventarioId, Guid produtoId, Guid localizacaoId, CancellationToken cancellationToken = default)
    {
        return await Context.InventarioItens.FirstOrDefaultAsync(
            x => x.InventarioEstoqueId == inventarioId &&
                 x.ProdutoId == produtoId &&
                 x.LocalizacaoEstoqueId == localizacaoId,
            cancellationToken);
    }
}

public class ParametroSistemaRepository(StockManagementDbContext context) : Repository<ParametroSistema>(context), IParametroSistemaRepository
{
    public async Task<ParametroSistema> ObterAtivoAsync(CancellationToken cancellationToken = default)
    {
        return await Context.ParametrosSistema
            .OrderByDescending(x => x.DataCriacao)
            .FirstAsync(x => x.Ativo, cancellationToken);
    }
}

public class AuditRepository(StockManagementDbContext context) : Repository<AuditoriaSistema>(context), IAuditRepository
{
}

public class UnitOfWork(StockManagementDbContext context) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await action();
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
