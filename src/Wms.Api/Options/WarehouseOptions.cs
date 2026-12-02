namespace Wms.Api.Options
{
    public sealed class WarehouseOptions
    {
        public const string SectionName = "Warehouse";

        public required string WarehouseName { get; init; }
        public double DefaultMaxWeightKg { get; init; }
        public double DefaultMaxVolumeCm3 { get; init; }
    }
}
