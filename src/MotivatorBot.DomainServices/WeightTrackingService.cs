using MotivatorBot.Domain.Entities;
using MotivatorBot.DomainServices.Interfaces;
using MotivatorBot.DomainServices.Models;

namespace MotivatorBot.DomainServices;

public sealed class WeightTrackingService
{
    private readonly IWeightEntryRepository _weightRepo;
    private readonly IUserRepository _userRepo;
    private readonly IUnitOfWork _uow;

    public WeightTrackingService(
        IWeightEntryRepository weightRepo,
        IUserRepository userRepo,
        IUnitOfWork uow)
    {
        _weightRepo = weightRepo;
        _userRepo = userRepo;
        _uow = uow;
    }

    public async Task<WeightSubmissionResult> RecordWeightAsync(
        long userId, decimal weightKg, DateOnly today, CancellationToken ct = default)
    {
        var yesterday = today.AddDays(-1);
        var yesterdayEntry = await _weightRepo.GetYesterdayEntryAsync(userId, yesterday, ct);
        var todayEntry = await _weightRepo.GetTodayEntryAsync(userId, today, ct);
        var isFirst = yesterdayEntry is null && todayEntry is null;

        if (todayEntry is null)
        {
            var entry = WeightEntry.Create(userId, weightKg, today);
            await _weightRepo.AddAsync(entry, ct);
        }
        else
        {
            todayEntry.UpdateWeight(weightKg);
        }

        await _uow.SaveChangesAsync(ct);

        var delta = yesterdayEntry is not null ? weightKg - yesterdayEntry.WeightKg : (decimal?)null;
        var increased = delta.HasValue && delta.Value > 0;

        return new WeightSubmissionResult(isFirst, increased, yesterdayEntry?.WeightKg, weightKg, delta);
    }

    public async Task<IReadOnlyList<MissingSubmissionInfo>> GetMissingSubmissionsAsync(
        long chatId, DateOnly date, CancellationToken ct = default)
    {
        var allUsers = await _userRepo.GetAllInChatAsync(chatId, ct);
        var submittedIds = await _weightRepo.GetUserIdsWhoSubmittedAsync(chatId, date, ct);
        var submittedSet = submittedIds.ToHashSet();

        return allUsers
            .Where(u => !submittedSet.Contains(u.TelegramUserId))
            .Select(u => new MissingSubmissionInfo(u.TelegramUserId, u.ChatId, u.FirstName, u.Username))
            .ToList();
    }

    public async Task<IReadOnlyList<WeeklyUserResult>> GetWeeklyResultsAsync(
        long chatId, DateOnly weekStart, DateOnly weekEnd, CancellationToken ct = default)
    {
        var allUsers = await _userRepo.GetAllInChatAsync(chatId, ct);
        var results = new List<WeeklyUserResult>();

        foreach (var user in allUsers)
        {
            var entries = await _weightRepo.GetWeekEntriesAsync(user.TelegramUserId, weekStart, weekEnd, ct);
            if (entries.Count == 0) continue;

            var ordered = entries.OrderBy(e => e.Date).ToList();
            var start = ordered.First().WeightKg;
            var end = ordered.Last().WeightKg;

            results.Add(new WeeklyUserResult(user.FirstName, user.Username, start, end, end - start, entries.Count));
        }

        return results;
    }
}
