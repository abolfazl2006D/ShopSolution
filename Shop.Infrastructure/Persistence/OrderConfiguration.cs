using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Entities;

namespace Shop.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.Property(x => x.SubTotal).HasColumnType("decimal(18,0)");
        b.Property(x => x.ShippingCost).HasColumnType("decimal(18,0)");
        b.Property(x => x.DiscountAmount).HasColumnType("decimal(18,0)");
        b.Property(x => x.Total).HasColumnType("decimal(18,0)");
        b.HasIndex(x => x.OrderNumber).IsUnique();

        b.HasOne(x => x.User)
         .WithMany(x => x.Orders)
         .HasForeignKey(x => x.UserId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(x => x.Items)
         .WithOne(x => x.Order)
         .HasForeignKey(x => x.OrderId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}