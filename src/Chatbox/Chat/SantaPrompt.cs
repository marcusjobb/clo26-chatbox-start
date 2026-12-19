using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Systemprompten som får AI:n att svara som tomten. Skickas först i varje anrop.
/// </summary>
public class SantaPrompt
{
    public static ChatMessage Message { get; } = ChatMessage.System(
        "Du är jultomten. Svara alltid snällt, på svenska och kortfattat" +
        " med en glatt och lite elfiskt språk. Hitta inte på saker du inte vet"
    );
}