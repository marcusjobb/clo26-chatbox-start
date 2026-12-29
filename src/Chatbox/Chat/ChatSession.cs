using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Kärnan i chatboxen. Den känner bara till <see cref="IChatClient"/>, aldrig OpenRouter eller 1minAI.
/// Då kan den testas med en mock, helt utan nätverk.
///
/// Varje anrop skickar startmeddelandena (tomteprompt och inbakade fakta) först, sedan hela samtalet hittills,
/// och sist den nya frågan. Startmeddelandena ligger utanför historiken så att de alltid kommer först och bara en gång.
/// Historiken uppdateras först efter ett lyckat svar, så att den aldrig får en fråga utan svar.
/// </summary>
public sealed class ChatSession
{
    private readonly IChatClient _client;
    private readonly IReadOnlyList<ChatMessage> _startMessages;
    private readonly List<ChatMessage> _history = [];

    public ChatSession(IChatClient client, IReadOnlyList<ChatMessage>? startMessages = null)
    {
        _client = client;
        _startMessages = startMessages ?? [];
    }

    public async Task<ChatReply> AskAsync(string userText, CancellationToken cancellationToken = default)
    {
        var question = ChatMessage.User(userText);
        ChatReply reply = await _client.SendAsync([.. _startMessages, .. _history, question], cancellationToken);

        // Sparas först efter ett lyckat anrop, så att historiken aldrig får en fråga utan svar.
        _history.Add(question);
        _history.Add(ChatMessage.Assistant(reply.Text));
        return reply;
    }
    
    public void StartNewConversation()
    {
        _history.Clear();
    }
}