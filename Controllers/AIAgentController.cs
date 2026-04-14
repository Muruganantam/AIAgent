using Microsoft.AspNetCore.Mvc;
using AIAgentApi.Services;
using AIAgentApi.Models;
using Microsoft.Extensions.Logging;

namespace AIAgentApi.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AIAgentController : ControllerBase
    {
        private readonly AiAgentService _aiAgentService;
        private readonly ILogger<AIAgentController> _logger;

        public AIAgentController(AiAgentService aiAgentService, ILogger<AIAgentController> logger)
        {
            _aiAgentService = aiAgentService;
            _logger = logger;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] QuestionRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new
                {
                    error = "Validation failed",
                    messages = errors
                });
            }

            var question = request.Question.Trim();
            var sessionId = GetOrCreateSessionId();

            _logger.LogInformation("Received question from session {SessionId}: {Question}", sessionId, question);

            // 1️⃣ Greeting check
            var greetings = new[] { "hi", "hii", "hello", "hey", "good morning", "good evening" };

            if (greetings.Contains(question.ToLower()))
            {
                return Ok(new
                {
                    answer = "Hi 👋 I am your AI Developer Agent. Ask me software development questions."
                });
            }

            // 2️⃣ Non-technical filter
            var nonTechnicalKeywords = new[] { "movie", "song", "love", "cricket", "politics", "actor" };

            if (nonTechnicalKeywords.Any(k => question.Contains(k, StringComparison.OrdinalIgnoreCase)))
            {
                return Ok(new
                {
                    answer = "Sorry 🙂 I only support software development related questions."
                });
            }

            try
            {
                var answer = await _aiAgentService.AskAsync(question, sessionId);
                return Ok(new { answer });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "AI service error for session {SessionId}", sessionId);
                return StatusCode(503, new
                {
                    error = "AI Service Unavailable",
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error for session {SessionId}", sessionId);
                return StatusCode(500, new
                {
                    error = "Internal Server Error",
                    message = "An unexpected error occurred while processing your question."
                });
            }
        }

        [HttpDelete("memory")]
        public IActionResult ClearMemory()
        {
            var sessionId = GetOrCreateSessionId();
            // Memory clear endpoint for future use
            return Ok(new { message = "Memory clear endpoint ready" });
        }

        private string GetOrCreateSessionId()
        {
            if (HttpContext.Request.Cookies.TryGetValue("SessionId", out var sessionId))
            {
                return sessionId;
            }

            sessionId = Guid.NewGuid().ToString();
            HttpContext.Response.Cookies.Append("SessionId", sessionId, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                MaxAge = TimeSpan.FromHours(24)
            });

            return sessionId;
        }
    }
}