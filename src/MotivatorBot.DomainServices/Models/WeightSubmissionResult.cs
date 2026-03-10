namespace MotivatorBot.DomainServices.Models;

public record WeightSubmissionResult(
    bool IsFirstEntry,
    bool WeightIncreased,
    decimal? PreviousWeightKg,
    decimal CurrentWeightKg,
    decimal? DeltaKg
);
