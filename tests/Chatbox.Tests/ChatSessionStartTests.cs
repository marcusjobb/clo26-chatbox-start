using Chatbox.Chat;
using Chatbox.Clients;
using Chatbox.Models;
using NSubstitute;

namespace Chatbox.Tests;

/// <summary>
/// Testar att startmeddelanden (prompt och fakta) alltid skickas först.
/// </summary>
public class ChatSessionStartTests
{
    private static readonly ChatMessage StartMessage = ChatMessage.System("Du är tomten");

    [Fact]
    public async Task AskAsync_FirstQuestion_SendsStartMessagesFirst()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Ho ho ho!"));
        var session = new ChatSession(client, [StartMessage]);
        
        // Act
        await session.AskAsync("Hej tomten");
        
        // Assert
        Assert.Equal([StartMessage, ChatMessage.User("Hej tomten")], sent);
    }
    
    [Fact]
    public async Task AskAsync_SecondQuestion_SendsStartMessagesOnlyOnceAndFirst()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Svar 1"), new ChatReply("Svar 2"));
        var session = new ChatSession(client, [StartMessage]);
        await session.AskAsync("Fråga 1");

        // Act
        await session.AskAsync("Fråga 2");
        
        // Assert
        Assert.Equal(
            [
                StartMessage,
                ChatMessage.User("Fråga 1"),
                ChatMessage.Assistant("Svar 1"),
                ChatMessage.User("Fråga 2")
            ],
            sent);
    }
}