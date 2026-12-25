namespace RenkTuzagi.Models;

/// <summary>
/// Skor tablosunda bir oyuncunun özet bilgisi. Parola bilgisi içermez.
/// </summary>
public sealed class PlayerSummary
{
    public int Rank { get; set; }
    public string Username { get; init; } = string.Empty;
    public int GameCount { get; init; }
    public int BestScore { get; init; }
    public int BestLevel1 { get; init; }
    public int BestLevel2 { get; init; }
    public int BestLevel3 { get; init; }
    public int TotalCorrect { get; init; }
    public int TotalWrong { get; init; }
    public DateTime RegisteredAt { get; init; }
}
