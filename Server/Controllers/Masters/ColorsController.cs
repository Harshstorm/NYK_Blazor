using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Admin;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    [Authorize]
    [ApiController]
    [Route("Api/Colors")]
    public class ColorsController : Controller
    {

        private readonly IDapperRepository _dapper;

        public ColorsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Colors_CRUD")]
        public async Task<IActionResult> Colors_CRUD([FromBody] Colors request)
        {
            if (request.Mode is not ("GET_COLORS" or "GET_COLORS_BY_UNIT" or "CREATE_COLOR" or "UPDATE_COLOR" or "DELETE_COLOR"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("ColorName", request.ColorName);
                parameters.Add("ColorCode", request.ColorCode);
                parameters.Add("Remarks", request.Remarks);
                parameters.Add("CreatedBy", request.CreatedBy);
                parameters.Add("CreatedAt", request.CreatedAt);
                parameters.Add("UpdatedBy", request.UpdatedBy);
                parameters.Add("UpdatedAt", request.UpdatedAt);



                // GET modes return rows
                if (request.Mode is "GET_COLORS" or "GET_COLORS_BY_UNIT")
                {
                    var Colors = await _dapper.GetTaskAsync<Colors>("COLORS_CRUD", parameters);

                    if (Colors == null || !Colors.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Colors Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = Colors
                    });
                }

                // CREATE / UPDATE / DELETE return affected rows
                var result = await _dapper.GetTaskAsync<int>("COLORS_CRUD", parameters);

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
