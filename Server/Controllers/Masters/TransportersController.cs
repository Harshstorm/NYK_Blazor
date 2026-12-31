using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Transporters")]
    public class TransportersController : Controller
    {
        private readonly IDapperRepository _dapper;

        public TransportersController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Transporter_CRUD")]
        public async Task<IActionResult> Transporter_CRUD([FromBody] Transporter request)
        {
            if (request.Mode is not ("GET_TRANSPORTERS" or "GET_TRANSPORTER_BY_ID" or "GET_TRANSPORTERS_BY_UNIT" or "CREATE_TRANSPORTER" or "UPDATE_TRANSPORTER" or "DELETE_TRANSPORTER"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            if ((request.Mode is "CREATE_TRANSPORTER" or "UPDATE_TRANSPORTER") &&
                (request.UnitId == Guid.Empty ||
                 string.IsNullOrWhiteSpace(request.TransporterName)))
            {
                return BadRequest(new { Success = false, Message = "UnitId, TransporterName are required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@TransporterName", request.TransporterName);
                parameters.Add("@ShortName", request.ShortName);
                parameters.Add("@Email", request.Email);
                parameters.Add("@Contact", request.Contact);
                parameters.Add("@Address", request.Address);
                parameters.Add("@PersonInCharge", request.PersonInCharge);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_TRANSPORTERS" or "GET_TRANSPORTER_BY_ID" or "GET_TRANSPORTERS_BY_UNIT")
                {
                    var data = await _dapper.GetTaskAsync<Transporter>("TRANSPORTER_CRUD", parameters);

                    if (data == null || !data.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Transporter Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = data
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("TRANSPORTER_CRUD", parameters);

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
