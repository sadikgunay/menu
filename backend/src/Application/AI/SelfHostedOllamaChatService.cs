using System.Text;
using System.Text.Json;
using Core.DTOs;
using Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.AI;

public class SelfHostedOllamaChatService : IChatbotService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SelfHostedOllamaChatService> _logger;

    public SelfHostedOllamaChatService(HttpClient httpClient, IConfiguration configuration, ILogger<SelfHostedOllamaChatService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<ChatResponseDto> GenerateResponseAsync(ChatRequestDto request, PublicMenuDto menuContext)
    {
        var baseUrl = _configuration["AI:OllamaBaseUrl"] ?? "http://localhost:11434";
        var modelName = _configuration["AI:OllamaModel"] ?? "llama3";

        var menuItems = menuContext.Categories
            .SelectMany(c => c.Products)
            .Where(p => p.IsAvailable)
            .Select(p => new { id = p.Id, name = p.Name, price = p.Price, allergens = p.Allergens })
            .ToList();

        var prompt = $"System: Menü asistanısın. Menü: {JsonSerializer.Serialize(menuItems)}. Müşteri: {request.Message}";

        try
        {
            var payload = new
            {
                model = modelName,
                prompt = prompt,
                stream = false
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{baseUrl}/api/generate", content);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var reply = doc.RootElement.GetProperty("response").GetString() ?? "Ollama yanıt veremedi.";
                return new ChatResponseDto { Reply = reply };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to local Ollama server at {BaseUrl}", baseUrl);
        }

        return new ChatResponseDto
        {
            Reply = "Yerel Ollama servisi şu an aktif değil. Lütfen menüyü inceleyiniz."
        };
    }
}
