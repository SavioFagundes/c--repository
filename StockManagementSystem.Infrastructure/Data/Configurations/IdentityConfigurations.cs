using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockManagementSystem.Domain.Entities;

namespace StockManagementSystem.Infrastructure.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(user => user.NomeCompleto).HasMaxLength(200).IsRequired();
        builder.Property(user => user.UserName).HasMaxLength(150);
        builder.Property(user => user.Email).HasMaxLength(150);
    }
}

public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.Property(role => role.Descricao).HasMaxLength(250);
    }
}
