namespace Shared.Models.Masters
{
    public class Customer : AuditableEntity
    {
        public string? CustCode { get; set; }
        public string? CustomerName { get; set; }
        public bool? Active { get; set; }
        public string? GST { get; set; }
        public string? TIN { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PinCode { get; set; }
        public string? Email { get; set; }
        public string? ContactNo { get; set; }
        public string? ContactPerson { get; set; }
        public bool? EVModel { get; set; }
        public string? Remarks { get; set; }
    }
}
