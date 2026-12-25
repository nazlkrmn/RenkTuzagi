using RenkTuzagi.Models;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

public partial class MainMenuForm : Form
{
    private readonly AppUser _user;

    // Kilit açıkken gösterilen orijinal buton metinleri.
    private const string Level1ButtonText = "İLK ADIMI AT  →";
    private const string Level2ButtonText = "ŞAŞIRMADAN GEÇ  →";
    private const string Level3ButtonText = "BÜYÜK TUZAĞA GİR  →";

    public MainMenuForm(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Theme.StyleMenu(menuMain);
        Theme.StylePrimary(btnLevel1);
        Theme.StylePrimary(btnLevel2);
        Theme.StylePrimary(btnLevel3);
        Theme.StyleSecondary(btnHistory);
        Theme.StyleSecondary(btnLeaderboard);
        Theme.StyleSecondary(btnBadges);
        Theme.StyleSecondary(btnLogout);

        // Türkçe büyük harf kuralı: i -> İ, ı -> I.
        lblWelcome.Text = $"MERHABA, {_user.Username.ToUpper(new System.Globalization.CultureInfo("tr-TR"))}";
        InitializeEffects();
        RefreshScores();

        btnLevel1.Click += (_, _) => OpenGame(GameLevel.Warmup);
        btnLevel2.Click += (_, _) => OpenGame(GameLevel.Focus);
        btnLevel3.Click += (_, _) => OpenGame(GameLevel.Master);
        btnHistory.Click += (_, _) => OpenHistory();
        btnLogout.Click += (_, _) => Close();
        menuLogout.Click += (_, _) => Close();
        menuHistory.Click += (_, _) => OpenHistory();
        btnLeaderboard.Click += (_, _) => OpenLeaderboard();
        menuLeaderboard.Click += (_, _) => OpenLeaderboard();
        btnBadges.Click += (_, _) => OpenBadges();
        menuBadges.Click += (_, _) => OpenBadges();
        menuExportCsv.Click += (_, _) => ExportHistoryCsv();
        menuRules.Click += (_, _) => ShowRules();
        menuGameLog.Click += (_, _) => ShowGameLog();
    }

    /// <summary>
    /// Kişisel en iyi skoru, her seviyenin en iyi puanını ve seviye kilitlerini günceller.
    /// </summary>
    private void RefreshScores()
    {
        lblBestScore.Text = DatabaseService.GetBestScore(_user.UserId).ToString("N0");

        int best1 = DatabaseService.GetBestScoreForLevel(_user.UserId, (int)GameLevel.Warmup);
        int best2 = DatabaseService.GetBestScoreForLevel(_user.UserId, (int)GameLevel.Focus);
        int best3 = DatabaseService.GetBestScoreForLevel(_user.UserId, (int)GameLevel.Master);

        ApplyLevelState(btnLevel1, lblLevel1Status, Level1ButtonText, true, best1, string.Empty);
        ApplyLevelState(btnLevel2, lblLevel2Status, Level2ButtonText, IsUnlocked(GameLevel.Focus, best1, best2), best2,
            $"Seviye 1'de {LevelUnlocks.Level2RequiredScore} puan gerekli (şu an {best1})");
        ApplyLevelState(btnLevel3, lblLevel3Status, Level3ButtonText, IsUnlocked(GameLevel.Master, best1, best2), best3,
            $"Seviye 2'de {LevelUnlocks.Level3RequiredScore} puan gerekli (şu an {best2})");
    }

    private static bool IsUnlocked(GameLevel level, int best1, int best2)
    {
        return level switch
        {
            GameLevel.Warmup => true,
            GameLevel.Focus => best1 >= LevelUnlocks.Level2RequiredScore,
            GameLevel.Master => best2 >= LevelUnlocks.Level3RequiredScore,
            _ => false
        };
    }

    private static void ApplyLevelState(Button button, Label status, string openText, bool unlocked, int best, string lockReason)
    {
        if (unlocked)
        {
            Theme.StylePrimary(button);
            button.Text = openText;
            status.ForeColor = Theme.Success;
            status.Text = best > 0 ? $"En iyi puanın: {best:N0}" : "Henüz oynanmadı";
        }
        else
        {
            Theme.StyleSecondary(button);
            button.ForeColor = Theme.Muted;
            button.Text = "KİLİTLİ";
            status.ForeColor = Theme.Warning;
            status.Text = "Kilit: " + lockReason;
        }

        button.Tag = unlocked;
    }

