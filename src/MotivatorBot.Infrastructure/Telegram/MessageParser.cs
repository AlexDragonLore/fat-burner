using MotivatorBot.Domain.ValueObjects;

namespace MotivatorBot.Infrastructure.Telegram;

public static class MessageParser
{
    public static Weight? TryParseWeight(string? messageText)
    {
        if (string.IsNullOrWhiteSpace(messageText)) return null;
        return Weight.TryParse(messageText);
    }
}
