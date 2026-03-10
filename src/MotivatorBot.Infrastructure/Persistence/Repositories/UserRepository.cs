using Microsoft.EntityFrameworkCore;
using MotivatorBot.Domain.Entities;
using MotivatorBot.DomainServices.Interfaces;

namespace MotivatorBot.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _ctx;

    public UserRepository(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public Task<User?> GetByTelegramIdAsync(long telegramUserId, CancellationToken ct = default)
        => _ctx.Users.FirstOrDefaultAsync(u => u.TelegramUserId == telegramUserId, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
        => await _ctx.Users.AddAsync(user, ct);

    public async Task<IReadOnlyList<User>> GetAllInChatAsync(long chatId, CancellationToken ct = default)
        => await _ctx.Users.Where(u => u.ChatId == chatId).ToListAsync(ct);

    public async Task<IReadOnlyList<long>> GetAllChatIdsAsync(CancellationToken ct = default)
        => await _ctx.Users.Select(u => u.ChatId).Distinct().ToListAsync(ct);
}
