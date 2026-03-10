using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Telegram.Bot;
using MotivatorBot.DomainServices.Interfaces;
using MotivatorBot.Infrastructure.Jobs;
using MotivatorBot.Infrastructure.Persistence;
using MotivatorBot.Infrastructure.Persistence.Repositories;
using MotivatorBot.Infrastructure.Telegram;

namespace MotivatorBot.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IWeightEntryRepository, WeightEntryRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        var botToken = configuration["Telegram:BotToken"]
            ?? throw new InvalidOperationException("TELEGRAM__BOTTOKEN environment variable is not set.");

        services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(botToken));
        services.AddSingleton<UpdateHandler>();
        services.AddHostedService<TelegramBotService>();

        var timeZone = configuration["Jobs:TimeZone"] ?? "Europe/Moscow";
        var dailyCron = configuration["Jobs:DailyReminderCron"] ?? "0 0 12 * * ?";
        var weeklyCron = configuration["Jobs:WeeklyResultsCron"] ?? "0 0 10 ? * MON";

        services.AddQuartz(q =>
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZone);

            var dailyKey = new JobKey("DailyReminderJob");
            q.AddJob<DailyReminderJob>(opts => opts.WithIdentity(dailyKey));
            q.AddTrigger(opts => opts
                .ForJob(dailyKey)
                .WithIdentity("DailyReminderTrigger")
                .WithCronSchedule(dailyCron, x => x.InTimeZone(tz)));

            var weeklyKey = new JobKey("WeeklyResultsJob");
            q.AddJob<WeeklyResultsJob>(opts => opts.WithIdentity(weeklyKey));
            q.AddTrigger(opts => opts
                .ForJob(weeklyKey)
                .WithIdentity("WeeklyResultsTrigger")
                .WithCronSchedule(weeklyCron, x => x.InTimeZone(tz)));
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
