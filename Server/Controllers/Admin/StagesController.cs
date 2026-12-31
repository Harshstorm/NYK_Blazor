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
    [Route("Api/Stages")]
    public class StagesController : ControllerBase
    {

        private readonly IDapperRepository _dapper;

        public StagesController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("StagesController")]
        public async Task<IActionResult> Stages([FromBody] Stages request)
        {
            if (request.Mode is not ("GET_STAGES" or "GET_STAGE_BY_ID"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {

                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@Stage", request.Stage);

                    var Stages = await _dapper.GetTaskAsync<Stages>("USP_STAGES", parameters);

                    if (Stages == null || !Stages.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Stage Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = Stages
                    });
            }
            catch (Exception error)
            {
                return StatusCode(500, new { Success = false, Message = error.Message });
            }
        }


    }
}
