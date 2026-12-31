namespace Shared.Models.Admin
{
    public class Unit : AuditableEntity
    {
        public string? UnitCode { get; set; } = string.Empty;
        public string? UnitName { get; set; } = string.Empty;
        public Guid? OrgId { get; set; }
        public string? AddressL1 { get; set; }
        public string? AddressL2 { get; set; }
        public string? Remarks { get; set; }
        public string? Pincode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? TimeZone { get; set; }

    }
}