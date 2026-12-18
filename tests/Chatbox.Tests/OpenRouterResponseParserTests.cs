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
    public void Parse_UnauthorizedResponse_ThrowsChatException()
    {
        //Arrange
        string body = TestFiles.Read("openrouter_error_401.json");


        //Act & Assert
        ChatException exception = Assert.Throws<ChatException>(
     () => OpenRouterResponseParser.Parse(401, body));

        Assert.Equal("No auth credentials found", exception.Message);
        Assert.Equal(401, exception.StatusCode);
    }

    [Fact]
    public void Parse_TooManyRequests_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_429.json");

        // Act & Assert
        ChatException exception = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(429, body));
        Assert.Equal("Rate limit exceeded: free-models-per-min", exception.Message);
        Assert.Equal(429, exception.StatusCode);
    }

    [Fact]
    public void Parse_ErrorWithStatus200_ThrowsChatException()
    {
        // Arrange
        string body = TestFiles.Read("openrouter_error_200.json");

        // Act & Assert
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));

        Assert.Equal("Provider returned error", exception.Message);
        Assert.Equal(200, exception.StatusCode);
    }

    [Fact]
    public void Parse_ErrorWithStatus200AndMissingMessage_ThrowsChatException()
    {
        //Arrange
        string body = """
        {
            "error": {
                "code": 502
            }
        }
        """;
        //Act & Assert
        ChatException exception = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(200, body));
        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        Assert.Equal(200, exception.StatusCode);

    }





    [Fact]
    public void Parse_MissingErrorMessage_ThrowsChatException()
    {
        // Arrange
        string body = """
    {
        "error": {
            "code": 401
        }
    }
    """;
        // Act & Assert

        Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(401, body));

    }

    [Theory]
    [InlineData("null")]
    [InlineData("\"\"")]
    [InlineData("\"   \"")]
    public void Parse_EmptyErrorMessage_UsesFallbackMessage(string message)
    {
        // Arrange
        string body = "{\"error\":{\"code\":401,\"message\":" + message + "}}";

        // Act & Assert
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(401, body));

        Assert.Equal("An API error occurred (HTTP 401).", exception.Message);
    }

    [Fact]
    public void Parse_MissingErrorObject_UsesFallbackMessage()
    {
        // Arrange
        string body = "{}";
         
        // Act & Assert
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(401, body));

        Assert.Equal("An API error occurred (HTTP 401).", exception.Message);
    }

    [Fact]
    public void Parse_InterruptedResponse_ThrowsChatException()
    {
        // Arrange (Scenario 2: finish_reason is "error")
        string body = TestFiles.Read("openrouter_error_mid.json");

        // Act & Assert
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));

        Assert.Contains("canceled", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Upstream connection dropped", exception.Message);
        Assert.Equal(200, exception.StatusCode);
    }

    [Fact]
    public void Parse_InterruptedResponseWithoutErrorMessage_UsesFallbackMessage()
    {
        const string json = """
        {
          "choices": [
            {
              "finish_reason": "error",
              "message": { "content": "Partial text..." }
            }
          ]
        }
        """;

        var ex = Assert.Throws<ChatException>(() => OpenRouterResponseParser.Parse(200, json));

        Assert.Contains("The connection was interrupted.", ex.Message);
    }

    [Theory]
    [InlineData("<html>Bad gateway</html>")]
    [InlineData("{not valid json")]
    public void Parse_InvalidJson_ThrowsChatException(string body)
    {
        // Act & Assert (Scenario 3: invalid JSON)
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(502, body));

        Assert.Contains("JSON", exception.Message);
        Assert.Equal(502, exception.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_EmptyBody_ThrowsChatException(string body)
    {
        // Act & Assert (Scenario 3: empty response body)
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));

        Assert.Contains("empty", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(200, exception.StatusCode);
    }

    [Fact]
    public void Parse_EmptyMessageContent_ThrowsChatException()
    {
        // Arrange (Scenario 3: valid JSON, but empty content)
        string body = """
        {
            "choices": [
                {
                    "finish_reason": "stop",
                    "message": { "role": "assistant", "content": "   " }
                }
            ]
        }
        """;

        // Act & Assert
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));

        Assert.Contains("empty", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_MissingChoices_ThrowsChatException()
    {
        // Arrange (Scenario 3: valid JSON, but missing choices array)
        string body = "{}";

        // Act & Assert
        ChatException exception = Assert.Throws<ChatException>(
            () => OpenRouterResponseParser.Parse(200, body));

        Assert.Contains("empty", exception.Message, StringComparison.OrdinalIgnoreCase);
  
    }

    // De fyra formerna står i UPPGIFT.md. Skriv ett test för var och en, plus två egna: inte JSON, och tom text.
    // TODO: openrouter_error_401.json  (fel före något hänt: statuskod som inte är 200)
    // TODO: openrouter_error_200.json  (statuskod 200, men en "error" högst upp och inga "choices")
    // TODO: openrouter_error_mid.json  (halva svaret kom, finish_reason "error"). Ska det bli ett svar eller ett fel? Besluta och motivera i README.
    // TODO: något som inte är JSON alls, och ett svar med tom text
}

