using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Models")]
    public class ModelsController : Controller
    {
        private readonly IDapperRepository _dapper;

        public ModelsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Model_CRUD")]
        public async Task<IActionResult> Model_CRUD([FromBody] VehicleModel request)
        {
            if (request.Mode is not ("GET_MODELS" or "GET_MODELS_BY_UNITS" or "GET_MODELS_BY_CUSTOMER" or "CREATE_MODEL" or "UPDATE_MODEL" or "DELETE_MODEL"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@ModelName", request.ModelName);
                parameters.Add("@CustomerId", request.CustomerId);
                parameters.Add("@ModelDescription", request.ModelDescription);
                parameters.Add("@EVModel", request.EVModel);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_MODELS" or "GET_MODELS_BY_UNITS" or "GET_MODELS_BY_CUSTOMER")
                {
                    var data = await _dapper.GetTaskAsync<VehicleModel>("MODEL_CRUD", parameters);

                    if (data == null || !data.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Model Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = data
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("MODEL_CRUD", parameters);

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
