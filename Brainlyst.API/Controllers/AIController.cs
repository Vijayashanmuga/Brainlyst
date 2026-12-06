
using Microsoft.AspNetCore.Mvc;
using Brainlyst.API.Models;
using Brainlyst.API.Services;

namespace Brainlyst.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIController : ControllerBase
    {
        private readonly GroqService _groqService;

        public AIController(GroqService groqService)
        {
            _groqService = groqService;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskQuestion(
            [FromBody] ChatRequest request)
        {
            if (request.Messages == null ||
                request.Messages.Count == 0)
            {
                return BadRequest("Messages cannot be empty.");
            }

            if (request.Messages.Any(m =>
                string.IsNullOrWhiteSpace(m.Content) ||
                (m.Role != "user" && m.Role != "assistant")))
            {
                return BadRequest("Invalid message content or role.");
            }

            var answer = await _groqService.AskQuestionAsync(
                request.Messages
            );

            return Ok(new
            {
                answer = answer
            });
        }
    }
}
