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

    // Kontrollera att användarens meddelande och svaret sparas.
    [Fact]
    public async Task AskAsync_SavesUserMessageAndAssistantReply()
    {
        // Arrange
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Ho ho ho!"));

        var session = new ChatSession(client);

        // Act
        await session.AskAsync("Hej tomten");

        // Assert
        Assert.Equal(2, session.History.Count);
        Assert.Equal(ChatMessage.User("Hej tomten"), session.History[0]);
        Assert.Equal(ChatMessage.Assistant("Ho ho ho!"), session.History[1]);
    }

    // Kontrollerar att frågan inte sparas om klienten kastar ett fel.
    [Fact]
    public async Task AskAsync_WhenClientThrowsException_DoesNotSaveQuestion()
    {
        // Arrange
        IChatClient client = Substitute.For<IChatClient>();

        client.SendAsync(
            Arg.Any<IReadOnlyList<ChatMessage>>(),
            Arg.Any<CancellationToken>())
            .Returns<Task<ChatReply>>(
                _ => throw new ChatException("API error", 500));

        var session = new ChatSession(client);

        // Act & Assert
        await Assert.ThrowsAsync<ChatException>(
            () => session.AskAsync("Hej tomten"));

        Assert.Empty(session.History);
    }

    [Fact]
    public async Task AskAsync_SecondQuestion_SendsWholeHistoryInOrder()
    {
        // Arrange
        var sent = new List<List<ChatMessage>>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent.Add(h.ToList())), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Hej Kim!"), new ChatReply("Du heter Kim."));
        var session = new ChatSession(client);

        // Act
        await session.AskAsync("Jag heter Kim");
        await session.AskAsync("Vad heter jag?");

        // Assert
        Assert.Equal(2, sent.Count);
        Assert.Equal(new[] { ChatMessage.User("Jag heter Kim"), ChatMessage.Assistant("Hej Kim!"),
            ChatMessage.User("Vad heter jag?") }, sent[1]);
    }

    // TODO slice 4: de inbakade fakta finns först i historiken, redan vid första frågan.
    // TODO slice 5: tomteprompten finns först i historiken.

}