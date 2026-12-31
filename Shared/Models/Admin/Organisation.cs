namespace Shared.Models
{
    public class Organisation : AuditableEntity
    {
        public string? OrgCode { get; set; }
        public string? OrgName { get; set; }
        public string? AddressL1 { get; set; }
        public string? AddressL2 { get; set; }
        public string? Remarks { get; set; }
        public string? Mobile { get; set; }
        public string? LandLine { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? Pincode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? GST { get; set; }
        public string? HSN_Code { get; set; }
        
    }
}