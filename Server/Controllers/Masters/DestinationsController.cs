using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Admin;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Destinations")]
    public class DestinationsController : Controller
    {

        private readonly IDapperRepository _dapper;

        public DestinationsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Destination_CRUD")]
        public async Task<IActionResult> Destination_CRUD([FromBody] DestinationModel request)
        {
            if (request.Mode is not ("GET_DESTINATIONS_BY_UNIT" or "GET_DESTINATION_BY_ID" or "CREATE_DESTINATION" or "UPDATE_DESTINATION" or "DELETE_DESTINATION"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@Country", request.Country);
                parameters.Add("@State", request.State);
                parameters.Add("@City", request.City);
                parameters.Add("Destination", request.Destination);
                parameters.Add("DestinationCode", request.DestinationCode);
                parameters.Add("Remarks", request.Remarks);
                parameters.Add("CreatedBy", request.CreatedBy);
                parameters.Add("CreatedAt", request.CreatedAt);
                parameters.Add("UpdatedBy", request.UpdatedBy);
                parameters.Add("UpdatedAt", request.UpdatedAt);


                // GET modes return rows
                if (request.Mode is "GET_DESTINATIONS_BY_UNIT" or "GET_DESTINATION_BY_ID")
                {
                    var Destinations = await _dapper.GetTaskAsync<DestinationModel>("DESTINATION_CRUD", parameters);

                    if (Destinations == null || !Destinations.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Destinations Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = Destinations
                    });
                }

                // CREATE / UPDATE / DELETE return affected rows
                var result = await _dapper.GetTaskAsync<int>("DESTINATION_CRUD", parameters);

                if (result.FirstOrDefault() == 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "No changes made"
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Operation successful"
                });
            }
            catch (Exception error)
            {
                return StatusCode(500, new { Success = false, Message = error.Message });
            }
        }

    }
}
