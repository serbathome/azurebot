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

    /// <summary>
    /// Starts a new conversation and returns the conversation ID.
    /// </summary>
    [HttpPost("conversation/start")]
    [ProducesResponseType(typeof(StartConversationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<StartConversationResponse>> StartConversation(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting new conversation");
            var conversationId = await _agentService.StartConversationAsync(cancellationToken);
            _logger.LogInformation("Created conversation: {ConversationId}", conversationId);
            return Ok(new StartConversationResponse { ConversationId = conversationId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting conversation: {Message}", ex.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                error = "Internal Server Error",
                message = "Failed to start conversation."
            });
        }
    }

    /// <summary>
    /// Deletes an existing conversation.
    /// </summary>
    [HttpDelete("conversation/{conversationId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteConversation(string conversationId, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Deleting conversation: {ConversationId}", conversationId);
            await _agentService.DeleteConversationAsync(conversationId, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting conversation {ConversationId}: {Message}", conversationId, ex.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                error = "Internal Server Error",
                message = "Failed to delete conversation."
            });
        }
    }
}

/// <summary>
/// Response model for starting a new conversation.
/// </summary>
public class StartConversationResponse
{
    public string ConversationId { get; set; } = string.Empty;
}
