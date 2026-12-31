namespace Shared.Models.Masters
{
    public class VehicleVariant : AuditableEntity
    {
        public Guid? ModelId { get; set; }
        public string? Variant { get; set; }
        public string? Weight { get; set; }
        public string? Remarks { get; set; }
        public string? ModelName { get; set; }
        public string? CustomerName { get; set; }
    }
}
