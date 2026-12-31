using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Drivers")]
    public class DriversController : Controller
    {
        private readonly IDapperRepository _dapper;

        public DriversController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Driver_CRUD")]
        public async Task<IActionResult> Driver_CRUD([FromBody] Driver request)
        {
            if (request.Mode is not ("GET_DRIVERS" or "GET_DRIVER_BY_ID" or "GET_DRIVERS_BY_UNIT" or "CREATE_DRIVER" or "UPDATE_DRIVER" or "DELETE_DRIVER"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            if (request.Mode is "GET_DRIVER_BY_ID" or "UPDATE_DRIVER" or "DELETE_DRIVER")
            {
                return BadRequest(new { Success = false, Message = "Id is required." });
            }

            if ((request.Mode is "CREATE_DRIVER" or "UPDATE_DRIVER") &&
                (request.UnitId == Guid.Empty || string.IsNullOrWhiteSpace(request.DriverName) || string.IsNullOrWhiteSpace(request.Aadhaar)))
            {
                return BadRequest(new { Success = false, Message = "OrgCode, UnitId, DriverName, Aadhaar are required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@DriverName", request.DriverName);
                parameters.Add("@Contact", request.Contact);
                parameters.Add("@License", request.License);
                parameters.Add("@Aadhaar", request.Aadhaar);
                parameters.Add("@Address", request.Address);
                parameters.Add("@Email", request.Email);
                parameters.Add("@IsActive", request.IsActive);
                parameters.Add("@DriverType", request.DriverType);
                parameters.Add("@LicenseValidity", request.LicenseValidity);
                parameters.Add("@PortPassValidity", request.PortPassValidity);
                parameters.Add("@Depots", request.Depots);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_DRIVERS" or "GET_DRIVER_BY_ID" or "GET_DRIVERS_BY_UNIT")
                {
                    var data = await _dapper.GetTaskAsync<Driver>("DRIVER_CRUD", parameters);

                    if (data == null || !data.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Driver Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = data
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("DRIVER_CRUD", parameters);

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
