using Wms.Domain.Entities;

namespace Wms.Application.Interfaces
{
    public interface IWarehouseSlotStore
    {
        Task<IReadOnlyList<WarehouseSlot>> GetAllWarehouseSlotsAsync(
            CancellationToken ct = default);
        Task<WarehouseSlot?> FindSlotAsync(
            string slotCode, 
            CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
