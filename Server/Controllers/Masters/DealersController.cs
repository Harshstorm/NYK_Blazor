using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;
using System.Diagnostics.Metrics;

namespace API_Project.Controllers.Masters
{
    [Authorize]
    [ApiController]
    [Route("Api/Dealers")]
    public class DealersController : Controller
    {
        private readonly IDapperRepository _dapper;

        public DealersController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Dealer_CRUD")]
        public async Task<IActionResult> Dealer_CRUD([FromBody] Dealer request)
        {
            if (request.Mode is not ("GET_DEALERS" or "GET_DEALER_BY_ID" or "GET_DEALERS_BY_UNIT" or "CREATE_DEALER" or "UPDATE_DEALER" or "DELETE_DEALER"))
            {

            }

            if ((request.Mode is "CREATE_DEALER" or "UPDATE_DEALER") &&
                (request.UnitId == Guid.Empty ||
                 string.IsNullOrWhiteSpace(request.DealerName)))
            {
                return BadRequest(new { Success = false, Message = "UnitId, DealerName are required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@DealerCode", request.DealerCode);
                parameters.Add("@DealerName", request.DealerName);
                parameters.Add("@Contact", request.Contact);
                parameters.Add("@Email", request.Email);
                parameters.Add("@Country", request.Country);
                parameters.Add("@State", request.State);
                parameters.Add("@City", request.City);
                parameters.Add("@Address", request.Address);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@Active", request.Active);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_DEALERS" or "GET_DEALER_BY_ID" or "GET_DEALERS_BY_UNIT")
                {
                    var Dealers = await _dapper.GetTaskAsync<Dealer>("DEALER_CRUD", parameters);

                    if (Dealers == null || !Dealers.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Dealer Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = Dealers
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("DEALER_CRUD", parameters);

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
