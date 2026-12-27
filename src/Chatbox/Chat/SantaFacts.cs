using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Fakta om verkstaden som tomten kan från start, skickas efter tomteprompt i varje anrop
/// </summary>
public static class SantaFacts
{
    public static ChatMessage Message { get; } = ChatMessage.System(
        "Fakta du kan om verkstaden: Tomtens ren som drar släden heter Rudolf och har en röd mule." +
        " Verkstaden ligger på Nordpolen och där bor tomtens alver."
    );
}