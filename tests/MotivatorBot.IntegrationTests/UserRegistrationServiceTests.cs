using MotivatorBot.DomainServices;
using MotivatorBot.Infrastructure.Persistence;
using MotivatorBot.Infrastructure.Persistence.Repositories;
using MotivatorBot.IntegrationTests.Fixtures;

namespace MotivatorBot.IntegrationTests;

public sealed class UserRegistrationServiceTests : IClassFixture<PostgresFixture>
{
    private readonly AppDbContext _db;
    private readonly UserRegistrationService _service;

    public UserRegistrationServiceTests(PostgresFixture fixture)
    {
        _db = fixture.DbContext;
        var userRepo = new UserRepository(_db);
        _service = new UserRegistrationService(userRepo, _db);
    }

    [Fact]
    public async Task EnsureUserRegistered_NewUser_CreatesUser()
    {
        var user = await _service.EnsureUserRegisteredAsync(1001, -100, "Иван", "ivan_test");

        Assert.NotNull(user);
        Assert.Equal(1001, user.TelegramUserId);
        Assert.Equal("Иван", user.FirstName);
        Assert.Equal("ivan_test", user.Username);
    }

    [Fact]
    public async Task EnsureUserRegistered_ExistingUser_DoesNotDuplicate()
    {
        await _service.EnsureUserRegisteredAsync(1002, -100, "Петр", null);
        await _service.EnsureUserRegisteredAsync(1002, -100, "Петр", null);

        var count = _db.Users.Count(u => u.TelegramUserId == 1002);
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task EnsureUserRegistered_ExistingUser_ReturnsExisting()
    {
        var first = await _service.EnsureUserRegisteredAsync(1003, -100, "Сергей", null);
        var second = await _service.EnsureUserRegisteredAsync(1003, -100, "Сергей", null);

        Assert.Equal(first.TelegramUserId, second.TelegramUserId);
    }
}
