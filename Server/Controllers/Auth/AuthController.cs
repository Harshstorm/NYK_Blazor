using API_Project.Services;
using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models;
using Shared.Models.Admin;
using System.Security.Claims;

namespace API_Project.Controllers.Auth
{
    [ApiController]
    [Route("Api/Auth")]

    public class AuthController : ControllerBase
    {

        private readonly JwtService _jwtService;
        private readonly IDapperRepository _dapper;


        public AuthController(IDapperRepository dapper, JwtService jwtService)
        {
            _dapper = dapper;
            _jwtService = jwtService;
        }

        [Authorize]
        [HttpGet("FetchSession")]
        public async Task<IActionResult> FetchSession()
        {
            try
            {

                var SessionId = User.FindFirst("SessionId")?.Value;
                var UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                var SessionParameters = new DynamicParameters();
                SessionParameters.Add("@Mode", "FIND_SESSION");
                SessionParameters.Add("@UserId", UserId);
                SessionParameters.Add("@SessionId", SessionId);

                var IsSessionExistsElsewhere = await _dapper.GetScalarAsync<bool>("LOGIN_USER", SessionParameters);

                if (IsSessionExistsElsewhere)
                {
                    return Unauthorized(new { Sucess = false, Message = "Session Active Elsewhere" });
                }

                var parameters = new DynamicParameters();
                parameters.Add("Mode", "GET_USER_BY_ID");
                parameters.Add("Id", UserId);

                var ExistingUser = await _dapper.GetSingleAsync<User>("USER_CRUD", parameters);

                if (ExistingUser == null)
                {
                    return Ok(new { Success = false, Message = "No Session Found" });
                }


                return Ok(new
                {
                    Success = true,
                    Message = "Session Fetched Successfully",
                    Data = new List<User>
                    {
                    new User
                    {
                        Id = ExistingUser.Id,
                        OrgId = ExistingUser.OrgId,
                        //ExistingUser.OrgName,
                        Role = ExistingUser.Role,
                        UnitId = ExistingUser.UnitId,
                        UserName = ExistingUser.UserName,
                        RoleId = ExistingUser.RoleId,
                    }
                    }
                });

            }
            catch (Exception Error)
            {
                return StatusCode(500, new { Success = false, Message = Error.Message });
            }
        }



        [HttpPost("Login")]
        public async Task<IActionResult> AuthenticateUser([FromBody] User user)
        {
            try
            {

                //var HashedPassword = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

                var parameters = new DynamicParameters();
                parameters.Add("@Mode", "FIND_USER");
                parameters.Add("@UserId", user.Id);
                parameters.Add("@UserName", user.UserName);

                var ExistingUser = await _dapper.GetSingleAsync<User>("LOGIN_USER", parameters);

                if (ExistingUser == null)
                {
                    return Ok(new { Success = false, Message = "User Not Found" });
                }

                if (!BCrypt.Net.BCrypt.Verify(user.PasswordHash, ExistingUser.PasswordHash))
                {
                    return Ok(new { Success = false, Message = "Password is Incorrect" });
                }

                // Logout you from other devices and create your session in this device

                var SessionId = Guid.NewGuid();

                var SessionParameters = new DynamicParameters();
                SessionParameters.Add("@Mode", "SET_SESSION");
                SessionParameters.Add("@UserId", ExistingUser.Id);
                SessionParameters.Add("@SessionId", SessionId);

                var UpdatedUser = await _dapper.GetSingleAsync<User>("LOGIN_USER", SessionParameters);

                if (UpdatedUser == null)
                {
                    return Ok(new { Success = false, Message = "Something Went Wrong" });
                }

                // Generate Token
                var token = _jwtService.GenerateToken(UpdatedUser);

                return Ok(new
                {
                    Success = true,
                    Message = "User Authenticated",
                    Token = token,
                    Data = new List<User>
                    {
                        new User
                        {
                            OrgId = UpdatedUser.OrgId,
                            Role = UpdatedUser.Role
                        }
                    }
                });

            }
            catch (Exception error)
            {
                return StatusCode(500, new { Success = false, Message = error.Message });
            }

        }

        //[HttpPost("Logout")]
        //public IActionResult Logout()
        //{
        //    Response.Cookies.Delete("AuthToken", new CookieOptions
        //    {
        //        HttpOnly = true,
        //        Secure = true,
        //        SameSite = SameSiteMode.None,
        //        Path = "/"
        //    });

        //    return Ok(new { Success = true, Message = "Logged out" });
        //}

    }
}
