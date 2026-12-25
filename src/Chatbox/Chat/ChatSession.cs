using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Kärnan i chatboxen. Den känner bara till <see cref="IChatClient"/>, aldrig OpenRouter eller 1minAI.
/// Då kan den testas med en mock, helt utan nätverk.
///
/// Slice 3: historiken. Hela samtalet skickas med vid varje anrop, så att tomten minns vad ni sagt.
/// Bara hela frågepar sparas: en fråga som misslyckas hamnar aldrig i historiken.
/// Slice 4: fakta som är inbakade från start, så att tomten "vet" dem utan att någon frågat.
/// Slice 5: tomteprompten, en systemprompt som får tomten att prata elfiskt.
/// Slice 6: starta ett nytt samtal (och som VG: spara och ladda).
/// </summary>
public sealed class ChatSession
{
    // Fem hela frågepar räcker för att tomten ska hänga med i samtalet,
    // utan att varje anrop blir långt (och dyrt) när man chattat länge.
    private const int MaxExchanges = 5;
    private const int MessagesPerExchange = 2;

    private readonly IChatClient _client;
    private readonly List<ChatMessage> _history = [];

    public ChatSession(IChatClient client) => _client = client;

    public async Task<ChatReply> AskAsync(string userText, CancellationToken cancellationToken = default)
    {
        ChatMessage question = ChatMessage.User(userText);
        List<ChatMessage> request = [.. _history, question];

        // Kastar klienten ett fel kommer vi aldrig förbi den här raden.
        // Då sparas varken frågan eller ett halvt svar, och nästa fråga skickas utan dem.
        ChatReply reply = await _client.SendAsync(request, cancellationToken);

        _history.Add(question);
        _history.Add(ChatMessage.Assistant(reply.Text));
        KeepOnlyLatestExchanges();
        return reply;
    }

    private void KeepOnlyLatestExchanges()
    {
        int maxMessages = MaxExchanges * MessagesPerExchange;
        if (_history.Count > maxMessages)
        {
            _history.RemoveRange(0, _history.Count - maxMessages);
        }
    }
}