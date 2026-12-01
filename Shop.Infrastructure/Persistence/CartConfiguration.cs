using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Entities;

namespace Shop.Infrastructure.Persistence.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> b)
    {
        b.HasOne(x => x.User)
         .WithOne(x => x.Cart)
         .HasForeignKey<Cart>(x => x.UserId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasMany(x => x.Items)
         .WithOne(x => x.Cart)
         .HasForeignKey(x => x.CartId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> b)
    {
        b.Property(x => x.Price).HasColumnType("decimal(18,0)");
        b.HasOne(x => x.Product)
         .WithMany()
         .HasForeignKey(x => x.ProductId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}