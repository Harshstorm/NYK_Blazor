using Dapper;
using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Logging;
using Shared.Models;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Security.Claims;

namespace API_Project.Controllers.Users
{
    //[Authorize]
    [ApiController]
    [Route("Api/Organisations")]
    public class OrganisationsController : Controller
    {

        private readonly IDapperRepository _dapper;
        private readonly IHttpClientFactory _httpClientFactory;

        public OrganisationsController(IDapperRepository dapper, IHttpClientFactory httpClientFactory)
        {
            _dapper = dapper;
            _httpClientFactory = httpClientFactory;
        }

        //[HttpPost("Organisation_CRUD")]
        //public async Task<IActionResult> Organisation_CRUD()
        //{
        //    try
        //    {
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@Result", 0);
        //        var result = await _dapper.GetTaskAsync<Raw_Punch_Data>("Raw_Punches_Transaction", parameters);
        //        Console.WriteLine(result.ToList());

        //        var client = _httpClientFactory.CreateClient("SuccessFactors");
        //        var response = await client.PostAsJsonAsync("post", result.ToList());
        //        var echoBody = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            return StatusCode(502, new { Message = "SuccessFactors Api Failed", Data = echoBody });
        //        }

        //        return Ok(new { Data = echoBody.GetProperty("json") });

        //    }
        //    catch (Exception Error)
        //    {
        //        return StatusCode(500, new { Message = Error.Message });
        //    }
        //}

        [HttpPost("Organisation_CRUD")]
        public async Task<IActionResult> Organisation_CRUD([FromBody] Organisation request)
        {
            if (request.Mode is not ("GET_ORGANISATIONS" or "GET_ORGANISATION_BY_ID" or "CREATE_ORGANISATION" or "UPDATE_ORGANISATION" or "DELETE_ORGANISATION"))
            {
                return BadRequest(new { Success = false, Message = "A valid Mode is required." });
            }

            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Mode", request.Mode);
                parameters.Add("@Id", request.Id);
                parameters.Add("OrgName", request.OrgName);
                parameters.Add("AddressL1", request.AddressL1);
                parameters.Add("AddressL2", request.AddressL2);
                parameters.Add("Remarks", request.Remarks);
                parameters.Add("Mobile", request.Mobile);
                parameters.Add("Email", request.Email);
                parameters.Add("Website", request.Website);
                parameters.Add("Pincode", request.Pincode);
                parameters.Add("City", request.City);
                parameters.Add("State", request.State);
                parameters.Add("Country", request.Country);
                parameters.Add("GST", request.GST);
                parameters.Add("HSN_Code", request.HSN_Code);
                parameters.Add("CreatedBy", request.CreatedBy);



                // GET modes return rows
                if (request.Mode is "GET_ORGANISATIONS" or "GET_ORGANISATION_BY_ID")
                {
                    var Organisations = await _dapper.GetTaskAsync<Organisation>("ORGANISATION_CRUD", parameters);

                    return Ok(new
                    {
                        Success = true,
                        Data = Organisations ?? Enumerable.Empty<Organisation>()
                    });
                }

                // CREATE / UPDATE / DELETE return affected rows
                var result = await _dapper.GetTaskAsync<int>("ORGANISATION_CRUD", parameters);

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
