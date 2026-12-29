using Chatbox.Chat;
using Chatbox.Clients;
using Chatbox.Models;
using Microsoft.Extensions.Configuration;

// Nyckeln läses ur user-secrets eller en miljövariabel. Den får ALDRIG stå i koden, i repot eller i zippen.
IConfiguration config = new ConfigurationBuilder()
    .AddUserSecrets<ChatSession>()
    .AddEnvironmentVariables()
    .Build();

IChatClient client = CreateClient(config);
var session = new ChatSession(client, StartMessages.Create());

Console.WriteLine("Tomtens automagiska chatbox. Skriv 'nytt' för att starta ett nytt samtal eller 'sluta' för att avsluta.");
while (true)
{
    Console.Write("Du: ");
    string? input = Console.ReadLine();
    if (input is null || input.Trim().Equals("sluta", StringComparison.OrdinalIgnoreCase)) break;
    if (string.IsNullOrWhiteSpace(input)) continue;
    if (input.Trim().Equals("nytt", StringComparison.OrdinalIgnoreCase))
    {
        session.StartNewConversation();
        Console.WriteLine("Ett nytt samtal har börjat. Tomten har glömt det ni pratat om.");
        continue;
    }

    try
    {
        ChatReply reply = await session.AskAsync(input);
        Console.WriteLine($"Tomten: {reply.Text}");
    }
    catch (ChatException ex)
    {
        // Ett fel från leverantören ska bli ett meddelande, inte en krasch.
        Console.WriteLine($"Något gick fel: {ex.Message}");
    }
}

static IChatClient CreateClient(IConfiguration config)
{
    // CHAT_PROVIDER väljer leverantör: fake (standard, ingen nyckel behövs), ollama (lokalt), openrouter eller 1minai.
    string provider = (config["CHAT_PROVIDER"] ?? "fake").ToLowerInvariant();
    var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

    switch (provider)
    {
        case "openrouter":
            return new OpenRouterChatClient(http, RequireKey(config, "OPENROUTER_API_KEY"),
                config["CHAT_MODEL"] ?? OpenRouterChatClient.DefaultModel);
        case "ollama":
            return new OllamaChatClient(http, config["CHAT_MODEL"] ?? OllamaChatClient.DefaultModel);
        case "1minai":
            return new OneMinAiChatClient(http, RequireKey(config, "ONEMINAI_API_KEY"),
                config["CHAT_MODEL"] ?? OneMinAiChatClient.DefaultModel);
        default:
            return new FakeChatClient();
    }
}

static string RequireKey(IConfiguration config, string name)
{
    string? key = config[name];
    if (string.IsNullOrWhiteSpace(key))
    {
        Console.WriteLine($"Nyckeln {name} saknas. Se README.md, avsnittet 'Nyckeln'.");
        Environment.Exit(1);
    }

    return key;
}
