using System.Text.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Tolkar svaret från OpenRouter. DEN HÄR VERSIONEN KLARAR BARA DET LYCKADE SVARET (slice 1 är att göra den robust).
///
/// Svaret ser olika ut beroende på vad som hände, och den här koden förutsätter alltid att allt gick bra:
/// kommer ett felsvar kraschar den (med ett obegripligt fel), i stället för att ge ett tydligt meddelande.
/// Titta på de sparade svaren i tests/Chatbox.Tests/TestData/ (openrouter_*.json), skriv ett test per form FÖRST,
/// och gör sedan tolkningen så att varje fel blir en <see cref="ChatException"/> med ett begripligt meddelande.
/// Se UPPGIFT.md, avsnittet "De fyra formerna av svar från OpenRouter".
/// </summary>
public static class OpenRouterResponseParser
{
    public static ChatReply Parse(int statusCode, string body)
    {
        using JsonDocument document = JsonDocument.Parse(body);
        if (statusCode != 200)
        {
            throw new ChatException(MessageFor(statusCode), statusCode, ReadCode(document.RootElement));
        }
        JsonElement choice = document.RootElement.GetProperty("choices")[0];

        string text = choice.GetProperty("message").GetProperty("content").GetString()!;
        string? finishReason = choice.GetProperty("finish_reason").GetString();
        return new ChatReply(text.Trim(), finishReason);
    }
    
    private static string MessageFor(int statusCode) => statusCode switch
    {
        401 => "Fel API-nyckel. Kontrollera nyckeln och försök igen.",
        402 => "Krediten hos OpenRouter är slut. Fyll på eller välj en gratismodell.",
        429 => "För många frågor på kort tid. Vänta en minut och försök igen.",
        400 => "Förfrågan nekades, troligen fel modellnamn. Kontrollera modellen.",
        _ => "Något gick fel hos OpenRouter. Försök igen om en stund."
    };

    private static string? ReadCode(JsonElement root)
    {
        if (!root.TryGetProperty("error", out JsonElement error) ||
            !error.TryGetProperty("code", out JsonElement code))
        {
            return null;
        }

        return code.ValueKind == JsonValueKind.String ? code.GetString() : code.GetRawText();
    }
}
