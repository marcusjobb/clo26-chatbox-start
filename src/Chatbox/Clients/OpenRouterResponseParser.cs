using System.Text.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Tolkar JSON-svar från OpenRouter.
/// Hanterar lyckade svar och felsvar med HTTP-statuskod annan än 200.
/// </summary>
public static class OpenRouterResponseParser
{
    public static ChatReply Parse(int statusCode, string body)
    {
        using JsonDocument document = JsonDocument.Parse(body);

        if (statusCode != 200)
        {
            string? errorMessage = null;

            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("error", out JsonElement error) &&
                error.ValueKind == JsonValueKind.Object &&
                error.TryGetProperty("message", out JsonElement message) &&
                message.ValueKind == JsonValueKind.String)
            {
                errorMessage = message.GetString();
            }

            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                errorMessage = $"An API error occurred (HTTP {statusCode}).";
            }

            throw new ChatException(errorMessage, statusCode);
        }

        JsonElement choice = document.RootElement.GetProperty("choices")[0];

        string text = choice.GetProperty("message").GetProperty("content").GetString()!;
        string? finishReason = choice.GetProperty("finish_reason").GetString();

        return new ChatReply(text.Trim(), finishReason);
    }
}