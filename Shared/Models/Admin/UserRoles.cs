namespace Shared.Models.Admin
{
    public class UserRoles : AuditableEntity
    {
        public string? Role { get; set; } = string.Empty;
        public Guid? UnitId { get; set; }

    }
}