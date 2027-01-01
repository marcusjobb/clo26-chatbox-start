using System.Text.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Tolkar svaret från OpenRouter. Ett lyckat svar blir en <see cref="ChatReply"/>.
/// Alla fel (statuskod som inte är 200, fel trots 200, fel mitt i svaret, svar som inte är JSON,
/// saknad eller tom choices och tom text) blir en <see cref="ChatException"/> med ett begripligt meddelande på svenska.
/// </summary>
public static class OpenRouterResponseParser
{
    public static ChatReply Parse(int statusCode, string body)
    {
        using JsonDocument document = ReadJson(statusCode, body);
        if (statusCode != 200 || document.RootElement.TryGetProperty("error", out _))
        {
            throw new ChatException(MessageFor(statusCode), statusCode, ReadCode(document.RootElement));
        }

        if (!document.RootElement.TryGetProperty("choices", out JsonElement choices)
            || choices.ValueKind != JsonValueKind.Array
            || choices.GetArrayLength() == 0)
        {
            throw new ChatException("OpenRouter skickade inget svar att visa. Försök igen.", statusCode);
        }

        JsonElement choice = choices[0];

        string? finishReason = choice.GetProperty("finish_reason").GetString();

        // Halva texten visas inte då det kan misstolkas som ett färdigt svar.
        if (finishReason == "error")
        {
            throw new ChatException("Svaret avbröts mitt i. Försök igen.", statusCode);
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

    // Ett svar som inte är JSON, till exempel HTML ger ett begripligt fel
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