using System.ComponentModel.DataAnnotations;

namespace Shared.Models
{
    public abstract class AuditableEntity
    {

        public string? Mode { get; set; }
        public Guid? Id { get; set; }
        public Guid? UnitId { get; set; }
        public string? OrgName { get; set; }
        public string? UnitName { get; set; }
        public string? Role { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public string? CountryName { get; set; }
        public string? StateName { get; set; }
        public string? CityName { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }

    public class ApiResponse<T>
    {
        public bool? Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public List<T>? Data { get; set; }
        public ApiMetadata? Metadata { get; set; }
    }

    public class ApiMetadata
    {
        public string? Search { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;
    }

}