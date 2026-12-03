using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class CartOperationConfiguration : IEntityTypeConfiguration<CartOperation>
{
    public void Configure(EntityTypeBuilder<CartOperation> builder)
    {
        builder.HasKey(x => new { x.CartId, x.OperationId });

        builder.Property(x => x.OperationId)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.RequestFingerprint)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.Outcome)
            .IsRequired();

        builder.HasOne(x => x.Cart)
            .WithMany(c => c.Operations)
            .HasForeignKey(x => x.CartId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
