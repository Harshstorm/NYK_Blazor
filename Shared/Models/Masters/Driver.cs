using System;

namespace Shared.Models.Masters
{
    public class Driver : AuditableEntity
    {
        public string? DriverCode { get; set; }
        public string? DriverName { get; set; }
        public string? Contact { get; set; }
        public string? License { get; set; }
        public string? Aadhaar { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public bool? IsActive { get; set; }
        public string? DriverType { get; set; }
        public DateTime? LicenseValidity { get; set; }
        public DateTime? PortPassValidity { get; set; }
        public string? Depots { get; set; }
        public string? Remarks { get; set; }
    }
}
