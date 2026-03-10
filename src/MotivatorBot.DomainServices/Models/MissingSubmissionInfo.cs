namespace MotivatorBot.DomainServices.Models;

public record MissingSubmissionInfo(
    long TelegramUserId,
    long ChatId,
    string FirstName,
    string? Username
);
