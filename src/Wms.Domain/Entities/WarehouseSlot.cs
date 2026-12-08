
using Wms.Domain.Enums;

namespace Wms.Domain.Entities
{
    public class WarehouseSlot
    {
        public Guid Id { get; private set; }
        public required string SlotCode { get; init; }
        public required double MaxWeightKg { get; init; }
        public required double MaxVolumeCm3 { get; init; }
        public SlotStatus Status { get; private set; } = SlotStatus.Available;
        public int Version { get; private set; }

        // Needed for EF Core materialization
        public WarehouseSlot() { }
 
        private readonly List<Product> _storedProducts = [];
        public IReadOnlyCollection<Product> StoredProducts => _storedProducts.AsReadOnly();

        public double CurrentWeightKg => _storedProducts.Sum(x => x.WeightKg);
        public double CurrentVolumeCm3 => _storedProducts.Sum(x => x.Size.VolumeCm3);
        public bool CanFit(Product product) =>
            (Status, product.WeightKg + CurrentWeightKg <= MaxWeightKg , product.Size.VolumeCm3 + CurrentVolumeCm3 <= MaxVolumeCm3) switch
            {
                (SlotStatus.Available, true, true) => true,
                _ => false
            };

        public bool TryPlaceProduct(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            if (!CanFit(product))
            {
                return false;
            }

            _storedProducts.Add(product);
            Version++;

            const double Tolerance = 1e-9;
            
            if ((CurrentWeightKg >= MaxWeightKg - Tolerance) 
                || (CurrentVolumeCm3 >= MaxVolumeCm3 - Tolerance)
                )
            {
                Status = SlotStatus.Occupied;
            }

            return true;
        }

    }
}
