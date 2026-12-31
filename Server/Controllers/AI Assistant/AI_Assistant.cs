using ERP.Repository.Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace API_Project.Controllers.AI_Assistant
{
    [ApiController]
    [Route("Api/AI")]
    public class AI_Assistant : Controller
    {
        private readonly IDapperRepository _dapper;

        private IChatClient _chat;
         public AI_Assistant(IChatClient chat) => _chat = chat;


        [HttpPost("Ask")]
        public async Task<IActionResult> Ask( [FromBody] string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return Ok(new { Success = false, Message = "Question Is Required" });

            var response = await _chat.GetResponseAsync(new[]
            {
                new ChatMessage(ChatRole.System, "Reply in plain text. Do not use Markdown."),
                new ChatMessage(ChatRole.User, question)
            });
            return Ok(new
            {
                Success = true,
                Message = response.Text
            });
        }
    }
}
