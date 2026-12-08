using Microsoft.EntityFrameworkCore;
using Wms.Domain.Entities;

namespace Wms.Infrastructure.Persistence
{
    public sealed class WmsDbContext(DbContextOptions<WmsDbContext> options) : DbContext(options)
    {
        public DbSet<WarehouseSlot> Slots => Set<WarehouseSlot>();
        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(WmsDbContext).Assembly);
        }
    }
}
