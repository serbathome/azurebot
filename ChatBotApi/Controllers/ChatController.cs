using ChatBotApi.Models;
using ChatBotApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotApi.Controllers;


[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ChatController : ControllerBase
{
    private readonly IAgentService _agentService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IAgentService agentService, ILogger<ChatController> logger)
    {
        _agentService = agentService;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ChatResponse>> SendMessage(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Received chat request with message: {Message}", request.Message);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state");
                return BadRequest(ModelState);
            }
            var response = await _agentService.SendMessageAsync(request, cancellationToken);
            _logger.LogInformation("Successfully processed chat request");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error processing chat request: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                error = "Internal Server Error",
                message = "An error occurred while processing your request."
            });
        }
    }


    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}
