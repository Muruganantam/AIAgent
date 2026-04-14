using System.ComponentModel.DataAnnotations;

namespace AIAgentApi.Models
{
    public class AgentSettings
    {
        [Required]
        public string SystemPrompt { get; set; } = string.Empty;
    }
}