namespace Shared.Models.Admin
{
    public class User : AuditableEntity
    {
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public string? PasswordHash { get; set; }
        public string? Email { get; set; }
        public Guid? OrgId { get; set; }
        public Guid? UnitId { get; set; }
        public Guid? RoleId { get; set; }
        public string? DeviceType { get; set; }
        public string? Status { get; set; }
        public Guid? SessionId { get; set; }

    }
}