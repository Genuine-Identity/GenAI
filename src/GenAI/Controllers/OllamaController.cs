using GenAI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GenAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OllamaController : ControllerBase
    {
        //private readonly HttpClient _httpClient;
        private readonly IClient _client;

        //public OllamaController(IHttpClientFactory httpClientFactory)
        //{
        //    _httpClient = httpClientFactory.CreateClient();
        //}
        public OllamaController(IClient client)
        {
            _client = client;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskModel([FromBody] PromptRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
                return BadRequest("Prompt is required.");

            var response = await _client.Send(request);

            return Ok(response);
        }

        //[HttpPost("askMe")]
        //public async Task<IActionResult> AskMeModel([FromBody] PromptRequest request)
        //{
        //    if (string.IsNullOrWhiteSpace(request.Prompt))
        //        return BadRequest("Prompt is required.");

        //    var ollamaRequest = new
        //    {
        //        model = "llama3.2", // Update this to your downloaded model
        //        prompt = request.Prompt,
        //        stream = false
        //    };

        //    var response = await _httpClient.PostAsJsonAsync("http://localhost:11434/api/generate", ollamaRequest);

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var error = await response.Content.ReadAsStringAsync();
        //        return StatusCode((int)response.StatusCode, $"Ollama Error: {error}");
        //    }

        //    var json = await response.Content.ReadAsStringAsync();

        //    // Extract the "response" field
        //    using var doc = JsonDocument.Parse(json);
        //    string modelResponse = doc.RootElement.GetProperty("response").GetString();

        //    return Ok(modelResponse);
        //}
    }
}
