using System.ComponentModel.DataAnnotations;

namespace Shared.Models
{
    public class Raw_Punch_Data
    {

        public int? id { get; set; }
        public string? emp_code { get; set; }
        public DateTime? PunchDate { get; set; }
        public TimeSpan? PunchTime { get; set; }
        public int? DeviceId { get; set; }
        public string? DeviceAlias { get; set; }
    }


}