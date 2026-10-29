using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Entities;

namespace Infrastructure.Config;


public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethods>
{
    public void Configure(EntityTypeBuilder<DeliveryMethods> builder)
    {
        builder.Property(dm => dm.Price).HasColumnType("decimal(18,2)");
    }
}