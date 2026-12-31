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
    [Route("Api/ShippingLine")]
    public class ShippingLineController : Controller
    {

        private readonly IDapperRepository _dapper;

        public ShippingLineController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("ShippingLine_CRUD")]
        public async Task<IActionResult> ShippingLine_CRUD([FromBody] ShippingLine request)
        {
            if (request.Mode is not ("GET_SHIPPINGLINES" or "GET_SHIPPINGLINES_BY_UNIT" or "CREATE_SHIPPINGLINE" or "UPDATE_SHIPPINGLINE" or "/*DELETE_SHIPPINGLINE*/"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("ShippingLineName", request.ShippingLineName);
                parameters.Add("ShortName", request.ShortName);
                parameters.Add("Remarks", request.Remarks);
                parameters.Add("CreatedBy", request.CreatedBy);
                parameters.Add("CreatedAt", request.CreatedAt);
                parameters.Add("UpdatedBy", request.UpdatedBy);
                parameters.Add("UpdatedAt", request.UpdatedAt);



                // GET modes return rows
                if (request.Mode is "GET_SHIPPINGLINES" or "GET_SHIPPINGLINES_BY_UNIT")
                {
                    var Colors = await _dapper.GetTaskAsync<ShippingLine>("SHIPPINGLINE_CRUD", parameters);

                    if (Colors == null || !Colors.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Shipping Line Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = Colors
                    });
                }

                // CREATE / UPDATE / DELETE return affected rows
                var result = await _dapper.GetTaskAsync<int>("SHIPPINGLINE_CRUD", parameters);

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
