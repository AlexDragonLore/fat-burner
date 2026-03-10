using MotivatorBot.Domain.Entities;
using MotivatorBot.DomainServices;
using MotivatorBot.Infrastructure.Persistence;
using MotivatorBot.Infrastructure.Persistence.Repositories;
using MotivatorBot.IntegrationTests.Fixtures;

namespace MotivatorBot.IntegrationTests;

public sealed class WeightTrackingServiceTests : IClassFixture<PostgresFixture>
{
    private readonly AppDbContext _db;
    private readonly WeightTrackingService _service;

    public WeightTrackingServiceTests(PostgresFixture fixture)
    {
        _db = fixture.DbContext;
        var weightRepo = new WeightEntryRepository(_db);
        var userRepo = new UserRepository(_db);
        _service = new WeightTrackingService(weightRepo, userRepo, _db);
    }

    private async Task<User> CreateUserAsync(long userId = 1, long chatId = 100)
    {
        var user = User.Create(userId, chatId, "Test", null);
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task RecordWeight_FirstEntry_ReturnsIsFirstEntryTrue()
    {
        var user = await CreateUserAsync(userId: 10);
        var today = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1); // offset to avoid collision

        var result = await _service.RecordWeightAsync(user.TelegramUserId, 80m, today);

        Assert.True(result.IsFirstEntry);
        Assert.False(result.WeightIncreased);
        Assert.Null(result.DeltaKg);
        Assert.Equal(80m, result.CurrentWeightKg);
    }

    [Fact]
    public async Task RecordWeight_WeightIncreased_ReturnsDeltaPositive()
    {
        var user = await CreateUserAsync(userId: 20);
        var yesterday = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-100);
        var today = yesterday.AddDays(1);

        var entry = WeightEntry.Create(user.TelegramUserId, 80m, yesterday);
        await _db.WeightEntries.AddAsync(entry);
        await _db.SaveChangesAsync();

        var result = await _service.RecordWeightAsync(user.TelegramUserId, 82m, today);

        Assert.False(result.IsFirstEntry);
        Assert.True(result.WeightIncreased);
        Assert.Equal(2m, result.DeltaKg);
        Assert.Equal(80m, result.PreviousWeightKg);
    }

    [Fact]
    public async Task RecordWeight_WeightDecreased_ReturnsDeltaNegative()
    {
        var user = await CreateUserAsync(userId: 30);
        var yesterday = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-200);
        var today = yesterday.AddDays(1);

        var entry = WeightEntry.Create(user.TelegramUserId, 80m, yesterday);
        await _db.WeightEntries.AddAsync(entry);
        await _db.SaveChangesAsync();

        var result = await _service.RecordWeightAsync(user.TelegramUserId, 78m, today);

        Assert.False(result.WeightIncreased);
        Assert.Equal(-2m, result.DeltaKg);
    }

    [Fact]
    public async Task RecordWeight_SubmitTwiceSameDay_UpdatesExistingEntry()
    {
        var user = await CreateUserAsync(userId: 40);
        var today = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-300);

        await _service.RecordWeightAsync(user.TelegramUserId, 80m, today);
        await _service.RecordWeightAsync(user.TelegramUserId, 79m, today);

        var entries = _db.WeightEntries
            .Where(w => w.UserId == user.TelegramUserId && w.Date == today)
            .ToList();

        Assert.Single(entries);
        Assert.Equal(79m, entries[0].WeightKg);
    }

    [Fact]
    public async Task GetMissingSubmissions_UserDidNotSubmit_ReturnsUser()
    {
        var user = await CreateUserAsync(userId: 50, chatId: 200);
        var today = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-400);

        var missing = await _service.GetMissingSubmissionsAsync(200, today);

        Assert.Contains(missing, m => m.TelegramUserId == user.TelegramUserId);
    }

    [Fact]
    public async Task GetMissingSubmissions_UserSubmitted_ReturnsEmpty()
    {
        var user = await CreateUserAsync(userId: 60, chatId: 300);
        var today = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-500);

        await _service.RecordWeightAsync(user.TelegramUserId, 75m, today);

        var missing = await _service.GetMissingSubmissionsAsync(300, today);

        Assert.DoesNotContain(missing, m => m.TelegramUserId == user.TelegramUserId);
    }

    [Fact]
    public async Task GetWeeklyResults_ReturnsCorrectDelta()
    {
        var user = await CreateUserAsync(userId: 70, chatId: 400);
        var monday = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-600);
        var sunday = monday.AddDays(6);

        var entryMonday = WeightEntry.Create(user.TelegramUserId, 80m, monday);
        var entrySunday = WeightEntry.Create(user.TelegramUserId, 78m, sunday);
        await _db.WeightEntries.AddRangeAsync(entryMonday, entrySunday);
        await _db.SaveChangesAsync();

        var results = await _service.GetWeeklyResultsAsync(400, monday, sunday);

        Assert.Single(results);
        Assert.Equal(-2m, results[0].DeltaKg);
        Assert.Equal(2, results[0].DaysSubmitted);
    }
}
