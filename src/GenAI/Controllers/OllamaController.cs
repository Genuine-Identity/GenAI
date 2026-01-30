using GenAI.Model;
using Microsoft.AspNetCore.Mvc;

namespace GenAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OllamaController : ControllerBase
    {
        private readonly ITicketSummarizer _ticketSummarizer;

        public OllamaController(ITicketSummarizer ticketSummarizer)
        {
            _ticketSummarizer = ticketSummarizer;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskModel([FromBody] string request)
        {
            if (string.IsNullOrWhiteSpace(request))
            {
                return BadRequest("Prompt is required.");
            }

            var response = await _ticketSummarizer.GenerateLongSummaryAsync(request);
            return Ok(response);
        }
    }
}
