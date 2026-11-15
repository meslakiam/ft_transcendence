using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.BuyerId, x.CheckoutId }).IsUnique();
        builder.HasIndex(x => new { x.BuyerId, x.CreatedAt });

        builder.HasOne(x => x.Buyer)
            .WithMany()
            .HasForeignKey(x => x.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.BuyerId).IsRequired();
        builder.Property(x => x.DeliveryMethodName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.DeliveryPrice).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Subtotal).HasColumnType("decimal(18,2)");
        builder.Property(x => x.PaymentIntentId).HasMaxLength(255);

        builder.OwnsOne(x => x.ShippingAddress, address =>
        {
            address.Property(a => a.FullName).HasMaxLength(200).IsRequired();
            address.Property(a => a.Line1).HasMaxLength(200).IsRequired();
            address.Property(a => a.Line2).HasMaxLength(200);
            address.Property(a => a.City).HasMaxLength(100).IsRequired();
            address.Property(a => a.State).HasMaxLength(100).IsRequired();
            address.Property(a => a.PostalCode).HasMaxLength(30).IsRequired();
            address.Property(a => a.Country).HasMaxLength(100).IsRequired();
        });
        builder.Navigation(x => x.ShippingAddress).IsRequired();

        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
