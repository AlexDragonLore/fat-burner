using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using MotivatorBot.DomainServices;

namespace MotivatorBot.Infrastructure.Telegram;

public sealed class UpdateHandler : IUpdateHandler
{
    private readonly ITelegramBotClient _bot;
    private readonly WeightTrackingService _trackingService;
    private readonly UserRegistrationService _registrationService;
    private readonly ILogger<UpdateHandler> _logger;

    public UpdateHandler(
        ITelegramBotClient bot,
        WeightTrackingService trackingService,
        UserRegistrationService registrationService,
        ILogger<UpdateHandler> logger)
    {
        _bot = bot;
        _trackingService = trackingService;
        _registrationService = registrationService;
        _logger = logger;
    }

    public async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
    {
        try
        {
            if (update.MyChatMember is not null)
            {
                await HandleMyChatMemberAsync(update.MyChatMember, ct);
                return;
            }

            if (update.Message is not null)
                await HandleMessageAsync(update.Message, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in UpdateHandler");
        }
    }

    public Task HandleErrorAsync(ITelegramBotClient bot, Exception exception, HandleErrorSource source, CancellationToken ct)
    {
        var msg = exception switch
        {
            ApiRequestException api => $"Telegram API error [{api.ErrorCode}]: {api.Message}",
            _ => exception.ToString()
        };
        _logger.LogError("Telegram polling error from {Source}: {Message}", source, msg);
        return Task.CompletedTask;
    }

    private async Task HandleMyChatMemberAsync(ChatMemberUpdated update, CancellationToken ct)
    {
        var isAdded = update.NewChatMember.Status is ChatMemberStatus.Member or ChatMemberStatus.Administrator;
        if (!isAdded) return;

        _logger.LogInformation("Bot added to chat {ChatId}", update.Chat.Id);
        await _bot.SendMessage(update.Chat.Id, BotMessages.WelcomeToChat(), cancellationToken: ct);
    }

    private async Task HandleMessageAsync(Message message, CancellationToken ct)
    {
        if (message.From is null || message.From.IsBot) return;
        if (string.IsNullOrWhiteSpace(message.Text)) return;

        var from = message.From;
        var chatId = message.Chat.Id;
        var firstName = from.FirstName;
        var username = from.Username;

        await _registrationService.EnsureUserRegisteredAsync(from.Id, chatId, firstName, username, ct);

        var weight = MessageParser.TryParseWeight(message.Text);
        if (weight is null)
        {
            await _bot.SendMessage(chatId, BotMessages.NotUnderstood(),
                replyParameters: new ReplyParameters { MessageId = message.MessageId },
                cancellationToken: ct);
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await _trackingService.RecordWeightAsync(from.Id, weight.Kg, today, ct);

        string reply;
        if (result.IsFirstEntry)
            reply = BotMessages.FirstEntry(firstName, result.CurrentWeightKg);
        else if (result.WeightIncreased)
            reply = BotMessages.WeightIncreased(firstName, result.DeltaKg!.Value, result.CurrentWeightKg);
        else if (result.DeltaKg.HasValue && result.DeltaKg.Value < 0)
            reply = BotMessages.WeightDecreased(firstName, result.CurrentWeightKg, result.DeltaKg.Value);
        else
            reply = BotMessages.WeightSame(firstName, result.CurrentWeightKg);

        await _bot.SendMessage(chatId, reply,
            replyParameters: new ReplyParameters { MessageId = message.MessageId },
            cancellationToken: ct);
    }
}
