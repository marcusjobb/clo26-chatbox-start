using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Chat;

/// <summary>
/// Kärnan i chatboxen. Den känner bara till <see cref="IChatClient"/>, aldrig OpenRouter eller 1minAI.
/// Då kan den testas med en mock, helt utan nätverk.
///
/// DEN HÄR VERSIONEN FUNGERAR, MEN HAR INGET MINNE: varje fråga skickas ensam, så tomten glömmer allt ni sagt tidigare.
/// Prova själva: säg "Jag heter Kim", och fråga sedan "Vad heter jag?". Det är er uppgift att ändra på det.
///
/// Slice 3: historiken. Hela chatten är en lista av meddelanden som skickas med vid varje anrop.
/// Slice 4: fakta som är inbakade från start, så att tomten "vet" dem utan att någon frågat.
/// Slice 5: tomteprompten, en systemprompt som får tomten att prata elfiskt.
/// Slice 6: starta ett nytt samtal (och som VG: spara och ladda).
///
/// Skriv testerna FÖRST (tests/Chatbox.Tests). Lägg till det ni behöver, till exempel en egenskap för historiken.
/// </summary>
public sealed class ChatSession
{
    private readonly IChatClient _client;
    private readonly List<ChatMessage> _history = [];

    public ChatSession(IChatClient client) => _client = client;

    public async Task<ChatReply> AskAsync(string userText, CancellationToken cancellationToken = default)
    {
        var question = ChatMessage.User(userText);
        ChatReply reply = await _client.SendAsync([.. _history, question], cancellationToken);

        // Sparas först efter ett lyckat anrop, så att historiken aldrig får en fråga utan svar.
        _history.Add(question);
        _history.Add(ChatMessage.Assistant(reply.Text));
        return reply;
    }
}