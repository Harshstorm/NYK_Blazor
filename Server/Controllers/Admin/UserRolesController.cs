using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Admin;

namespace API_Project.Controllers.Admin
{
    [Route("api/UserRoles")]
    [ApiController]
    public class UserRolesController : ControllerBase
    {

        private readonly IDapperRepository _dapper;

        public UserRolesController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }


        [HttpPost("UserRoles_CRUD")]
        public async Task<IActionResult> UserRoles_CRUD([FromBody] UserRoles request)
        {
            if (request.Mode is not ("GET_USERROLES" or "GET_USERROLE_BY_ID" or "GET_USERROLE_BY_UNIT" or "CREATE_USERROLE" or "UPDATE_USERROLE" or "DELETE_USERROLE"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@Role", request.Role);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@CreatedBy", request.CreatedBy);

                if (request.Mode is "GET_USERROLES" or "GET_USERROLE_BY_ID" or "GET_USERROLE_BY_UNIT")
                {
                    var UserRoles = await _dapper.GetTaskAsync<UserRoles>("USERROLE_CRUD", parameters);

                    return Ok(new
                    {
                        Success = true,
                        Data = UserRoles ?? Enumerable.Empty<UserRoles>()
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("USERROLE_CRUD", parameters);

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
