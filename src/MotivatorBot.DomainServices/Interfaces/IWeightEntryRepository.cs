using MotivatorBot.Domain.Entities;

namespace MotivatorBot.DomainServices.Interfaces;

public interface IWeightEntryRepository
{
    Task<WeightEntry?> GetTodayEntryAsync(long userId, DateOnly today, CancellationToken ct = default);
    Task<WeightEntry?> GetYesterdayEntryAsync(long userId, DateOnly yesterday, CancellationToken ct = default);
    Task AddAsync(WeightEntry entry, CancellationToken ct = default);
    Task<IReadOnlyList<long>> GetUserIdsWhoSubmittedAsync(long chatId, DateOnly date, CancellationToken ct = default);
    Task<IReadOnlyList<WeightEntry>> GetWeekEntriesAsync(long userId, DateOnly from, DateOnly to, CancellationToken ct = default);
}
