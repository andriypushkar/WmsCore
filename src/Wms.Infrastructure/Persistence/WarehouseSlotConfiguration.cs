using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wms.Domain.Entities;

namespace Wms.Infrastructure.Persistence
{
    public sealed class WarehouseSlotConfiguration : IEntityTypeConfiguration<WarehouseSlot>
    {
        public void Configure(EntityTypeBuilder<WarehouseSlot> builder)
        {
            builder.ToTable("WarehouseSlots");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.SlotCode)
                .HasMaxLength(30)
                .IsRequired();

            builder.HasIndex(s => s.SlotCode)
                .IsUnique();

            // Optimistic concurrency check on Version
            builder.Property(s => s.Version)
                .IsConcurrencyToken();

            builder.HasMany(s => s.StoredProducts)
                .WithOne()
                .HasForeignKey("WarehouseSlotId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(s => s.StoredProducts)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

        }
    }
}
