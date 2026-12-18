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
    
    [Fact]
    public void Parse_Unauthorized_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_401.json");

        // Act
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(401, body));

        // Assert
        Assert.Equal(401, exception.StatusCode);
        Assert.Contains("No auth credentials found", exception.Message);
    }

    [Fact]
    public void Parse_FailureWithHttp200_ThrowsChatExceptionWithTheMessage()
    {
        string body = TestFiles.Read("openrouter_error_200.json");
        
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));
        
        Assert.Equal(200, exception.StatusCode);
        Assert.Equal("502", exception.Code);
        Assert.Contains("Provider returned error", exception.Message);
    }
    
    [Fact]
    public void Parse_ChatGenerationFailed_ThrowsChatExceptionWithTheMessage()
    {
        string body = TestFiles.Read("openrouter_error_mid.json");
        
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));
            
        Assert.Equal(200, exception.StatusCode);
        Assert.Equal("502", exception.Code);
        Assert.Contains("Upstream connection dropped", exception.Message);
    }
    
    [Fact]
    public void Parse_NotJson_ThrowsChatException()
    {
        Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(502, "<html>Bad gateway</html>"));
    }

    [Fact]
    public void Parse_RateLimitExceeded_ThrowsChatException()
    {
        string body = TestFiles.Read("openrouter_error_429.json");
        
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(429, body));

        Assert.Equal(429, exception.StatusCode);
        Assert.Equal("429", exception.Code);
        Assert.Contains("Rate limit exceeded: free-models-per-min", exception.Message);
    }

    [Fact]
    public void Parse_EmptyText_ThrowsChatExceptionWithTheMessage()
    {
        string body = TestFiles.Read("openrouter_empty_content.json");
        
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));
        
        Assert.Equal(200, exception.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
    }
}
