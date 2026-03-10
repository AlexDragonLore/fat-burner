using MotivatorBot.DomainServices.Models;

namespace MotivatorBot.Infrastructure.Telegram;

public static class BotMessages
{
    private static readonly string[] WeightIncreasedVariants =
    [
        "🚨 {0}! ВЕС ВЫРОС НА {1:F1} КГ! Теперь {2:F1} кг — это ПОЗОР! Что ты жрал(а) вчера?! Отжался(-лась) 50 раз — НЕМЕДЛЕННО!",
        "💢 {0}, ты что, с ума сошёл(ла)?! +{1:F1} кг за СУТКИ! Холодильник — твой враг, а ты спишь с ним в одной комнате!",
        "🔥 {0}! +{1:F1} кг! Продолжай в том же духе и скоро тебя будут взвешивать на грузовых весах! Объяснения — в студию!",
        "😤 {0}! ВЕС ВЫРОС на {1:F1} кг! {2:F1} кг — это что вообще?! Ты бегаешь или только в холодильник бегаешь?!"
    ];

    private static readonly string[] WeightDownVariants =
    [
        "👊 {0}, {1:F1} кг. -{2:F1} кг — прогресс, но не повод расслабляться! Работай усерднее, слабак!",
        "✅ {0}: {1:F1} кг. Минус {2:F1} — неплохо для такого лентяя. Но это только начало!",
        "💪 {0}, {1:F1} кг! Сбросил(а) {2:F1} — так держать! Хотя до идеала ещё далеко."
    ];

    private static readonly string[] WeightSameVariants =
    [
        "⚠️ {0}, {1:F1} кг. Ноль динамики! Стоять на месте — значит деградировать. Поднажми!",
        "😒 {0}: {1:F1} кг. Вес не изменился. Ты вообще старался(ась)?! Это не отдых — это провал!"
    ];

    private static readonly string[] DailyReminderVariants =
    [
        "⏰ {0}! День заканчивается, а вес не сдан! Немедленно взвесься и напиши своё число! Это ПРИКАЗ!",
        "🚫 {0}! Игнорируешь весы?! Вставай, взвешивайся, пиши! У тебя есть 10 минут!",
        "💣 {0}! Вес за сегодня не сдан! Думаешь, если не взвесишься — лишние килограммы исчезнут? НЕТ!",
        "🔔 {0}! Ты не сдал(а) вес сегодня! Весы не кусаются, трус! Сдавай показания СЕЙЧАС!"
    ];

    public static string WeightIncreased(string firstName, decimal delta, decimal newWeight)
    {
        var variant = WeightIncreasedVariants[Random.Shared.Next(WeightIncreasedVariants.Length)];
        return string.Format(variant, firstName, delta, newWeight);
    }

    public static string WeightDecreased(string firstName, decimal newWeight, decimal delta)
    {
        var variant = WeightDownVariants[Random.Shared.Next(WeightDownVariants.Length)];
        return string.Format(variant, firstName, newWeight, Math.Abs(delta));
    }

    public static string WeightSame(string firstName, decimal weight)
    {
        var variant = WeightSameVariants[Random.Shared.Next(WeightSameVariants.Length)];
        return string.Format(variant, firstName, weight);
    }

    public static string FirstEntry(string firstName, decimal weight)
        => $"⚡ {firstName}, {weight:F1} кг — это твой стартовый позор. Запомни эту цифру. " +
           "Отныне каждый день отчитываешься — без исключений. Понял(а)?!";

    public static string NotUnderstood()
        => "Не понял. Пришли просто число — свой вес в кг. Например: 75 или 75.5";

    public static string DailyReminder(string firstName)
    {
        var variant = DailyReminderVariants[Random.Shared.Next(DailyReminderVariants.Length)];
        return string.Format(variant, firstName);
    }

    public static string WelcomeToChat()
        => "🎖 Встать! Смирно! Я ваш новый надзиратель по диете.\n\n" +
           "Правила просты:\n" +
           "1. Каждый день скидываете свой вес числом — например: 75.5\n" +
           "2. Вес вырос — объясняетесь передо мной\n" +
           "3. Не сдали вес — получите напоминание в 12:00\n" +
           "4. Каждый понедельник — итоги недели\n\n" +
           "Вольно. Приступить к взвешиванию!";

    public static string WeeklyResults(IReadOnlyList<WeeklyUserResult> results)
    {
        if (results.Count == 0)
            return "📊 Итоги недели: никто не сдавал вес. Позорище!";

        var ordered = results.OrderBy(r => r.DeltaKg).ToList();
        var winner = ordered.First();
        var loser = ordered.Last();

        var lines = new System.Text.StringBuilder();
        lines.AppendLine("📊 ИТОГИ НЕДЕЛИ — отчёт по личному составу:\n");

        foreach (var r in ordered)
        {
            var sign = r.DeltaKg > 0 ? "+" : "";
            var name = r.Username is not null ? $"@{r.Username}" : r.FirstName;
            lines.AppendLine($"{name}: {r.StartWeightKg:F1} → {r.EndWeightKg:F1} кг ({sign}{r.DeltaKg:F1}) [{r.DaysSubmitted}/7 дней]");
        }

        var winnerName = winner.Username is not null ? $"@{winner.Username}" : winner.FirstName;
        var loserName = loser.Username is not null ? $"@{loser.Username}" : loser.FirstName;

        lines.AppendLine();

        if (winner.DeltaKg < 0)
            lines.AppendLine($"🏆 {winnerName} — лучший результат недели! {winner.DeltaKg:F1} кг. Молодец, продолжай в том же духе... хотя расслабляться рано!");
        else
            lines.AppendLine("🏆 Победителей нет. Все набрали или не двинулись. Стыд!");

        if (loser.DeltaKg > 0)
            lines.AppendLine($"💩 {loserName} — аутсайдер недели! +{loser.DeltaKg:F1} кг за неделю! Это что, соревнование кто быстрее растолстеет?!");

        return lines.ToString().TrimEnd();
    }
}
