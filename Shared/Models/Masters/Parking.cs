namespace Shared.Models.Masters
{
    public class Parking : AuditableEntity
    {

        public Guid? @ClusterId  { get; set; }
        public Guid? @StageId  { get; set; }
        public Guid? @ZoneId  { get; set; }
        public Guid? @BayId  { get; set; }
        public Guid? @SlotId  { get; set; }
        public string? @StageName  { get; set; }
        public string? @ZoneName  { get; set; }
        public string? @BayName  { get; set; }
        public string? @SlotName  { get; set; }
        public string? @Remarks  { get; set; }
        public bool? @Active  { get; set; }

    }
}
