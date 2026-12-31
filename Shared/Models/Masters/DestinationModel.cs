using System.ComponentModel.DataAnnotations;

namespace Shared.Models.Masters
{
    public class DestinationModel : AuditableEntity
    {

        public string? Destination { get; set; }

        public string? DestinationCode { get; set; }

        public string? Country { get; set; }

        public string? State { get; set; }

        public string? City { get; set; }

        public string? Remarks { get; set; }

    }
}
