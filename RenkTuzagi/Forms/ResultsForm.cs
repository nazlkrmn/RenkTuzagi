using System.Text;
using RenkTuzagi.Models;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

public partial class ResultsForm : Form
{
    private static readonly string[] Facts =
    {
        "Stroop etkisi adını, bu deneyi 1935'te yayımlayan psikolog J. Ridley Stroop'tan alır.",
        "İyi okuyan biri için kelimeyi okumak neredeyse otomatiktir; yazı rengini söylemek bu yüzden zorlaşır.",
        "Stroop testi psikolojide seçici dikkati ve otomatik tepkiyi bastırmayı incelemek için kullanılır.",
        "Bilmediğin bir alfabeyle yazılmış renk adları seni şaşırtmaz, çünkü anlamı araya girmez."
    };

    private readonly AppUser _user;
    private readonly System.Windows.Forms.Timer _scoreTimer = new() { Interval = 25 };
    private readonly GameResult _result;

    public ResultsForm(AppUser user, GameResult result)
    {
        _user = user;
        _result = result;
        InitializeComponent();
        Theme.StylePrimary(btnSaveReport);
        Theme.StyleSecondary(btnBack);

        lblLevel.Text = result.LevelName;
        lblTitle.Text = result.Headline;
        lblAnalysis.Text = result.Analysis;
        Controls.Add(new BadgeView(result.Badge, true, 1, false)
        {
            Location = new Point(lblBadge.Right + 16, lblBadge.Top - 85),
            Size = new Size(120, 130),
            BackColor = BackColor
        });
        lblFact.Text = "Biliyor muydun? " + Facts[new Random().Next(Facts.Length)];
        lblBadge.Text = "ROZETİN: " + result.Badge.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
        lblScore.Text = result.Score.ToString("N0");
        lblCorrect.Text = result.CorrectCount.ToString();
        lblWrong.Text = result.WrongCount.ToString();
        lblAccuracy.Text = $"%{result.AccuracyPercentage:0.0}";
        lblReaction.Text = result.AverageReactionMs <= 0
            ? "—"
            : $"{result.AverageReactionMs:0} ms";
        lblMessage.Text = result.TotalAnswers == 0
            ? "Bu oturumda yanıt verilmedi. Bir sonraki denemede oyuna biraz daha erken başlayabilirsin."
            : $"{result.TotalAnswers} soruyu yanıtladın. İstatistikler ekranından gelişimini takip edebilirsin.";

        // Puan sıfırdan sonuca doğru sayarak görünür.
        lblScore.Text = "0";
        int step = 0;
        _scoreTimer.Tick += (_, _) =>
        {
            step++;
            lblScore.Text = (result.Score * step / 40).ToString("N0");
            if (step >= 40)
                _scoreTimer.Stop();
        };
        Shown += (_, _) => _scoreTimer.Start();
        FormClosed += (_, _) => _scoreTimer.Dispose();

        btnSaveReport.Click += BtnSaveReport_Click;
        btnBack.Click += (_, _) => Close();
    }

    private void BtnSaveReport_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Sonuç karnesini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"RenkTuzagi_{_user.Username}_{DateTime.Now:yyyyMMdd_HHmm}.txt",
            DefaultExt = "txt",
            AddExtension = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        string report = BuildReport();
        File.WriteAllText(dialog.FileName, report, new UTF8Encoding(true));
        MessageBox.Show("Sonuç karnesi seçtiğin konuma kaydedildi.", "Dosya kaydedildi",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private string BuildReport()
    {
        var builder = new StringBuilder();
        builder.AppendLine("========================================");
        builder.AppendLine("             RENK TUZAĞI");
        builder.AppendLine("              SONUÇ KARNESİ");
        builder.AppendLine("========================================");
        builder.AppendLine($"Oyuncu              : {_user.Username}");
        builder.AppendLine($"Seviye              : {_result.LevelName}");
        builder.AppendLine($"Oynanma tarihi      : {_result.PlayedAt:dd.MM.yyyy HH:mm:ss}");
        builder.AppendLine($"Oyun süresi         : {_result.PlayedSeconds} saniye");
        builder.AppendLine("----------------------------------------");
        builder.AppendLine($"Toplam puan         : {_result.Score}");
        builder.AppendLine($"Rozet               : {_result.Badge}");
        builder.AppendLine($"Doğru cevap         : {_result.CorrectCount}");
        builder.AppendLine($"Yanlış cevap        : {_result.WrongCount}");
        builder.AppendLine($"Toplam cevap        : {_result.TotalAnswers}");
        builder.AppendLine($"Başarı oranı        : %{_result.AccuracyPercentage:0.0}");
        builder.AppendLine($"Ort. tepki süresi   : {_result.AverageReactionMs:0} ms");
        if (_result.InkReactionMs > 0)
            builder.AppendLine($"Yazı rengi soruları : {_result.InkReactionMs:0} ms");
        if (_result.WordReactionMs > 0)
            builder.AppendLine($"Kelime soruları     : {_result.WordReactionMs:0} ms");
        builder.AppendLine("========================================");
        builder.AppendLine("Analiz: " + _result.Analysis);
        builder.AppendLine("Not: Tepki süresi, cevap butonuna basılan an ile sorunun gösterildiği an arasındaki sürenin ortalamasıdır.");
        builder.AppendLine("Renk Tuzağı - C# Windows Forms / SQLite");
        return builder.ToString();
    }
}
