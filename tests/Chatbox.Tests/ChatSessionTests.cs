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

    [Fact]
    public async Task AskAsync_AfterFailedQuestion_LeavesFailedQuestionOutOfHistory()
    {
        // Arrange: första frågan lyckas, den andra ger ett fel, den tredje lyckas igen.
        IChatClient client = Substitute.For<IChatClient>();
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(), Arg.Any<CancellationToken>())
              .Returns(
                  _ => Task.FromResult(new ChatReply("Vilken färg?")),
                  _ => throw new ChatException("För många anrop", 429),
                  _ => Task.FromResult(new ChatReply("En röd cykel, vad fint!")));
        var session = new ChatSession(client);

        // Act
        await session.AskAsync("Jag önskar mig en cykel");
        await Assert.ThrowsAsync<ChatException>(() => session.AskAsync("Glöm det"));
        await session.AskAsync("En röd");

        // Assert: den misslyckade frågan "Glöm det" finns inte med i det tredje anropet.
        ChatMessage[] expected =
        [
            ChatMessage.User("Jag önskar mig en cykel"),
            ChatMessage.Assistant("Vilken färg?"),
            ChatMessage.User("En röd"),
        ];
        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h => h.SequenceEqual(expected)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AskAsync_AfterSixExchanges_SendsOnlyFiveLatestExchanges()
    {
        // Arrange: varje svar får ett nummer, så att vi ser vilka frågepar som skickas.
        IChatClient client = Substitute.For<IChatClient>();
        int replyNumber = 0;
        client.SendAsync(Arg.Any<IReadOnlyList<ChatMessage>>(), Arg.Any<CancellationToken>())
              .Returns(_ => Task.FromResult(new ChatReply($"Svar {++replyNumber}")));
        var session = new ChatSession(client);

        // Act: sex hela frågepar, sedan en sjunde fråga.
        for (int i = 1; i <= 6; i++)
        {
            await session.AskAsync($"Fråga {i}");
        }
        await session.AskAsync("Fråga 7");

        // Assert: frågepar 1 har tagits bort, par 2–6 och den nya frågan skickas i rätt ordning.
        var expected = new List<ChatMessage>();
        for (int i = 2; i <= 6; i++)
        {
            expected.Add(ChatMessage.User($"Fråga {i}"));
            expected.Add(ChatMessage.Assistant($"Svar {i}"));
        }
        expected.Add(ChatMessage.User("Fråga 7"));

        await client.Received(1).SendAsync(
            Arg.Is<IReadOnlyList<ChatMessage>>(h => h.SequenceEqual(expected)),
            Arg.Any<CancellationToken>());
    }

    // TODO slice 4: de inbakade fakta finns först i historiken, redan vid första frågan.
    // TODO slice 5: tomteprompten finns först i historiken.
}