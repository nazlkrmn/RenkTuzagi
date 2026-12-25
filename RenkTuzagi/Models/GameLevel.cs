namespace RenkTuzagi.Models;

public enum GameLevel
{
    Warmup = 1,
    Focus = 2,
    Master = 3
}

/// <summary>
/// Her seviyenin oyun kurallarını tek yerde toplar.
/// </summary>
public sealed class LevelSettings
{
    public GameLevel Level { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public int DurationSeconds { get; init; }
    public int ColorCount { get; init; }
    public bool RandomTask { get; init; }
    public int WrongAnswerTimePenalty { get; init; }
    public int CorrectAnswerPoints { get; init; }
    public int StreakTarget { get; init; }
    public int StreakBonus { get; init; }
    public string Description { get; init; } = string.Empty;

    public static LevelSettings For(GameLevel level)
    {
        return level switch
        {
            GameLevel.Warmup => new LevelSettings
            {
                Level = GameLevel.Warmup,
                DisplayName = "SEVİYE 1 · İLK ADIM",
                DurationSeconds = 45,
                ColorCount = 4,
                RandomTask = false,
                WrongAnswerTimePenalty = 0,
                CorrectAnswerPoints = 10,
                StreakTarget = 0,
                StreakBonus = 0,
                Description = "Yalnızca yazı rengini bul. Kuralları öğren ve ritmini yakala."
            },
            GameLevel.Focus => new LevelSettings
            {
                Level = GameLevel.Focus,
                DisplayName = "SEVİYE 2 · ŞAŞIRTMACA",
                DurationSeconds = 40,
                ColorCount = 5,
                RandomTask = true,
                WrongAnswerTimePenalty = 0,
                CorrectAnswerPoints = 12,
                StreakTarget = 3,
                StreakBonus = 5,
                Description = "Görev her soruda değişebilir. Üç doğru cevaplık seriler bonus kazandırır."
            },
            GameLevel.Master => new LevelSettings
            {
                Level = GameLevel.Master,
                DisplayName = "SEVİYE 3 · BÜYÜK TUZAK",
                DurationSeconds = 35,
                ColorCount = 6,
                RandomTask = true,
                WrongAnswerTimePenalty = 2,
                CorrectAnswerPoints = 15,
                StreakTarget = 4,
                StreakBonus = 10,
                Description = "Altı renk, değişen görev ve yanlış cevapta iki saniyelik zaman cezası."
            },
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Geçersiz oyun seviyesi.")
        };
    }
}
