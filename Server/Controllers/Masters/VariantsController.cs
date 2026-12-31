using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Variants")]
    public class VariantsController : Controller
    {
        private readonly IDapperRepository _dapper;

        public VariantsController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Variant_CRUD")]
        public async Task<IActionResult> Variant_CRUD([FromBody] VehicleVariant request)
        {
            if (request.Mode is not ("GET_VARIANTS" or "GET_VARIANTS_BY_UNIT" or "GET_VARIANTS_BY_MODEL" or "CREATE_VARIANT" or "UPDATE_VARIANT" or "DELETE_VARIANT"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            if ((request.Mode is "CREATE_VARIANT" or "UPDATE_VARIANT") &&
                (request.ModelId == Guid.Empty || string.IsNullOrWhiteSpace(request.Variant)))
            {
                return BadRequest(new { Success = false, Message = "ModelId, Variant are required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@ModelId", request.ModelId);
                parameters.Add("@Variant", request.Variant);
                parameters.Add("@Weight", request.Weight);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_VARIANTS" or "GET_VARIANTS_BY_UNIT" or "GET_VARIANTS_BY_MODEL")
                {
                    var data = await _dapper.GetTaskAsync<VehicleVariant>("VARIANT_CRUD", parameters);

                    if (data == null || !data.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Variant Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = data
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("VARIANT_CRUD", parameters);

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
