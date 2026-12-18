using System.Text.Json;
using Chatbox.Models;

namespace Chatbox.Clients;

/// <summary>
/// Tolkar JSON-svar från OpenRouter.
/// Hanterar lyckade svar, felsvar, avbrutna svar (finish_reason "error") samt ogiltig eller tom JSON.
/// </summary>
public static class OpenRouterResponseParser
{
    public static ChatReply Parse(int statusCode, string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ChatException($"Received an empty response from the API (HTTP {statusCode}).", statusCode);
        }

        JsonElement root;
        try
        {
            using JsonDocument document = JsonDocument.Parse(body);
            root = document.RootElement.Clone();
        }
        catch (JsonException ex)
        {
            throw new ChatException($"Could not read the API response as valid JSON (HTTP {statusCode}).", statusCode, inner: ex);
        }

        bool hasErrorObject = root.ValueKind == JsonValueKind.Object &&
                       root.TryGetProperty("error", out _);

        if (statusCode != 200 || hasErrorObject)
        {
            throw CreateErrorException(root, statusCode);
        }

        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("choices", out JsonElement choices) ||
            choices.ValueKind != JsonValueKind.Array ||
            choices.GetArrayLength() == 0)
        {
            throw new ChatException("The API returned an empty or invalid response.", statusCode);
        }

        JsonElement choice = choices[0];

        string? finishReason = choice.TryGetProperty("finish_reason", out JsonElement fr) && fr.ValueKind == JsonValueKind.String
            ? fr.GetString()
            : null;

        // Scenario 2: Interrupted response (e.g. openrouter_error_mid.json)
        if (string.Equals(finishReason, "error", StringComparison.OrdinalIgnoreCase))
        {
            string detail = ReadErrorMessage(choice) ?? "The connection was interrupted.";
            throw new ChatException($"The response was canceled: {detail}", statusCode, "error");
        }

        // Scenario 3: Missing or empty message content
        if (!choice.TryGetProperty("message", out JsonElement message) ||
            message.ValueKind != JsonValueKind.Object ||
            !message.TryGetProperty("content", out JsonElement content) ||
            content.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(content.GetString()))
        {
            throw new ChatException("The API returned an empty response.", statusCode);
        }

        return new ChatReply(content.GetString()!.Trim(), finishReason);
    }

    private static ChatException CreateErrorException(JsonElement root, int statusCode)
    {
        string? errorMessage = ReadErrorMessage(root);

        if (string.IsNullOrWhiteSpace(errorMessage))
        {
            errorMessage = $"An API error occurred (HTTP {statusCode}).";
        }

        return new ChatException(errorMessage, statusCode);
    }

    private static string? ReadErrorMessage(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object &&
            element.TryGetProperty("error", out JsonElement error) &&
            error.ValueKind == JsonValueKind.Object &&
            error.TryGetProperty("message", out JsonElement message) &&
            message.ValueKind == JsonValueKind.String)
        {
            return message.GetString();
        }

        return null;
    }
}