using Chatbox.Clients;
using Chatbox.Models;

namespace Chatbox.Tests;

/// <summary>
/// SLICE 1: era tester för att tolka OpenRouters svar. Skriv testet FÖRST (rött), sedan koden (grönt).
/// Ett grönt exempel finns nedan. Skriv ett test per felform, med filerna i TestData/openrouter_*.json. De blir röda först.
/// </summary>
public class OpenRouterResponseParserTests
{
    // EXEMPEL: det lyckade svaret. Det här testet är grönt, eftersom parsern klarar det lyckade fallet.
    [Fact]
    public void Parse_OkResponse_ReturnsTheText()
    {
        //Arrange
        string body = TestFiles.Read("openrouter_ok.json");

        //Act
        ChatReply reply = OpenRouterResponseParser.Parse(200, body);

        //Assert
        Assert.Equal("Ho ho ho! Renarna mår utmärkt, tack för att du frågar.", reply.Text);
    }
    // Scenario: Fel trots att leverantören svarar 200
    [Fact]
    public void Parse_ErrorWithStatus200_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_200.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(200, body));

        // Assert
        Assert.Equal(200, ex.StatusCode);
        Assert.Equal("502", ex.Code);
        Assert.Contains("Något gick fel", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
    // Scenario: Svaret avbryts mitt i
    [Fact]
    public void Parse_ErrorMidResponse_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_mid.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(200, body));

        // Assert
        Assert.Equal(200, ex.StatusCode);
        Assert.Contains("avbröts", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
    // Scenario: Svaret är inte JSON
    [Fact]
    public void Parse_NotJson_ThrowsChatException()
    {
        //Arrange
        string body = "<html>Bad gateway</html>";

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(502, body));

        //Assert
        Assert.Equal(502, ex.StatusCode);
        Assert.Contains("Svaret från OpenRouter gick inte att läsa.", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
    // Scenario: Svaret saknar text
    [Fact]
    public void Parse_ResponseEmpty_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_empty_content.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(200, body));

        // Assert
        Assert.Equal(200, ex.StatusCode);
        Assert.Contains("OpenRouter skickade ett tomt svar.", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_Status401_ThrowsChatExceptionAboutApiKey()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_401.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(401, body));

        // Assert
        Assert.Equal(401, ex.StatusCode);
        Assert.Contains("nyckel", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_Status402_ThrowsChatExceptionAboutCredit()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_402.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(402, body));

        // Assert
        Assert.Equal(402, ex.StatusCode);
        Assert.Contains("kredit", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_Status429_ThrowsChatExceptionAskingToWait()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_429.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(429, body));

        // Assert
        Assert.Equal(429, ex.StatusCode);
        Assert.Contains("vänta", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_Status400_ThrowsChatExceptionAboutModel()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_400.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(400, body));

        // Assert
        Assert.Equal(400, ex.StatusCode);
        Assert.Contains("modell", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    // Scenario: Svaret saknar choices
    [Fact]
    public void Parse_ResponseWithoutChoices_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_no_choices.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(200, body));

        // Assert
        Assert.Equal(200, ex.StatusCode);
        Assert.Contains("svar", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    // Scenario: Svaret har en tom lista med choices
    [Fact]
    public void Parse_ResponseWithEmptyChoices_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_empty_choices.json");

        // Act
        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(200, body));

        // Assert
        Assert.Equal(200, ex.StatusCode);
        Assert.Contains("svar", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}