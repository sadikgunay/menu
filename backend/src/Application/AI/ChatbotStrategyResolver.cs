using Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.AI;

public interface IChatbotStrategyResolver
{
    IChatbotService GetStrategy();
}

public class ChatbotStrategyResolver : IChatbotStrategyResolver
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public ChatbotStrategyResolver(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    public IChatbotService GetStrategy()
    {
        var provider = _configuration["AI:Provider"] ?? "Gemini";
        return provider.ToLowerInvariant() switch
        {
            "ollama" => _serviceProvider.GetRequiredService<SelfHostedOllamaChatService>(),
            _ => _serviceProvider.GetRequiredService<GeminiChatService>()
        };
    }
}
