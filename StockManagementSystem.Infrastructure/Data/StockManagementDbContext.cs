using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Domain.Common;
using StockManagementSystem.Domain.Entities;

namespace StockManagementSystem.Infrastructure.Data;

public class StockManagementDbContext(DbContextOptions<StockManagementDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<UnidadeMedida> UnidadesMedida => Set<UnidadeMedida>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<LocalizacaoEstoque> LocalizacoesEstoque => Set<LocalizacaoEstoque>();
    public DbSet<MotivoMovimentacao> MotivosMovimentacao => Set<MotivoMovimentacao>();
    public DbSet<TipoAjusteCadastro> TiposAjusteCadastro => Set<TipoAjusteCadastro>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<ProdutoEstoque> ProdutosEstoque => Set<ProdutoEstoque>();
    public DbSet<MovimentacaoEstoque> MovimentacoesEstoque => Set<MovimentacaoEstoque>();
    public DbSet<InventarioEstoque> InventariosEstoque => Set<InventarioEstoque>();
    public DbSet<InventarioItem> InventarioItens => Set<InventarioItem>();
    public DbSet<ParametroSistema> ParametrosSistema => Set<ParametroSistema>();
    public DbSet<AuditoriaSistema> AuditoriasSistema => Set<AuditoriaSistema>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(StockManagementDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInfo()
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.DataCriacao = DateTime.UtcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.DataAtualizacao = DateTime.UtcNow;
            }
        }
    }
}
