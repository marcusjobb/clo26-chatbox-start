using Chatbox.Chat;
using Chatbox.Clients;
using Chatbox.Models;
using NSubstitute;

namespace Chatbox.Tests;

/// <summary>
/// Testar att ett nytt samtal glömmer historiken men behåller startmeddelandena. 
/// </summary>
public class ChatSessionNewConversationTests
{
    [Fact]
    public async Task StartNewConversation_AfterAQuestion_ForgetsTheOldConversation()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Hej David!"), new ChatReply("Det vet jag inte."));
        var session = new ChatSession(client);
        await session.AskAsync("Jag heter David");
        
        // Act
        session.StartNewConversation();
        await session.AskAsync("Vad heter jag?");
        
        // Assert
        Assert.Equal([ChatMessage.User("Vad heter jag?")], sent);
    }
    
    [Fact]
    public async Task StartNewConversation_AfterAQuestion_KeepsThePromptAndTheFactsFirst()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Hej David!"), new ChatReply("Det vet jag inte."));
        var session = new ChatSession(client, StartMessages.Create());
        await session.AskAsync("Jag heter David");

        // Act
        session.StartNewConversation();
        await session.AskAsync("Vad heter jag?");

        // Assert
        Assert.Equal([SantaPrompt.Message, SantaFacts.Message, ChatMessage.User("Vad heter jag?")], sent);
    }
}