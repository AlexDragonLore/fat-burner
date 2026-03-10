using MotivatorBot.Domain.Entities;
using MotivatorBot.DomainServices.Interfaces;

namespace MotivatorBot.DomainServices;

public sealed class UserRegistrationService
{
    private readonly IUserRepository _userRepo;
    private readonly IUnitOfWork _uow;

    public UserRegistrationService(IUserRepository userRepo, IUnitOfWork uow)
    {
        _userRepo = userRepo;
        _uow = uow;
    }

    public async Task<User> EnsureUserRegisteredAsync(
        long telegramUserId, long chatId, string firstName, string? username,
        CancellationToken ct = default)
    {
        var existing = await _userRepo.GetByTelegramIdAsync(telegramUserId, ct);
        if (existing is not null) return existing;

        var user = User.Create(telegramUserId, chatId, firstName, username);
        await _userRepo.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        return user;
    }
}
