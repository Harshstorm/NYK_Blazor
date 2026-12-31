using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Admin;
using System.Diagnostics.Metrics;

namespace API_Project.Controllers.Admin
{
    //[Authorize]
    [Route("api/Units")]
    [ApiController]

    public class UnitsController : ControllerBase
    {

        private readonly IDapperRepository _dapper;

        public UnitsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }


        [HttpPost("Unit_CRUD")]
        public async Task<IActionResult> Unit_CRUD([FromBody] Unit request)
        {
            if (request.Mode is not ("GET_UNITS" or "GET_UNIT_BY_ID" or "CREATE_UNIT" or "UPDATE_UNIT" or "DELETE_UNIT"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@OrgId", request.OrgId);
                parameters.Add("@UnitName", request.UnitName);
                parameters.Add("@AddressL1", request.AddressL1);
                parameters.Add("@AddressL2", request.AddressL2);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@Pincode", request.Pincode);
                parameters.Add("@City", request.City);
                parameters.Add("@State", request.State);
                parameters.Add("@Country", request.Country);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedAt", request.UpdatedAt);
                parameters.Add("@UpdatedBy", request.UpdatedBy); 



                if (request.Mode is "GET_UNITS" or "GET_UNIT_BY_ID")
                {
                    var Units = await _dapper.GetTaskAsync<Unit>("UNIT_CRUD", parameters);

                    return Ok(new
                    {
                        Success = true,
                        Data = Units ?? Enumerable.Empty<Unit>()
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("UNIT_CRUD", parameters);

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
