using Chatbox.Chat;
using Chatbox.Clients;
using Chatbox.Models;
using NSubstitute;

namespace Chatbox.Tests;

/// <summary>
/// Testar ChatSession med en mock av IChatClient, så att inget anrop går till en riktig AI.
/// </summary>
public class ChatSessionTests
{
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
    public async Task AskAsync_FirstQuestion_SendsOnlyThatQuestion()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Ho ho ho!"));
        var session = new ChatSession(client);

        // Act
        await session.AskAsync("Jag heter Kim");

        // Assert
        Assert.Equal([ChatMessage.User("Jag heter Kim")], sent);
    }

    [Fact]
    public async Task AskAsync_SecondQuestion_SendsTheWholeConversation()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Hej Kim!"), new ChatReply("Du heter Kim."));
        var session = new ChatSession(client);
        await session.AskAsync("Jag heter Kim");

        // Act
        await session.AskAsync("Vad heter jag?");

        // Assert
        Assert.Equal(
            [
                ChatMessage.User("Jag heter Kim"),
                ChatMessage.Assistant("Hej Kim!"),
                ChatMessage.User("Vad heter jag?"),
            ],
            sent);
    }

    [Fact]
    public async Task AskAsync_ThirdQuestion_SendsQuestionsAndRepliesInOrder()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
              .Returns(new ChatReply("Svar 1"), new ChatReply("Svar 2"), new ChatReply("Svar 3"));
        var session = new ChatSession(client);
        await session.AskAsync("Fråga 1");
        await session.AskAsync("Fråga 2");

        // Act
        await session.AskAsync("Fråga 3");

        // Assert
        Assert.Equal(
            [
                ChatMessage.User("Fråga 1"),
                ChatMessage.Assistant("Svar 1"),
                ChatMessage.User("Fråga 2"),
                ChatMessage.Assistant("Svar 2"),
                ChatMessage.User("Fråga 3"),
            ],
            sent);
    }

    [Fact]
    public async Task AskAsync_AfterFailedCall_DoesNotKeepTheFailedQuestion()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
              .Returns(
                  _ => Task.FromException<ChatReply>(new ChatException("Fel")),
                  _ => Task.FromResult(new ChatReply("Ho ho ho!")));
        var session = new ChatSession(client);
        await Assert.ThrowsAsync<ChatException>(() => session.AskAsync("Misslyckad fråga"));

        // Act
        await session.AskAsync("Ny fråga");

        // Assert
        Assert.Equal([ChatMessage.User("Ny fråga")], sent);
    }

    // TODO slice 4: de inbakade fakta finns först i historiken, redan vid första frågan.
    // TODO slice 5: tomteprompten finns först i historiken.
}