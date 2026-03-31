using Admin_Api.Dtos;
using Admin_Api.Services;
using Microsoft.AspNetCore.Mvc;
using Google.GenAI;
using Google.GenAI.Types;
namespace Admin_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatbotController : ControllerBase
{
    private readonly ChatbotService _chatbotService;

    public ChatbotController(ChatbotService chatbotService)
    {
        _chatbotService = chatbotService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message cannot be empty.");
        }

        try
        {
            var responseText = await _chatbotService.AskAsync(request.Message);
            return Ok(new ChatResponse { Reply = responseText });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
