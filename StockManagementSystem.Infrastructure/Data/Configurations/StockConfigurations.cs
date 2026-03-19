using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockManagementSystem.Domain.Entities;

namespace StockManagementSystem.Infrastructure.Data.Configurations;

public class ProdutoEstoqueConfiguration : IEntityTypeConfiguration<ProdutoEstoque>
{
    public void Configure(EntityTypeBuilder<ProdutoEstoque> builder)
    {
        builder.ToTable("ProdutosEstoque");
        builder.Property(x => x.QuantidadeAtual).HasPrecision(18, 2);
        builder.Property(x => x.QuantidadeReservada).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.ProdutoId, x.LocalizacaoEstoqueId }).IsUnique();
        builder.HasOne(x => x.Produto).WithMany(x => x.Estoques).HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.LocalizacaoEstoque).WithMany(x => x.Estoques).HasForeignKey(x => x.LocalizacaoEstoqueId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(x => x.QuantidadeDisponivel);
    }
}

public class MovimentacaoEstoqueConfiguration : IEntityTypeConfiguration<MovimentacaoEstoque>
{
    public void Configure(EntityTypeBuilder<MovimentacaoEstoque> builder)
    {
        builder.ToTable("MovimentacoesEstoque");
        builder.Property(x => x.Quantidade).HasPrecision(18, 2);
        builder.Property(x => x.Motivo).HasMaxLength(160).IsRequired();
        builder.Property(x => x.DocumentoReferencia).HasMaxLength(80);
        builder.Property(x => x.Observacao).HasMaxLength(600);
        builder.HasIndex(x => x.DataMovimentacao);
        builder.HasOne(x => x.Produto).WithMany(x => x.Movimentacoes).HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.LocalizacaoOrigem).WithMany().HasForeignKey(x => x.LocalizacaoOrigemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.LocalizacaoDestino).WithMany().HasForeignKey(x => x.LocalizacaoDestinoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.UsuarioResponsavel).WithMany(x => x.MovimentacoesResponsaveis).HasForeignKey(x => x.UsuarioResponsavelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.InventarioEstoque).WithMany().HasForeignKey(x => x.InventarioEstoqueId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.MotivoMovimentacaoCadastro).WithMany().HasForeignKey(x => x.MotivoMovimentacaoId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.TipoAjusteCadastro).WithMany().HasForeignKey(x => x.TipoAjusteCadastroId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class InventarioEstoqueConfiguration : IEntityTypeConfiguration<InventarioEstoque>
{
    public void Configure(EntityTypeBuilder<InventarioEstoque> builder)
    {
        builder.ToTable("InventariosEstoque");
        builder.Property(x => x.Nome).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Observacao).HasMaxLength(600);
        builder.HasIndex(x => x.DataAbertura);
        builder.HasOne(x => x.UsuarioResponsavel).WithMany(x => x.InventariosResponsaveis).HasForeignKey(x => x.UsuarioResponsavelId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class InventarioItemConfiguration : IEntityTypeConfiguration<InventarioItem>
{
    public void Configure(EntityTypeBuilder<InventarioItem> builder)
    {
        builder.ToTable("InventarioItens");
        builder.Property(x => x.QuantidadeSistema).HasPrecision(18, 2);
        builder.Property(x => x.QuantidadeContada).HasPrecision(18, 2);
        builder.Property(x => x.MotivoAjuste).HasMaxLength(500);
        builder.HasIndex(x => new { x.InventarioEstoqueId, x.ProdutoId, x.LocalizacaoEstoqueId }).IsUnique();
        builder.HasOne(x => x.InventarioEstoque).WithMany(x => x.Itens).HasForeignKey(x => x.InventarioEstoqueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Produto).WithMany(x => x.InventarioItens).HasForeignKey(x => x.ProdutoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.LocalizacaoEstoque).WithMany().HasForeignKey(x => x.LocalizacaoEstoqueId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.TipoAjusteCadastro).WithMany().HasForeignKey(x => x.TipoAjusteCadastroId).OnDelete(DeleteBehavior.SetNull);
        builder.Ignore(x => x.Divergencia);
    }
}

public class ParametroSistemaConfiguration : IEntityTypeConfiguration<ParametroSistema>
{
    public void Configure(EntityTypeBuilder<ParametroSistema> builder)
    {
        builder.ToTable("ParametrosSistema");
        builder.Property(x => x.LimiteAjusteSemAprovacao).HasPrecision(18, 2);
    }
}

public class AuditoriaSistemaConfiguration : IEntityTypeConfiguration<AuditoriaSistema>
{
    public void Configure(EntityTypeBuilder<AuditoriaSistema> builder)
    {
        builder.ToTable("AuditoriasSistema");
        builder.Property(x => x.Entidade).HasMaxLength(120).IsRequired();
        builder.Property(x => x.RegistroId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ResumoAlteracao).HasMaxLength(1000).IsRequired();
        builder.HasIndex(x => x.DataAcao);
        builder.HasOne(x => x.Usuario).WithMany(x => x.Auditorias).HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.SetNull);
    }
}
