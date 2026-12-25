using System.Globalization;
using System.Text;
using RenkTuzagi.Models;

namespace RenkTuzagi.Services;

/// <summary>
/// Uygulamanın dosyalama işlemleri:
/// - oyun_kurallari.txt  : yoksa oluşturulur (yazma), Yardım menüsünden okunur (okuma)
/// - oyun_gunlugu.txt    : her bitirilen oyunda sonuna satır eklenir (ekleme), menüden okunur
/// - CSV dışa aktarma    : istatistik ekranındaki geçmiş tablosu .csv dosyasına yazılır
/// </summary>
public static class FileService
{
    private static readonly string DataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RenkTuzagi");

    public static string RulesPath => Path.Combine(DataFolder, "oyun_kurallari.txt");
    public static string GameLogPath => Path.Combine(DataFolder, "oyun_gunlugu.txt");

    /// <summary>Kurallar dosyası yoksa varsayılan içerikle oluşturur, ardından dosyayı okuyup döndürür.</summary>
    public static string ReadRules()
    {
        Directory.CreateDirectory(DataFolder);

        // Eski sürümden kalan kurallar dosyası varsa güncel metinle değiştirilir.
        if (!File.Exists(RulesPath) || !File.ReadAllText(RulesPath).Contains("45 sn, 4 renk"))
            File.WriteAllText(RulesPath, BuildDefaultRules(), new UTF8Encoding(true));

        return File.ReadAllText(RulesPath, Encoding.UTF8);
    }

    /// <summary>Bitirilen her oyunu günlük dosyasının sonuna tek satır olarak ekler.</summary>
    public static void AppendGameLog(GameResult result)
    {
        Directory.CreateDirectory(DataFolder);
        string line = string.Format(CultureInfo.InvariantCulture,
            "{0:dd.MM.yyyy HH:mm:ss} | {1} | {2} | Puan: {3} | Doğru: {4} | Yanlış: {5} | Ort. tepki: {6:0} ms{7}",
            result.PlayedAt, result.Username, result.LevelName, result.Score,
            result.CorrectCount, result.WrongCount, result.AverageReactionMs, Environment.NewLine);
        File.AppendAllText(GameLogPath, line, Encoding.UTF8);
    }

    /// <summary>Günlük dosyasının son satırlarını okur. Dosya yoksa boş liste döner.</summary>
    public static List<string> ReadLastLogLines(int count)
    {
        if (!File.Exists(GameLogPath))
            return new List<string>();

        string[] lines = File.ReadAllLines(GameLogPath, Encoding.UTF8);
        return lines.Where(l => !string.IsNullOrWhiteSpace(l))
            .TakeLast(Math.Max(1, count))
            .ToList();
    }

    /// <summary>Oyun geçmişini Excel ile açılabilen noktalı virgüllü CSV dosyasına yazar.</summary>
    public static void ExportResultsToCsv(string filePath, IEnumerable<GameResult> results)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Tarih;Oyuncu;Seviye;Puan;Dogru;Yanlis;Basari (%);Ort. Tepki (ms);Sure (sn)");

        foreach (GameResult r in results.OrderBy(r => r.PlayedAt))
        {
            builder.AppendLine(string.Join(";",
                r.PlayedAt.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                Clean(r.Username),
                Clean(r.LevelName),
                r.Score.ToString(CultureInfo.InvariantCulture),
                r.CorrectCount.ToString(CultureInfo.InvariantCulture),
                r.WrongCount.ToString(CultureInfo.InvariantCulture),
                r.AccuracyPercentage.ToString("0.0", CultureInfo.GetCultureInfo("tr-TR")),
                r.AverageReactionMs.ToString("0", CultureInfo.InvariantCulture),
                r.PlayedSeconds.ToString(CultureInfo.InvariantCulture)));
        }

        File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(true));
    }

    private static string Clean(string value) => value.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");

    private static string BuildDefaultRules()
    {
        var builder = new StringBuilder();
        builder.AppendLine("RENK TUZAĞI — NASIL OYNANIR?");
        builder.AppendLine();
        builder.AppendLine("Ekranda bir renk adı yazar; ancak yazı farklı bir renkle boyanmıştır.");
        builder.AppendLine("Görev satırı ne istiyorsa onu seç:");
        builder.AppendLine("  • YAZI RENGİNİ SEÇ   → kelimenin boyandığı rengi seç.");
        builder.AppendLine("  • KELİMENİN ANLAMINI SEÇ → yazan kelimeyi seç.");
        builder.AppendLine();
        builder.AppendLine("SEVİYELER");
        builder.AppendLine("  Seviye 1 · İlk Adım    : 45 sn, 4 renk, doğru = 10 puan.");
        builder.AppendLine("  Seviye 2 · Şaşırtmaca  : 40 sn, 5 renk, doğru = 12 puan, 3'lü seri = +5.");
        builder.AppendLine("  Seviye 3 · Büyük Tuzak : 35 sn, 6 renk, doğru = 15 puan, 4'lü seri = +10,");
        builder.AppendLine("                      yanlış cevap = -2 saniye.");
        builder.AppendLine();
        builder.AppendLine("SERİ ÇARPANI");
        builder.AppendLine("  Üst üste 5 doğruda puanlar x2, 10 doğruda x3 olur.");
        builder.AppendLine();
        builder.AppendLine("SEVİYE KİLİTLERİ");
        builder.AppendLine($"  Seviye 2, Seviye 1'de en az {LevelUnlocks.Level2RequiredScore} puan alınca açılır.");
        builder.AppendLine($"  Seviye 3, Seviye 2'de en az {LevelUnlocks.Level3RequiredScore} puan alınca açılır.");
        builder.AppendLine();
        builder.AppendLine("KISAYOLLAR");
        builder.AppendLine("  Enter : Oyuna başla");
        builder.AppendLine("  Esc   : Seviye seçimine dön");
        builder.AppendLine("  1-6   : Cevap ver");
        builder.AppendLine("  M     : Sesi aç/kapat");
        builder.AppendLine();
        builder.AppendLine("Not: Bu metin bir dosyadan okunmaktadır. Dosyayı düzenleyerek kuralları değiştirebilirsiniz.");
        return builder.ToString();
    }
}

/// <summary>Seviye kilidi eşiklerini tek yerde tutar.</summary>
public static class LevelUnlocks
{
    public const int Level2RequiredScore = 50;
    public const int Level3RequiredScore = 60;
}
