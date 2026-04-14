using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using AIAgentApi.Models;
using Microsoft.Extensions.Logging;

namespace AIAgentApi.Services
{
    public class AiAgentService
    {
        private readonly OllamaService _ollamaService;
        private readonly AgentSettings _settings;
        private readonly ConversationMemoryService _memoryService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<AiAgentService> _logger;

        public AiAgentService(
            OllamaService ollamaService,
            IOptions<AgentSettings> settings,
            ConversationMemoryService memoryService,
            IMemoryCache cache,
            ILogger<AiAgentService> logger)
        {
            _ollamaService = ollamaService;
            _settings = settings.Value;
            _memoryService = memoryService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<string> AskAsync(string userQuestion, string sessionId)
        {
            // Check cache first
            var cacheKey = $"answer:{userQuestion.ToLower().Trim()}";
            if (_cache.TryGetValue(cacheKey, out string? cachedAnswer))
            {
                _logger.LogInformation("Cache hit for question: {Question}", userQuestion);
                return cachedAnswer!;
            }

            var memory = _memoryService.Get(sessionId);

            var finalPrompt = $@"
{_settings.SystemPrompt}

--- MEMORY CONTEXT ---
Previous Question: {memory.LastQuestion}
Previous Answer: {memory.LastAnswer}

--- CURRENT QUESTION ---
{userQuestion}

RULES:
- Use memory if relevant
- Continue previous context if needed
- Answer in structured format
- Be clear and developer friendly
";

            var response = await _ollamaService.AskAsync(finalPrompt);

            // SAVE MEMORY
            _memoryService.Save(sessionId, userQuestion, response);

            // CACHE FOR 10 MINUTES
            _cache.Set(cacheKey, response, TimeSpan.FromMinutes(10));

            _logger.LogInformation("Answered question for session: {SessionId}", sessionId);

            return response;
        }
    }
}