namespace MotivatorBot.Domain.Entities;

public sealed class WeightEntry
{
    public Guid Id { get; private set; }
    public long UserId { get; private set; }
    public DateOnly Date { get; private set; }
    public decimal WeightKg { get; private set; }
    public DateTime RecordedAt { get; private set; }

    private WeightEntry() { }

    public static WeightEntry Create(long userId, decimal weightKg, DateOnly date)
        => new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = date,
            WeightKg = weightKg,
            RecordedAt = DateTime.UtcNow
        };

    public void UpdateWeight(decimal newWeightKg)
    {
        WeightKg = newWeightKg;
        RecordedAt = DateTime.UtcNow;
    }
}
