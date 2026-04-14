namespace AIAgentApi.Models
{
    public class ConversationMemory
    {
        public string LastQuestion { get; set; } = string.Empty;
        public string LastAnswer { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}