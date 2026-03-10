using Microsoft.EntityFrameworkCore;
using MotivatorBot.Domain.Entities;
using MotivatorBot.DomainServices.Interfaces;

namespace MotivatorBot.Infrastructure.Persistence.Repositories;

public sealed class WeightEntryRepository : IWeightEntryRepository
{
    private readonly AppDbContext _ctx;

    public WeightEntryRepository(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public Task<WeightEntry?> GetTodayEntryAsync(long userId, DateOnly today, CancellationToken ct = default)
        => _ctx.WeightEntries.FirstOrDefaultAsync(w => w.UserId == userId && w.Date == today, ct);

    public Task<WeightEntry?> GetYesterdayEntryAsync(long userId, DateOnly yesterday, CancellationToken ct = default)
        => _ctx.WeightEntries.FirstOrDefaultAsync(w => w.UserId == userId && w.Date == yesterday, ct);

    public async Task AddAsync(WeightEntry entry, CancellationToken ct = default)
        => await _ctx.WeightEntries.AddAsync(entry, ct);

    public async Task<IReadOnlyList<long>> GetUserIdsWhoSubmittedAsync(long chatId, DateOnly date, CancellationToken ct = default)
        => await _ctx.WeightEntries
            .Join(_ctx.Users, w => w.UserId, u => u.TelegramUserId, (w, u) => new { w, u })
            .Where(x => x.u.ChatId == chatId && x.w.Date == date)
            .Select(x => x.w.UserId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<WeightEntry>> GetWeekEntriesAsync(
        long userId, DateOnly from, DateOnly to, CancellationToken ct = default)
        => await _ctx.WeightEntries
            .Where(w => w.UserId == userId && w.Date >= from && w.Date <= to)
            .OrderBy(w => w.Date)
            .ToListAsync(ct);
}
