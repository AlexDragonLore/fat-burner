using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using Telegram.Bot;
using MotivatorBot.DomainServices;
using MotivatorBot.DomainServices.Interfaces;
using MotivatorBot.Infrastructure.Telegram;

namespace MotivatorBot.Infrastructure.Jobs;

[DisallowConcurrentExecution]
public sealed class DailyReminderJob : IJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ITelegramBotClient _bot;
    private readonly ILogger<DailyReminderJob> _logger;

    public DailyReminderJob(
        IServiceScopeFactory scopeFactory,
        ITelegramBotClient bot,
        ILogger<DailyReminderJob> logger)
    {
        _scopeFactory = scopeFactory;
        _bot = bot;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var trackingService = scope.ServiceProvider.GetRequiredService<WeightTrackingService>();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var chatIds = await userRepo.GetAllChatIdsAsync(context.CancellationToken);

        foreach (var chatId in chatIds)
        {
            var missing = await trackingService.GetMissingSubmissionsAsync(chatId, today, context.CancellationToken);
            foreach (var user in missing)
            {
                var text = BotMessages.DailyReminder(user.FirstName);
                try
                {
                    await _bot.SendMessage(chatId, text, cancellationToken: context.CancellationToken);
                    _logger.LogInformation("Sent daily reminder in chat {ChatId} for user {UserId}", chatId, user.TelegramUserId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send daily reminder to chat {ChatId}", chatId);
                }
            }
        }
    }
}
