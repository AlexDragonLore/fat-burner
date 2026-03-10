using MotivatorBot.Domain.Entities;

namespace MotivatorBot.DomainServices.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByTelegramIdAsync(long telegramUserId, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetAllInChatAsync(long chatId, CancellationToken ct = default);
    Task<IReadOnlyList<long>> GetAllChatIdsAsync(CancellationToken ct = default);
}
