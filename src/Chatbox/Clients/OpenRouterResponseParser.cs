using System.Text.Json;
using Chatbox.Models;
namespace Chatbox.Clients;

/// <summary>
/// Tolkar svar från OpenRouter. Returnerar text vid lyckade svar och kastar
/// <see cref="ChatException"/> för leverantörsfel, ogiltig JSON och tomt innehåll.
/// </summary>
public static class OpenRouterResponseParser
{
    public static ChatReply Parse(int statusCode, string body)
    {
        using JsonDocument document = ParseJson(body, statusCode);
        
        JsonElement root = document.RootElement;

        if (root.TryGetProperty("error", out JsonElement error))
        {
            string code = error.GetProperty("code").ToString();
            string message = error.GetProperty("message").GetString()
                             ?? "OpenRouter skickade ett fel utan felmeddelande.";

            throw new ChatException(message, statusCode, code);
        }

        JsonElement choice = root.GetProperty("choices")[0];

        if (choice.TryGetProperty("error", out JsonElement choiceError))
        {
            string code = choiceError.GetProperty("code").ToString();
            string message = choiceError.GetProperty("message").GetString()
                             ?? "OpenRouter skickade ett fel utan felmeddelande.";

            throw new ChatException(message, statusCode, code);
        }
        
        string text = choice.GetProperty("message").GetProperty("content").GetString()!;
        
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ChatException("OpenRouter returnerade ett tomt svar.", statusCode);
        }
        
        string? finishReason = choice.GetProperty("finish_reason").GetString();
        return new ChatReply(text.Trim(), finishReason);
    }
    
    private static JsonDocument ParseJson(string body, int statusCode)
    {
        try
        {
            return JsonDocument.Parse(body);
        }
        catch (JsonException ex)
        {
            throw new ChatException(
                "OpenRouter skickade ett svar som inte är giltig JSON.",
                statusCode,
                inner: ex);
        }
    }
}
