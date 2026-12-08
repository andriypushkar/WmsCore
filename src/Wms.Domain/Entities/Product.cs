using Wms.Domain.ValueObjects;

namespace Wms.Domain.Entities
{
    public record class Product
    {
        public Guid Id { get; private set; }
        public required string Sku { get; init; }
        public required string Name { get; init; }
        public required double WeightKg { get; init; }
        public required Dimensions Size {  get; init; }
        public string? Description { get; init; }

        // Needed for EF Core materialization
        public Product() { }
    }
}
