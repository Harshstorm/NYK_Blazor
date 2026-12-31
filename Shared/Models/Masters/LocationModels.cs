namespace Shared.Models.Masters
{
    public class CountryModel: ApiMetadata
    {
        public string? Mode { get; set; }
        public int? CountryId { get; set; }
        public string? CountryName { get; set; }
        public string? Iso2 { get; set; }
        public string? Iso3 { get; set; }
        public string? PhoneCode { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class StateModel: ApiMetadata
    {
        public string? Mode { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public string? CountryName { get; set; }   // read-only, returned by GET modes
        public string? StateName { get; set; }
        public string? StateCode { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CityModel: ApiMetadata
    {
        public string? Mode { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public string? StateName { get; set; }     // read-only, returned by GET modes
        public int CountryId { get; set; }         // read-only, returned by GET modes
        public string? CountryName { get; set; }   // read-only, returned by GET modes
        public string? CityName { get; set; }
        public bool? IsActive { get; set; }
        public string? Search { get; set; }        // optional filter for GET_CITIES
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