    private void OpenGame(GameLevel level)
    {
        Button button = level switch
        {
            GameLevel.Focus => btnLevel2,
            GameLevel.Master => btnLevel3,
            _ => btnLevel1
        };

        if (button.Tag is bool unlocked && !unlocked)
        {
            string requirement = level == GameLevel.Focus
                ? $"Bu seviyeyi açmak için Seviye 1'de en az {LevelUnlocks.Level2RequiredScore} puan almalısın."
                : $"Bu seviyeyi açmak için Seviye 2'de en az {LevelUnlocks.Level3RequiredScore} puan almalısın.";
            MessageBox.Show(requirement, "Seviye kilitli", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int previousBest = DatabaseService.GetBestScore(_user.UserId);
        bool level2WasLocked = !(btnLevel2.Tag is bool l2 && l2);
        bool level3WasLocked = !(btnLevel3.Tag is bool l3 && l3);

        using (var gameForm = new GameForm(_user, level))
        {
            Hide();
            gameForm.ShowDialog(this);
        }

        RefreshScores();
        Show();
        Activate();

        if (level2WasLocked && btnLevel2.Tag is bool now2 && now2)
            Celebrate("SEVİYE 2 · ŞAŞIRTMACA");
        else if (level3WasLocked && btnLevel3.Tag is bool now3 && now3)
            Celebrate("SEVİYE 3 · BÜYÜK TUZAK");
        else if (DatabaseService.GetBestScore(_user.UserId) > previousBest && previousBest > 0)
            MessageBox.Show("Yeni kişisel rekor!", "Rekor", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OpenLeaderboard()
    {
        using var leaderboardForm = new LeaderboardForm();
        leaderboardForm.ShowDialog(this);
    }

    private void Celebrate(string levelName)
    {
        using var celebration = new CelebrationForm(levelName);
        celebration.ShowDialog(this);
    }

    private void OpenBadges()
    {
        using var badgeForm = new BadgeForm(_user);
        badgeForm.ShowDialog(this);
    }

    private void OpenHistory()
    {
        using var historyForm = new HistoryForm(_user);
        historyForm.ShowDialog(this);
    }

    /// <summary>Dosyalama: oyun geçmişini CSV dosyasına yazar.</summary>
    private void ExportHistoryCsv()
    {
        List<GameResult> results = DatabaseService.GetRecentResults(_user.UserId, 200);
        if (results.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak oyun kaydı yok. Önce bir oyun tamamla.", "Kayıt yok",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Oyun geçmişini CSV olarak kaydet",
            Filter = "CSV dosyası (*.csv)|*.csv",
            FileName = $"RenkTuzagi_{_user.Username}_gecmis_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            DefaultExt = "csv",
            AddExtension = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            FileService.ExportResultsToCsv(dialog.FileName, results);
            MessageBox.Show($"{results.Count} oyun kaydı CSV dosyasına yazıldı.", "Dosya kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + exception.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Dosyalama: oyun_kurallari.txt dosyasını okur (yoksa önce oluşturur).</summary>
    private void ShowRules()
    {
        try
        {
            string rules = FileService.ReadRules();
            MessageBox.Show(rules, "Nasıl oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show("Kurallar dosyası okunamadı:\n" + exception.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Dosyalama: oyun_gunlugu.txt dosyasının son satırlarını okur.</summary>
    private void ShowGameLog()
    {
        try
        {
            List<string> lines = FileService.ReadLastLogLines(15);
            string text = lines.Count == 0
                ? "Günlük dosyası henüz boş. Bir oyun bitirdiğinde sonuç buraya eklenir."
                : string.Join(Environment.NewLine, lines);
            MessageBox.Show(text + Environment.NewLine + Environment.NewLine + "Dosya: " + FileService.GameLogPath,
                "Oyun günlüğü", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show("Günlük dosyası okunamadı:\n" + exception.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
