using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockManagementSystem.Domain.Entities;

namespace StockManagementSystem.Infrastructure.Data.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");
        builder.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Descricao).HasMaxLength(400);
        builder.HasIndex(x => x.Nome).IsUnique();
        builder.HasQueryFilter(x => !x.SoftDelete);
    }
}

public class UnidadeMedidaConfiguration : IEntityTypeConfiguration<UnidadeMedida>
{
    public void Configure(EntityTypeBuilder<UnidadeMedida> builder)
    {
        builder.ToTable("UnidadesMedida");
        builder.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Sigla).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Descricao).HasMaxLength(300);
        builder.HasIndex(x => x.Sigla).IsUnique();
    }
}

public class FornecedorConfiguration : IEntityTypeConfiguration<Fornecedor>
{
    public void Configure(EntityTypeBuilder<Fornecedor> builder)
    {
        builder.ToTable("Fornecedores");
        builder.Property(x => x.RazaoSocial).HasMaxLength(180).IsRequired();
        builder.Property(x => x.NomeFantasia).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Cnpj).HasMaxLength(18).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Telefone).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Cnpj).IsUnique();
        builder.HasQueryFilter(x => !x.SoftDelete);
    }
}

public class LocalizacaoEstoqueConfiguration : IEntityTypeConfiguration<LocalizacaoEstoque>
{
    public void Configure(EntityTypeBuilder<LocalizacaoEstoque> builder)
    {
        builder.ToTable("LocalizacoesEstoque");
        builder.Property(x => x.Nome).HasMaxLength(140).IsRequired();
        builder.Property(x => x.Codigo).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Descricao).HasMaxLength(300);
        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}

public class MotivoMovimentacaoConfiguration : IEntityTypeConfiguration<MotivoMovimentacao>
{
    public void Configure(EntityTypeBuilder<MotivoMovimentacao> builder)
    {
        builder.ToTable("MotivosMovimentacao");
        builder.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Descricao).HasMaxLength(400);
        builder.HasIndex(x => new { x.Nome, x.TipoMovimentacao }).IsUnique();
    }
}

public class TipoAjusteCadastroConfiguration : IEntityTypeConfiguration<TipoAjusteCadastro>
{
    public void Configure(EntityTypeBuilder<TipoAjusteCadastro> builder)
    {
        builder.ToTable("TiposAjusteCadastro");
        builder.Property(x => x.Nome).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Descricao).HasMaxLength(400);
        builder.HasIndex(x => x.Nome).IsUnique();
    }
}

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");
        builder.Property(x => x.Nome).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Descricao).HasMaxLength(600);
        builder.Property(x => x.CodigoInterno).HasMaxLength(50).IsRequired();
        builder.Property(x => x.SKU).HasMaxLength(80).IsRequired();
        builder.Property(x => x.CodigoBarras).HasMaxLength(50);
        builder.Property(x => x.QuantidadeMinima).HasPrecision(18, 2);
        builder.Property(x => x.QuantidadeMaxima).HasPrecision(18, 2);
        builder.Property(x => x.EstoqueIdeal).HasPrecision(18, 2);
        builder.HasIndex(x => x.CodigoInterno).IsUnique();
        builder.HasIndex(x => x.SKU).IsUnique();
        builder.HasQueryFilter(x => !x.SoftDelete);
        builder.HasOne(x => x.Categoria).WithMany(x => x.Produtos).HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.UnidadeMedida).WithMany(x => x.Produtos).HasForeignKey(x => x.UnidadeMedidaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FornecedorPrincipal).WithMany(x => x.ProdutosPrincipais).HasForeignKey(x => x.FornecedorPrincipalId).OnDelete(DeleteBehavior.Restrict);
    }
}
