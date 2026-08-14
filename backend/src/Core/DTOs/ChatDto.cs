namespace Core.DTOs;

public class ChatRequestDto
{
    public string TenantSlug { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public List<ChatMessageDto> ConversationHistory { get; set; } = new();
}

public class ChatMessageDto
{
    public string Sender { get; set; } = "user"; // "user" or "assistant"
    public string Content { get; set; } = string.Empty;
}

public class ChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
    public List<Guid> SuggestedProductIds { get; set; } = new();
    public List<ProductDto> SuggestedProducts { get; set; } = new();
}
