namespace Shared.Models.Masters
{
    public class Vessel : AuditableEntity
    {
        public string? VesselName { get; set; }
        public string? ShortName { get; set; }
        public string? IMONumber { get; set; }
        public int? FlagCountry { get; set; }
        public string? VesselType { get; set; }
        public string? Remarks { get; set; }
        public string? ShippingLineName { get; set; }
        public Guid? ShippingLine { get; set; }
    }
}
