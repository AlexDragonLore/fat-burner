namespace MotivatorBot.DomainServices.Models;

public record WeeklyUserResult(
    string FirstName,
    string? Username,
    decimal StartWeightKg,
    decimal EndWeightKg,
    decimal DeltaKg,
    int DaysSubmitted
);
