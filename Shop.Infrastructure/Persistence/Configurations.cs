using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Entities;

namespace Shop.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(250).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();

        b.Property(x => x.Price).HasColumnType("decimal(18,0)");
        b.Property(x => x.DiscountPrice).HasColumnType("decimal(18,0)");

        b.HasOne(x => x.Category)
         .WithMany(x => x.Products)
         .HasForeignKey(x => x.CategoryId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(x => x.Images)
         .WithOne(x => x.Product)
         .HasForeignKey(x => x.ProductId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}