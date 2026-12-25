namespace RenkTuzagi.Models;

/// <summary>
/// Bir oyun oturumunun veritabanına yazılan sonucu.
/// </summary>
public sealed class GameResult
{
    public int ResultId { get; set; }
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public int Level { get; init; }
    public string LevelName { get; init; } = string.Empty;
    public int Score { get; init; }
    public int CorrectCount { get; init; }
    public int WrongCount { get; init; }
    public double AverageReactionMs { get; init; }
    public int PlayedSeconds { get; init; }
    public DateTime PlayedAt { get; init; }

    /// <summary>"Yazı rengi" sorularındaki ortalama tepki süresi (ms). Soru yoksa 0.</summary>
    public double InkReactionMs { get; init; }

    /// <summary>"Kelimenin anlamı" sorularındaki ortalama tepki süresi (ms). Soru yoksa 0.</summary>
    public double WordReactionMs { get; init; }

    /// <summary>Sonuç ekranının başlığı.</summary>
    public string Headline
    {
        get
        {
            if (TotalAnswers == 0) return "Bu tur cevap yok";
            if (AccuracyPercentage >= 90) return "Odakta harikasın!";
            if (AccuracyPercentage >= 75) return "Dikkatin yerinde!";
            if (AccuracyPercentage >= 50) return "Isınıyorsun!";
            return "Bu tur tuzaklar kazandı!";
        }
    }

    /// <summary>Doğru/yanlış oranı ve tepki süresine göre kısa oyun analizi.</summary>
    public string Analysis
    {
        get
        {
            if (TotalAnswers == 0)
                return "Analiz için en az bir soruyu cevaplaman gerekiyor.";

            string accuracy = AccuracyPercentage >= 90
                ? "Çeldiricilere neredeyse hiç kapılmadın."
                : AccuracyPercentage >= 75
                    ? "Çoğu tuzağı fark ettin, birkaçında kelime seni yakaladı."
                    : "Acele ettiğinde otomatik okuma alışkanlığı devreye giriyor olabilir.";

            string speed = AverageReactionMs < 1200
                ? "Hızın da yüksek."
                : AccuracyPercentage >= 75
                    ? "Sırada biraz daha hızlanmak var."
                    : "Önce görev satırını oku, sonra seç.";

            string stroop = InkReactionMs > 0 && WordReactionMs > 0 && InkReactionMs > WordReactionMs
                ? $" Yazı rengini söylemek sende {InkReactionMs - WordReactionMs:0} ms daha uzun sürdü."
                : string.Empty;

            return $"{accuracy} {speed}{stroop}";
        }
    }

    /// <summary>Doğruluk ve hıza göre oyun sonu rozeti.</summary>
    public string Badge
    {
        get
        {
            if (TotalAnswers < 5) return "Yeni Başlayan";
            if (AccuracyPercentage >= 95 && AverageReactionMs < 1200) return "Şimşek Refleks";
            if (AccuracyPercentage >= 95) return "Tuzağa Düşmez";
            if (AccuracyPercentage >= 75 && AverageReactionMs < 1200) return "Hızlı Tetik";
            if (AccuracyPercentage >= 75) return "Dikkatli Göz";
            return "Acemi Avcı";
        }
    }

    public int TotalAnswers => CorrectCount + WrongCount;

    public double AccuracyPercentage => TotalAnswers == 0
        ? 0
        : (double)CorrectCount / TotalAnswers * 100;
}
