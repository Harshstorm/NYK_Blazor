namespace Shared.Models.Masters
{
    public class Transporter : AuditableEntity
    {
        public string? TransporterCode { get; set; }
        public string? TransporterName { get; set; }
        public string? ShortName { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public string? Address { get; set; }
        public string? PersonInCharge { get; set; }
        public string? Remarks { get; set; }
    }
}
