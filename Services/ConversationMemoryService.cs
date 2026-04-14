using System.Collections.Concurrent;
using AIAgentApi.Models;
using Microsoft.Extensions.Logging;

namespace AIAgentApi.Services
{
    public class ConversationMemoryService
    {
        private readonly ConcurrentDictionary<string, ConversationMemory> _memoryStore;
        private readonly ILogger<ConversationMemoryService> _logger;

        public ConversationMemoryService(ILogger<ConversationMemoryService> logger)
        {
            _memoryStore = new ConcurrentDictionary<string, ConversationMemory>();
            _logger = logger;
        }

        public ConversationMemory Get(string sessionId)
        {
            if (_memoryStore.TryGetValue(sessionId, out var memory))
            {
                return memory;
            }

            return new ConversationMemory();
        }

        public void Save(string sessionId, string question, string answer)
        {
            var memory = _memoryStore.GetOrAdd(sessionId, _ => new ConversationMemory());

            memory.LastQuestion = question;
            memory.LastAnswer = answer;
            memory.UpdatedAt = DateTime.UtcNow;

            _logger.LogDebug("Saved conversation memory for session: {SessionId}", sessionId);
        }

        public void Clear(string sessionId)
        {
            _memoryStore.TryRemove(sessionId, out _);
            _logger.LogDebug("Cleared conversation memory for session: {SessionId}", sessionId);
        }

        public int GetSessionCount()
        {
            return _memoryStore.Count;
        }
    }
}