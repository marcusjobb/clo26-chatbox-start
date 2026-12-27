using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Meddelandena som alltid skickas först i varje samtal: tomteprompten och den inbakade faktan.
/// </summary>
public static class StartMessages
{
    public static IReadOnlyList<ChatMessage> Create() => [SantaPrompt.Message, SantaFacts.Message];
}