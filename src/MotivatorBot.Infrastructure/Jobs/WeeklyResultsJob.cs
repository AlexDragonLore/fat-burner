using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;
using Telegram.Bot;
using MotivatorBot.DomainServices;
using MotivatorBot.DomainServices.Interfaces;
using MotivatorBot.Infrastructure.Telegram;

namespace MotivatorBot.Infrastructure.Jobs;

[DisallowConcurrentExecution]
public sealed class WeeklyResultsJob : IJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ITelegramBotClient _bot;
    private readonly IConfiguration _config;
    private readonly ILogger<WeeklyResultsJob> _logger;

    public WeeklyResultsJob(
        IServiceScopeFactory scopeFactory,
        ITelegramBotClient bot,
        IConfiguration config,
        ILogger<WeeklyResultsJob> logger)
    {
        _scopeFactory = scopeFactory;
        _bot = bot;
        _config = config;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var trackingService = scope.ServiceProvider.GetRequiredService<WeightTrackingService>();

        var tz = TimeZoneInfo.FindSystemTimeZoneById(_config["Jobs:TimeZone"] ?? "Europe/Moscow");
        var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
        var weekEnd = DateOnly.FromDateTime(nowLocal).AddDays(-1);
        var weekStart = weekEnd.AddDays(-6);

        var chatIds = await userRepo.GetAllChatIdsAsync(context.CancellationToken);

        foreach (var chatId in chatIds)
        {
            var results = await trackingService.GetWeeklyResultsAsync(chatId, weekStart, weekEnd, context.CancellationToken);
            var text = BotMessages.WeeklyResults(results);
            try
            {
                await _bot.SendMessage(chatId, text, cancellationToken: context.CancellationToken);
                _logger.LogInformation("Sent weekly results to chat {ChatId}", chatId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send weekly results to chat {ChatId}", chatId);
            }
        }
    }
}
