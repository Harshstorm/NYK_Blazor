using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Shared.Models.Admin;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace API_Project.Controllers.Admin
{
    //[Authorize]
    [ApiController]
    [Route("Api/Users")]
    public class UsersController : Controller
    {

        private readonly IDapperRepository _dapper;

        public UsersController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("User_CRUD")]
        public async Task<IActionResult> User_CRUD([FromBody] User request)
        {
            if (request.Mode is not ("GET_USERS" or "GET_USER_BY_ID" or "GET_USERS_BY_UNIT" or "CREATE_USER" or "UPDATE_USER" or "DELETE_USER"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            var HashedPassword = "";

            try
            {

                if (request.Mode == "CREATE_USER")
                {
                    HashedPassword = BCrypt.Net.BCrypt.HashPassword(request.PasswordHash);
                }

                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UserName", request.UserName);
                parameters.Add("@PasswordHash", HashedPassword);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@RoleId", request.RoleId);
                parameters.Add("@DeviceType", request.DeviceType);
                parameters.Add("@Status", request.Status);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@Email", request.Email);
                parameters.Add("@UpdatedAt", request.UpdatedAt);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_USERS" or "GET_USER_BY_ID" or "GET_USERS_BY_UNIT")
                {
                    var Users = await _dapper.GetTaskAsync<User>("USER_CRUD", parameters);

                    return Ok(new
                    {
                        Success = true,
                        Data = Users ?? Enumerable.Empty<User>()
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("USER_CRUD", parameters);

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
