using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using Wms.Api.Options;
using Wms.Application.Interfaces;
using Wms.Domain.Entities;

namespace Wms.Api.Storage
{
    public class InMemoryWarehouseSlotStore : IWarehouseSlotStore
    {
        private readonly ConcurrentDictionary<string, WarehouseSlot> _slotStore = new(StringComparer.OrdinalIgnoreCase);
        private readonly WarehouseOptions _options;
        public InMemoryWarehouseSlotStore(IOptions<WarehouseOptions> option)
        {
            _options = option.Value;

            TryAddSlot($"{_options.WarehouseName}-01.001.001.001",
                2 * _options.DefaultMaxWeightKg,
                2 * _options.DefaultMaxVolumeCm3);
            TryAddSlot($"{_options.WarehouseName}-01.001.001.002",
                2 * _options.DefaultMaxWeightKg,
                2 * _options.DefaultMaxVolumeCm3);
            TryAddSlot($"{_options.WarehouseName}-01.001.002.001",
                _options.DefaultMaxWeightKg,
                _options.DefaultMaxVolumeCm3);
            TryAddSlot($"{_options.WarehouseName}-02.001.001.001",
                2 * _options.DefaultMaxWeightKg,
                2 * _options.DefaultMaxVolumeCm3);
            TryAddSlot($"{_options.WarehouseName}-02.001.002.001",
                _options.DefaultMaxWeightKg,
                _options.DefaultMaxVolumeCm3);
        }

        private bool TryAddSlot(string slotCode, 
            double maxWeightKg, 
            double maxVolumeCm3)
        {
            return _slotStore.TryAdd(slotCode,
                new()
                {
                    SlotCode = slotCode,
                    MaxWeightKg = maxWeightKg,
                    MaxVolumeCm3 = maxVolumeCm3
                });
        }

        public Task<WarehouseSlot?> FindSlotAsync(
            string slotCode,
            CancellationToken ct = default)
        {
            if (_slotStore.TryGetValue(slotCode, out var slot))
            {
                return Task.FromResult<WarehouseSlot?>(slot);
            }

            return Task.FromResult<WarehouseSlot?>(null);
        }
            

        public Task<IReadOnlyList<WarehouseSlot>> GetAllWarehouseSlotsAsync(CancellationToken ct = default)
        {
            //IReadOnlyList<WarehouseSlot> slots = _slotStore.Values.ToList();
            IReadOnlyList<WarehouseSlot> slots = [.. _slotStore.Values];

            return Task.FromResult(slots);

        }

        public Task SaveChangesAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
