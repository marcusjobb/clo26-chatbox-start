using Chatbox.Chat;
using Chatbox.Clients;
using Chatbox.Models;
using NSubstitute;

namespace Chatbox.Tests;

/// <summary>
/// Testar att tomteprompten och de inbakade fakta ligger först bland startmeddelandena och följer med i varje anrop.
/// </summary>
public class StartMessagesTests
{
    [Fact]
    public void Create_FirstMessage_IsTheSantaPromptAsSystemMessage()
    {
        // Act
        IReadOnlyList<ChatMessage> messages = StartMessages.Create();

        //Assert
        Assert.Equal(SantaPrompt.Message, messages[0]);
        Assert.Equal(ChatRoles.System, messages[0].Role);
    }

    [Fact]
    public void Create_SecondMessage_ContainsTheReindeerFactsAsSystemMessage()
    {
        // Act
        IReadOnlyList<ChatMessage> messages = StartMessages.Create();

        // Assert
        Assert.Equal(ChatRoles.System, messages[1].Role);
        Assert.Contains("Rudolf", messages[1].Content);
    }

    [Fact]
    public async Task AskAsync_FirstQuestion_SendsTheSantaPromptFirst()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Ho ho ho!"));
        var session = new ChatSession(client, StartMessages.Create());

        // Act
        await session.AskAsync("Hej tomten");

        // Assert
        Assert.Equal(SantaPrompt.Message, sent[0]);
    }

    [Fact]
    public async Task AskAsync_FirstQuestion_SendsTheFactsAfterThePromptAndBeforeTheQuestion()
    {
        // Arrange
        var sent = new List<ChatMessage>();
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Do<IReadOnlyList<ChatMessage>>(h => sent = h.ToList()), Arg.Any<CancellationToken>())
            .Returns(new ChatReply("Ho ho ho!"));
        var session = new ChatSession(client, StartMessages.Create());

        // Act
        await session.AskAsync("Hej tomten");

        // Assert
        Assert.Equal(3, sent.Count);
        Assert.Equal(SantaPrompt.Message, sent[0]);
        Assert.Equal(ChatRoles.System, sent[1].Role);
        Assert.Contains("Rudolf", sent[1].Content);
        Assert.Equal(ChatMessage.User("Hej tomten"), sent[2]);
    }
}