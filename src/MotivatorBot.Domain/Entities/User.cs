namespace MotivatorBot.Domain.Entities;

public sealed class User
{
    private readonly List<WeightEntry> _weightEntries = [];

    public long TelegramUserId { get; private set; }
    public long ChatId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string? Username { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public IReadOnlyCollection<WeightEntry> WeightEntries => _weightEntries.AsReadOnly();

    private User() { }

    public static User Create(long telegramUserId, long chatId, string firstName, string? username)
        => new()
        {
            TelegramUserId = telegramUserId,
            ChatId = chatId,
            FirstName = firstName,
            Username = username,
            RegisteredAt = DateTime.UtcNow
        };
}
