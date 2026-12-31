using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Shared.Models;
using Shared.Models.Admin;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;

namespace API_Project.Controllers.Users
{
    //[Authorize]
    [ApiController]
    [Route("Api/Menus")]
    public class MenusController : Controller
    {

        private readonly IDapperRepository _dapper;

        public MenusController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Menus_CRUD")]
        public async Task<IActionResult> Menus_CRUD([FromBody] Menu request)
        {
            if (request.Mode is not ("GET_MODULES" or "ASSIGN_MODULES" or "GET_ASSIGNED_MODULES" or "CREATE_MENU" or "UPDATE_MENU" or "DELETE_MENU"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {

                var parameters = new DynamicParameters();
                parameters.Add("Mode", request.Mode);
                parameters.Add("RoleId", request.RoleId);
                parameters.Add("Modules", request.Modules != null ? JsonSerializer.Serialize(request.Modules) : "");
                parameters.Add("Id", request.Id);
                parameters.Add("Name", request.Name);
                parameters.Add("Icon", request.Icon);
                parameters.Add("Route", request.Route);
                parameters.Add("Category", request.Category);
                parameters.Add("CreatedBy", request.CreatedBy);
                parameters.Add("CreatedAt", request.CreatedAt);
                parameters.Add("UpdatedBy", request.UpdatedBy);
                parameters.Add("UpdatedAt", request.UpdatedAt);


                // GET modes return rows
                if (request.Mode is "GET_MODULES" or "GET_ASSIGNED_MODULES")
                {
                    var Menus = await _dapper.GetTaskAsync<Menu>("MENU_CRUD", parameters);

                    if (Menus == null || !Menus.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Module Found"
                        });
                    }

                    

                    return Ok(new
                    {
                        Success = true,
                        Data = Menus
                    });
                }

                // CREATE / UPDATE / DELETE return affected rows
                var result = await _dapper.GetTaskAsync<int>("MENU_CRUD", parameters);

                if (result.FirstOrDefault() == 0)
                {
                    return Ok(new
                    {
                        Success = request.Mode == "ASSIGN_MODULES" ? true : false,
                        Message = request.Mode == "ASSIGN_MODULES" ? "Assigned Successfully" : "No changes made"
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
