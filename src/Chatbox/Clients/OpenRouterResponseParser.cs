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
        using JsonDocument document = ReadJson(statusCode, body);
        if (statusCode != 200 || document.RootElement.TryGetProperty("error",out var error))
        {
            throw new ChatException(MessageFor(statusCode), statusCode, ReadCode(document.RootElement));
        }
        JsonElement choice = document.RootElement.GetProperty("choices")[0];

        string? finishReason = choice.GetProperty("finish_reason").GetString();
        
        //Halva texten visas inte då det kan misstolkas som ett färdigt svar.
        if (finishReason == "error")
        {
            throw new ChatException("Svaret avbröts mitt i. Försök igen.",statusCode);
        }
        string? text = choice.GetProperty("message").GetProperty("content").GetString();

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ChatException("OpenRouter skickade ett tomt svar.", statusCode);
        }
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
    //Ett svar som inte är JSON, till exempel HTML ger ett begripligt fel
    private static JsonDocument ReadJson(int statusCode, string body)
    {
        try
        {
            return JsonDocument.Parse(body);
        }
        catch (JsonException ex)
        {
        throw new ChatException("Svaret från OpenRouter gick inte att läsa.", statusCode, inner: ex); 
    }   
        
    }
}
