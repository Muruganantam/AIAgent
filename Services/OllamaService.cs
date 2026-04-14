using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AIAgentApi.Models;

namespace AIAgentApi.Services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient;
        private readonly OllamaSettings _settings;
        private readonly ILogger<OllamaService> _logger;

        public OllamaService(HttpClient httpClient, IOptions<OllamaSettings> settings, ILogger<OllamaService> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _logger = logger;

            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
            _httpClient.Timeout = TimeSpan.FromMinutes(_settings.TimeoutMinutes);
        }

        public async Task<string> AskAsync(string prompt)
        {
            _logger.LogInformation("Sending request to Ollama model: {Model}", _settings.Model);

            var payload = new
            {
                model = _settings.Model,
                prompt = prompt,
                stream = false
            };

            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync("/api/generate", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Ollama API error: {StatusCode} - {ErrorBody}", response.StatusCode, errorBody);
                    throw new InvalidOperationException($"Ollama API error: {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(json);
                var answer = doc.RootElement
                                .GetProperty("response")
                                .GetString();

                if (string.IsNullOrEmpty(answer))
                {
                    _logger.LogWarning("Ollama returned empty response");
                    return "I'm sorry, I couldn't generate a response for that question.";
                }

                _logger.LogInformation("Successfully received response from Ollama");
                return answer.Trim();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to connect to Ollama at {BaseUrl}", _settings.BaseUrl);
                throw new InvalidOperationException("AI service is currently unavailable. Please try again later.", ex);
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Request to Ollama timed out after {TimeoutMinutes} minutes", _settings.TimeoutMinutes);
                throw new InvalidOperationException("AI service request timed out. Please try with a simpler question.", ex);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to parse Ollama response");
                throw new InvalidOperationException("Failed to process AI response. Please try again.", ex);
            }
        }
    }
}