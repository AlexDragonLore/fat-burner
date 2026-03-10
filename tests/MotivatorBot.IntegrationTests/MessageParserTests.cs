using MotivatorBot.Infrastructure.Telegram;

namespace MotivatorBot.IntegrationTests;

public sealed class MessageParserTests
{
    [Theory]
    [InlineData("75", 75.0)]
    [InlineData("75.5", 75.5)]
    [InlineData("75,5", 75.5)]
    [InlineData("75 кг", 75.0)]
    [InlineData("75,5кг", 75.5)]
    [InlineData("75 kg", 75.0)]
    [InlineData("100", 100.0)]
    [InlineData("  80.2  ", 80.2)]
    public void TryParseWeight_ValidInput_ReturnsWeight(string input, double expected)
    {
        var result = MessageParser.TryParseWeight(input);

        Assert.NotNull(result);
        Assert.Equal((decimal)expected, result.Kg);
    }

    [Theory]
    [InlineData("привет")]
    [InlineData("хорошо")]
    [InlineData("100500")]
    [InlineData("20")]
    [InlineData("400")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("abc кг")]
    public void TryParseWeight_InvalidInput_ReturnsNull(string? input)
    {
        var result = MessageParser.TryParseWeight(input);

        Assert.Null(result);
    }
}
