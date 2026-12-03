using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Config;

public class CartPendingEventConfiguration : IEntityTypeConfiguration<CartPendingEvent>
{
    public void Configure(EntityTypeBuilder<CartPendingEvent> builder)
    {
        builder.Property(x => x.EventType)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Payload)
            .IsRequired();

        builder.HasOne(x => x.Cart)
            .WithMany(c => c.PendingEvents)
            .HasForeignKey(x => x.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.PublishedAt, x.CreatedAt });

        builder.HasIndex(x => new { x.CartId, x.Revision });
    }
}
