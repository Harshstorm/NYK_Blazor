namespace Shared.Models.Admin
{

    public class RoleModuleItem
    {
        public Guid ModuleId { get; set; }
        public Guid RoleId { get; set; }
    }

    public class Menu: AuditableEntity
    {
        public Guid? ModuleId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Icon { get; set; }
        public int? Assigned { get; set; }
        public string? Route { get; set; } = string.Empty;
        public Guid? RoleId { get; set; }
        public List<RoleModuleItem>? Modules { get; set; }

    }
}