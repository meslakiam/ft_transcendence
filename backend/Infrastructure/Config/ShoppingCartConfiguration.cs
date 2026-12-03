using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class ShoppingCartConfiguration : IEntityTypeConfiguration<ShoppingCart>
{
    public void Configure(EntityTypeBuilder<ShoppingCart> builder)
    {
        builder.Property(x => x.OwnerKind)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.OwnerId)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.DisplayedDataHash)
            .HasMaxLength(64);

        builder.Property(x => x.CachedViewJson)
            .IsRequired(false);

        builder.HasIndex(x => new { x.OwnerKind, x.OwnerId })
            .IsUnique();

        builder.HasOne(x => x.DeliveryMethod)
            .WithMany()
            .HasForeignKey(x => x.DeliveryMethodId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
