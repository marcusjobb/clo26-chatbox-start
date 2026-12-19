using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Meddelandena som alltid skickas först i varje samtal: tometeprompten och den inbakade faktan.
/// </summary>
public class StartMessages
{
    public static IReadOnlyList<ChatMessage> Create() => [SantaPrompt.Message];
}