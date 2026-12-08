using Microsoft.EntityFrameworkCore;
using Wms.Application.Interfaces;
using Wms.Domain.Entities;

namespace Wms.Infrastructure.Persistence
{
    public sealed class EfWarehouseSlotStore(WmsDbContext dbContext) : IWarehouseSlotStore
    {
        public async Task<WarehouseSlot?> FindSlotAsync(string slotCode, CancellationToken ct = default)
        {
            return await dbContext.Slots
                .Include(s => s.StoredProducts)
                .FirstOrDefaultAsync(s => s.SlotCode == slotCode, ct);
        }

        public async Task<IReadOnlyList<WarehouseSlot>> GetAllWarehouseSlotsAsync(CancellationToken ct = default)
        {
            return await dbContext.Slots
                .AsNoTracking()
                .Include(s => s.StoredProducts)
                .ToListAsync(ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
