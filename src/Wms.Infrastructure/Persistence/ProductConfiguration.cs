using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wms.Domain.Entities;

namespace Wms.Infrastructure.Persistence
{
    public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Sku)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(p => p.Sku);

            builder.ComplexProperty(p => p.Size, size =>
            {
                size.Property(s => s.WidthCm).HasColumnName("WidthCm");
                size.Property(s => s.HeightCm).HasColumnName("HeightCm");
                size.Property(s => s.DepthCm).HasColumnName("DepthCm");
            });

            
        }
    }
}
