using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Afmis.Domain.Entities;

namespace Afmis.Infrastructrure.Persistence.SQLServer.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").IsRequired().HasColumnType("int").UseIdentityColumn();
        builder.Property(prop => prop.Name).HasColumnName("product_name").HasMaxLength(255).IsRequired().HasColumnType("nvarchar(255)");
        builder.Property(p => p.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
    }
}