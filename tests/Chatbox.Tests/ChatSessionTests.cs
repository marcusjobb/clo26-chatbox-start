using Chatbox.Chat;
using Chatbox.Clients;
using Chatbox.Models;
using NSubstitute;

namespace Chatbox.Tests;

/// <summary>
/// SLICE 3–6: era tester av ChatSession. Här är det en MOCK av IChatClient som gäller, inte ett riktigt anrop.
/// Då kan ni bestämma exakt vad "leverantören" svarar, och kontrollera exakt vad ChatSession skickade.
/// Testa aldrig VAD AI:n svarar. Det är olika varje gång. Testa det er kod gör.
/// </summary>
public class ChatSessionTests
{
    // EXEMPEL: så här skapar ni en mock med NSubstitute. Det här testet är grönt.
    [Fact]
    public async Task AskAsync_ReturnsTheClientsReply()
    {
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Ho ho ho!"));
        var session = new ChatSession(client);

        ChatReply reply = await session.AskAsync("Hej tomten");

        Assert.Equal("Ho ho ho!", reply.Text);

    }
    
    [Fact]
    public async Task AskAsync_SecondQuestion_SendsWholeHistory()
    {
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Hej Oliver!"), new ChatReply("Du heter Oliver."));
        var session = new ChatSession(client);

        await session.AskAsync("Jag heter Oliver");
        await session.AskAsync("Vad heter jag?");

        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h =>
                h.Count == 3 &&
                h[0] == ChatMessage.User("Jag heter Oliver") &&
                h[1] == ChatMessage.Assistant("Hej Oliver!") &&
                h[2] == ChatMessage.User("Vad heter jag?")),
            Arg.Any<CancellationToken>());
    }
    //   Tips: kontrollera argumentet med client.Received().SendAsync(Arg.Is<IReadOnlyList<ChatMessage>>(h => ...), ...)
    //   eller använd FakeChatClient och läs LastHistory.
    // TODO slice 4: de inbakade fakta finns först i historiken, redan vid första frågan.
    // TODO slice 5: tomteprompten finns först i historiken.
    // TODO: när klienten kastar ChatException ska historiken inte få en halv fråga utan svar. Besluta och testa.
}
