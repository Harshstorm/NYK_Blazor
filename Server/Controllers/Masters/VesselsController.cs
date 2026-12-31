using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Vessels")]
    public class VesselsController : Controller
    {
        private readonly IDapperRepository _dapper;

        public VesselsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Vessel_CRUD")]
        public async Task<IActionResult> Vessel_CRUD([FromBody] Vessel request)
        {
            if (request.Mode is not ("GET_VESSELS" or "GET_VESSELS_BY_UNIT" or "CREATE_VESSEL" or "UPDATE_VESSEL" or "DELETE_VESSEL"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }


            if ((request.Mode is "CREATE_VESSEL" or "UPDATE_VESSEL") &&
                (string.IsNullOrWhiteSpace(request.VesselName)))
            {
                return BadRequest(new { Success = false, Message = "VesselName is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@VesselName", request.VesselName);
                parameters.Add("@ShortName", request.ShortName);
                parameters.Add("@IMONumber", request.IMONumber);
                parameters.Add("@FlagCountry", request.FlagCountry);
                parameters.Add("@VesselType", request.VesselType);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@ShippingLine", request.ShippingLine);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_VESSELS" or "GET_VESSELS_BY_UNIT")
                {
                    var data = await _dapper.GetTaskAsync<Vessel>("VESSEL_CRUD", parameters);

                    if (data == null || !data.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Vessel Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = data
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("VESSEL_CRUD", parameters);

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
