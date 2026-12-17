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
        string body = TestFiles.Read("openrouter_ok.json");

        ChatReply reply = OpenRouterResponseParser.Parse(200, body);

        Assert.Equal("Ho ho ho! Renarna mår utmärkt, tack för att du frågar.", reply.Text);
    }
    //Sceanrio: Fel trots 200
    [Fact]
    public void Parse_ErrorWithStatus200_ThrowsChatException()
    {
        string body = TestFiles.Read("openrouter_error_200.json");

        Action act = () => OpenRouterResponseParser.Parse(200, body);

        Assert.Throws<ChatException>(act);

    }
    // Scenario: Svaret avbryts mitt i
    [Fact]
    public void Parse_ErrorMidResponse_ThrowsChatException()
    {
        string body = TestFiles.Read("openrouter_error_mid.json");

        Action act = () => OpenRouterResponseParser.Parse(200, body);

        Assert.Throws<ChatException>(act);
    }
    //Svaret är inte JSON
    [Fact]
    public void Parse_NotJson_ThrowsChatException()
    {
        string body = "<html>Bad gateway</html>";

        Action act = () => OpenRouterResponseParser.Parse(502, body);

        Assert.Throws<ChatException>(act);
    }
    //Scenario: Svaret är Tomt
    [Fact]
    public void Parse_ResponseEmpty_ThrowsChatException()
    {
        string body = TestFiles.Read("openrouter_empty_content.json");

        Action act = () => OpenRouterResponseParser.Parse(200, body);

        Assert.Throws<ChatException>(act);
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
    
    // De fyra formerna står i UPPGIFT.md. Skriv ett test för var och en, plus två egna: inte JSON, och tom text.
    // TODO: openrouter_error_200.json  (statuskod 200, men en "error" högst upp och inga "choices")
    // TODO: openrouter_error_mid.json  (halva svaret kom, finish_reason "error"). Ska det bli ett svar eller ett fel? Besluta och motivera i README.
    // TODO: något som inte är JSON alls, och ett svar med tom text
}
