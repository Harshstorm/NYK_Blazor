using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Repository.Utils;
using Shared.Models;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Locations")]
    public class LocationsController : Controller
    {
        private readonly IDapperRepository _dapper;

        // DELETE modes are intentionally not supported anywhere in this controller.

        private static readonly string[] CountryGetModes = { "GET_COUNTRIES", "GET_COUNTRY_BY_ID" };
        private static readonly string[] CountryWriteModes = { "CREATE_COUNTRY", "UPDATE_COUNTRY" };

        private static readonly string[] StateGetModes = { "GET_STATES", "GET_STATES_BY_COUNTRY" };
        private static readonly string[] StateWriteModes = { "CREATE_STATE", "UPDATE_STATE" };

        private static readonly string[] CityGetModes = { "GET_CITIES", "GET_CITIES_BY_STATE" };
        private static readonly string[] CityWriteModes = { "CREATE_CITY", "UPDATE_CITY" };

        public LocationsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        // ---------------------------------------------------------------- COUNTRIES
        [HttpPost("Country_CRUD")]
        public async Task<IActionResult> Country_CRUD([FromBody] CountryModel request)
        {
            var invalid = ValidateMode(request.Mode, CountryGetModes, CountryWriteModes);
            if (invalid != null) return invalid;

            var p = new DynamicParameters();
            p.Add("@Mode", request.Mode);
            p.Add("@CountryId", request.CountryId);
            p.Add("@CountryName", request.CountryName);
            p.Add("@Iso2", request.Iso2);
            p.Add("@Iso3", request.Iso3);
            p.Add("@PhoneCode", request.PhoneCode);
            p.Add("@IsActive", request.IsActive);
            p.Add("@Search", request.Search);
            p.Add("@PageNumber", request.PageNumber == 0 ? 1 : request.PageNumber);
            p.Add("@PageSize", request.PageSize == 0 ? 10 : request.PageSize);

            return await Execute<CountryModel>("COUNTRIES_CRUD", p, request.Mode!, CountryGetModes, "countries");
        }

        // ---------------------------------------------------------------- STATES
        [HttpPost("State_CRUD")]
        public async Task<IActionResult> State_CRUD([FromBody] StateModel request)
        {
            var invalid = ValidateMode(request.Mode, StateGetModes, StateWriteModes);
            if (invalid != null) return invalid;

            var p = new DynamicParameters();
            p.Add("@Mode", request.Mode);
            p.Add("@StateId", request.StateId);
            p.Add("@CountryId", request.CountryId);   // for GET_STATES: filters by country when > 0
            p.Add("@StateName", request.StateName);
            p.Add("@StateCode", request.StateCode);
            p.Add("@IsActive", request.IsActive);
            p.Add("@PageNumber", request.PageNumber);
            p.Add("@PageSize", request.PageSize);

            return await Execute<StateModel>("STATES_CRUD", p, request.Mode!, StateGetModes, "states");
        }

        // ---------------------------------------------------------------- CITIES
        [HttpPost("City_CRUD")]
        public async Task<IActionResult> City_CRUD([FromBody] CityModel request)
        {
            var invalid = ValidateMode(request.Mode, CityGetModes, CityWriteModes);
            if (invalid != null) return invalid;

            // ~160k cities exist, so never list them all in one call.
            if (request.Mode == "GET_CITIES" && request.StateId <= 0 && string.IsNullOrWhiteSpace(request.Search))
            {
                return BadRequest(new { Success = false, Message = "StateId or Search is required to list cities." });
            }

            var p = new DynamicParameters();
            p.Add("@Mode", request.Mode);
            p.Add("@CityId", request.CityId);
            p.Add("@StateId", request.StateId);
            p.Add("@CityName", request.CityName);
            p.Add("@Search", request.Search);
            p.Add("@IsActive", request.IsActive);
            p.Add("@PageNumber", request.PageNumber);
            p.Add("@PageSize", request.PageSize);

            return await Execute<CityModel>("CITIES_CRUD", p, request.Mode!, CityGetModes, "cities");
        }

        // ---------------------------------------------------------------- HELPERS
        private IActionResult? ValidateMode(string? mode, string[] getModes, string[] writeModes)
        {
            if (!string.IsNullOrEmpty(mode) && mode.StartsWith("DELETE", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { Success = false, Message = "Delete is not supported. Set IsActive = false via the UPDATE mode instead." });
            }

            if (string.IsNullOrEmpty(mode) || !(getModes.Contains(mode) || writeModes.Contains(mode)))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            return null;
        }

        private async Task<IActionResult> Execute<T>(string procedure, DynamicParameters parameters,
            string mode, string[] getModes, string label) where T: ApiMetadata
        {
            try
            {
                // GET modes return rows
                if (getModes.Contains(mode))
                {
                    var rows = await _dapper.GetTaskAsync<T>(procedure, parameters);

                    if (rows == null || !rows.Any())
                    {
                        return Ok(new { Success = false, Message = $"No {label} found" });
                    }

                    return Ok(ApiResponseHelper.Create(rows));

                }

                // CREATE / UPDATE return affected rows
                var result = await _dapper.GetTaskAsync<int>(procedure, parameters);

                if (result.FirstOrDefault() == 0)
                {
                    return Ok(new { Success = false, Message = "No changes made" });
                }

                return Ok(new { Success = true, Message = "Operation successful" });
            }
            catch (Exception error)
            {
                return StatusCode(500, new { Success = false, Message = error.Message });
            }
        }
    }
}