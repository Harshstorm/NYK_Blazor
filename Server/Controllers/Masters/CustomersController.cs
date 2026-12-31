using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Models.Masters;

namespace API_Project.Controllers.Masters
{
    //[Authorize]
    [ApiController]
    [Route("Api/Customers")]
    public class CustomersController : Controller
    {
        private readonly IDapperRepository _dapper;

        public CustomersController(IDapperRepository dapper)
        {
            _dapper = dapper;
        }

        [HttpPost("Customer_CRUD")]
        public async Task<IActionResult> Customer_CRUD([FromBody] Customer request)
        {
            if (request.Mode is not ("GET_CUSTOMERS" or "GET_CUSTOMER_BY_ID" or "GET_CUSTOMERS_BY_UNIT" or "CREATE_CUSTOMER" or "UPDATE_CUSTOMER" or "DELETE_CUSTOMER"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            if ((request.Mode is "CREATE_CUSTOMER" or "UPDATE_CUSTOMER") &&
                (request.UnitId == Guid.Empty ||
                 string.IsNullOrWhiteSpace(request.CustomerName)))
            {
                return BadRequest(new { Success = false, Message = "UnitId, CustName are required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("@UnitId", request.UnitId);
                parameters.Add("@CustomerName", request.CustomerName);
                parameters.Add("@Active", request.Active);
                parameters.Add("@GST", request.GST);
                parameters.Add("@TIN", request.TIN);
                parameters.Add("@Address", request.Address);
                parameters.Add("@City", request.City);
                parameters.Add("@State", request.State);
                parameters.Add("@Country", request.Country);
                parameters.Add("@PinCode", request.PinCode);
                parameters.Add("@Email", request.Email);
                parameters.Add("@ContactNo", request.ContactNo);
                parameters.Add("@ContactPerson", request.ContactPerson);
                parameters.Add("@EVModel", request.EVModel);
                parameters.Add("@Remarks", request.Remarks);
                parameters.Add("@CreatedBy", request.CreatedBy);
                parameters.Add("@UpdatedBy", request.UpdatedBy);

                if (request.Mode is "GET_CUSTOMERS" or "GET_CUSTOMER_BY_ID" or "GET_CUSTOMERS_BY_UNIT")
                {
                    var data = await _dapper.GetTaskAsync<Customer>("CUSTOMER_CRUD", parameters);

                    if (data == null || !data.Any())
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "No Customer Found"
                        });
                    }

                    return Ok(new
                    {
                        Success = true,
                        Data = data
                    });
                }

                var result = await _dapper.GetTaskAsync<int>("CUSTOMER_CRUD", parameters);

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
