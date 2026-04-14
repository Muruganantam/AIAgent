namespace AIAgentApi.Models
{
    public class ApiKeySettings
    {
        public string HeaderName { get; set; } = "X-API-Key";
        public string Key { get; set; } = string.Empty;
    }
}
