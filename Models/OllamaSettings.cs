namespace AIAgentApi.Models
{
    public class OllamaSettings
    {
        public string BaseUrl { get; set; } = "http://localhost:11434";
        public string Model { get; set; } = "gemma:2b";
        public int TimeoutMinutes { get; set; } = 5;
    }
}
