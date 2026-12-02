using Wms.Domain.Entities;

namespace Wms.Api.Storage
{
    public interface IWarehouseSlotStore
    {
        Task<IReadOnlyList<WarehouseSlot>> GetAllWarehouseSlotsAsync(CancellationToken ct = default);
        Task<WarehouseSlot?> FindSlotAsync(string slotCode, CancellationToken ct = default);
    }
}
