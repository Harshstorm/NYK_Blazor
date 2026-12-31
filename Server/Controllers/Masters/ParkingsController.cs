using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Parkings")]
    public class ParkingsController : Controller
    {
        private readonly IDapperRepository _dapper;

        private static readonly string[] ParkingModes =
        {
            "GET_PARKINGS",
            "GET_PARKING_ZONES_BY_UNIT",
            "GET_PARKING_BAYS_BY_ZONE",
            "GET_PARKING_SLOTS_BY_BAY",
            "CREATE_ZONE",
            "CREATE_BAY",
            "CREATE_SLOT",
            "UPDATE_ZONE",
            "UPDATE_BAY",
            "UPDATE_SLOT",
            "DELETE_ZONE",
            "DELETE_BAY",
            "DELETE_SLOT"
        };

        public ParkingsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Parking_CRUD")]
        public async Task<IActionResult> Parking_CRUD([FromBody] Parking request)
        {

            if (!ParkingModes.Contains(request.Mode))
            {
                return Ok(new
                {
                    Success = false,
                    Message = "Mode is Invalid"
                });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@ClusterId", request.ClusterId);
                parameters.Add("@StageId", request.StageId);
                parameters.Add("@ZoneId", request.ZoneId);
                parameters.Add("@BayId", request.BayId);
                parameters.Add("@SlotId", request.SlotId);
                parameters.Add("@ZoneName", request.ZoneName);
                parameters.Add("@BayName", request.BayName);
                parameters.Add("@SlotName", request.SlotName);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@Active", request.Active);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);


                if (request.Mode.StartsWith("GET"))
                {
                    var data = await _dapper.GetTaskAsync<Parking>("PARKING_CRUD", parameters);

                    if (data == null || !data.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Parking Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = data
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("PARKING_CRUD", parameters);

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
