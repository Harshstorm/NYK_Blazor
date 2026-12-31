namespace Shared.Models.Masters
{
    public class VehicleModel : AuditableEntity
    {
        public string? ModelCode { get; set; }
        public string? ModelName { get; set; }
        public Guid? CustomerId { get; set; }
        public string? ModelDescription { get; set; }
        public bool? EVModel { get; set; }
        public string? Remarks { get; set; }
        public string? CustomerName { get; set; } // read-only, comes from JOIN 
    }
}
