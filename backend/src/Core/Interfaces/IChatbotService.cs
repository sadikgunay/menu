using Core.DTOs;

namespace Core.Interfaces;

public interface IChatbotService
{
    Task<ChatResponseDto> GenerateResponseAsync(ChatRequestDto request, PublicMenuDto menuContext);
}
