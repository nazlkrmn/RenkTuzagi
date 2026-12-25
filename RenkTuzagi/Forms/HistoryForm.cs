using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;
using RenkTuzagi.Models;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

public partial class HistoryForm : Form
{
    private readonly AppUser _user;
    private List<GameResult> _results = new();

    public HistoryForm(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Theme.StyleSecondary(btnClose);
        Theme.StyleSecondary(btnExportCsv);
        Theme.StyleSecondary(btnSaveCharts);
        Theme.StyleSecondary(btnClear);
        btnClear.ForeColor = Theme.Danger;
        btnClear.Click += BtnClear_Click;
        AutoScroll = true; // küçük ekranlarda tablonun altına kaydırılabilir
        btnClose.Click += (_, _) => Close();
        CancelButton = btnClose; // Esc de geri döner
        ControlBox = false;      // pencere yalnızca GERİ düğmesiyle kapanır
        btnExportCsv.Click += BtnExportCsv_Click;
        btnSaveCharts.Click += BtnSaveCharts_Click;
        ConfigureGrid();
        LoadHistory();

        _animationTimer.Tick += AnimationTimer_Tick;
        Shown += (_, _) => StartChartAnimation();
        FormClosed += (_, _) => _animationTimer.Dispose();
    }

    private readonly System.Windows.Forms.Timer _animationTimer = new() { Interval = 20 };
    private readonly List<(DataPoint Point, double Target)> _animatedPoints = new();
    private int _animationStep;
    private const int AnimationSteps = 45;

    /// <summary>Grafik değerlerini sıfırdan gerçek değerlerine doğru büyütür.</summary>
    private void StartChartAnimation()
    {
        _animatedPoints.Clear();
        foreach (Chart chart in new[] { chartCorrectWrong, chartReaction, chartLevelBest, chartStroop })
        {
            double max = 0;
            foreach (Series series in chart.Series)
            {
                foreach (DataPoint point in series.Points)
                {
                    double target = point.YValues[0];
                    max = Math.Max(max, target);
                    _animatedPoints.Add((point, target));
                    point.YValues[0] = 0;
                }
            }

            // Eksen animasyon boyunca sabit kalsın diye üst sınır baştan belirlenir.
            chart.ChartAreas[0].AxisY.Minimum = 0;
            chart.ChartAreas[0].AxisY.Maximum = NiceMaximum(max);
            chart.Invalidate();
        }

        _animationStep = 0;
        _animationTimer.Start();
    }

    private static double NiceMaximum(double value)
    {
        if (value <= 0)
            return 10;

        double padded = value * 1.15;
        double unit = Math.Pow(10, Math.Floor(Math.Log10(padded))) / 2;
        return Math.Ceiling(padded / unit) * unit;
    }

    private void AnimationTimer_Tick(object? sender, EventArgs e)
    {
        _animationStep++;
        double t = (double)_animationStep / AnimationSteps;
        double eased = 1 - Math.Pow(1 - t, 3); // sona doğru yavaşlar

        foreach (var (point, target) in _animatedPoints)
            point.YValues[0] = Math.Round(target * eased);

        chartCorrectWrong.Invalidate();
        chartReaction.Invalidate();
        chartLevelBest.Invalidate();
        chartStroop.Invalidate();

        if (_animationStep >= AnimationSteps)
            _animationTimer.Stop();
    }

    private void ConfigureGrid()
    {
        dgvHistory.AutoGenerateColumns = false;
        dgvHistory.Columns.Clear();
        dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "TARİH",
            DataPropertyName = nameof(GameResult.PlayedAt),
            FillWeight = 125,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
        });
        dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "SEVİYE",
            DataPropertyName = nameof(GameResult.LevelName),
            FillWeight = 120
        });
        dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "PUAN",
            DataPropertyName = nameof(GameResult.Score),
            FillWeight = 70,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "DOĞRU",
            DataPropertyName = nameof(GameResult.CorrectCount),
            FillWeight = 65
        });
        dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "YANLIŞ",
            DataPropertyName = nameof(GameResult.WrongCount),
            FillWeight = 65
        });
        dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "BAŞARI",
            DataPropertyName = nameof(GameResult.AccuracyPercentage),
            FillWeight = 75,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0'%'" }
        });
        dgvHistory.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "ORT. TEPKİ (ms)",
            DataPropertyName = nameof(GameResult.AverageReactionMs),
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
    }

    private void LoadHistory()
    {
        List<GameResult> results = DatabaseService.GetRecentResults(_user.UserId, 30);
        _results = results;
        dgvHistory.DataSource = results;

        int totalCorrect = results.Sum(r => r.CorrectCount);
        int totalWrong = results.Sum(r => r.WrongCount);
        double averageReaction = results.Where(r => r.AverageReactionMs > 0)
            .Select(r => r.AverageReactionMs)
            .DefaultIfEmpty(0)
            .Average();

        lblSummary.Text = $"{results.Count} oyun  ·  {totalCorrect} doğru  ·  {totalWrong} yanlış  ·  ortalama tepki {averageReaction:0} ms";
        lblEmptyState.Visible = results.Count == 0;

        ConfigureCorrectWrongChart(totalCorrect, totalWrong);
        ConfigureReactionChart(results);
        ConfigureLevelBestChart(results);
        ConfigureStroopChart(results);
    }

    private void ConfigureLevelBestChart(List<GameResult> results)
    {
        chartLevelBest.Series.Clear();
        chartLevelBest.ChartAreas.Clear();
        chartLevelBest.Titles.Clear();

        var area = new ChartArea("LevelArea");
        area.BackColor = Theme.Panel;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisY.MajorGrid.LineColor = Color.FromArgb(47, 53, 64);
        area.AxisX.LabelStyle.ForeColor = Theme.Muted;
        area.AxisY.LabelStyle.ForeColor = Theme.Muted;
        area.AxisX.LineColor = Color.FromArgb(84, 92, 108);
        area.AxisY.LineColor = Color.FromArgb(84, 92, 108);
        chartLevelBest.ChartAreas.Add(area);
        chartLevelBest.Titles.Add("SEVİYELERE GÖRE EN İYİ PUAN");
        chartLevelBest.Titles[0].ForeColor = Theme.Text;
        chartLevelBest.Titles[0].Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        var series = new Series("En iyi puan")
        {
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            LabelForeColor = Theme.Text,
            ChartArea = "LevelArea"
        };

        string[] names = { "Seviye 1", "Seviye 2", "Seviye 3" };
        Color[] colors = { Theme.Accent, Theme.Warning, Theme.Danger };
        for (int level = 1; level <= 3; level++)
        {
            int best = DatabaseService.GetBestScoreForLevel(_user.UserId, level);
            int index = series.Points.AddXY(names[level - 1], best);
            series.Points[index].Color = colors[level - 1];
        }

        chartLevelBest.Series.Add(series);
    }

    /// <summary>
    /// Stroop etkisi: yazı rengini söylemek, kelimeyi okumaktan genellikle daha uzun sürer.
    /// Yalnızca iki soru türü de sorulan (Seviye 2 ve 3) oyunlar karşılaştırılır.
    /// </summary>
    private void ConfigureStroopChart(List<GameResult> results)
    {
        chartStroop.Series.Clear();
        chartStroop.ChartAreas.Clear();
        chartStroop.Titles.Clear();

        List<GameResult> mixed = results.Where(r => r.InkReactionMs > 0 && r.WordReactionMs > 0).ToList();
        double ink = mixed.Select(r => r.InkReactionMs).DefaultIfEmpty(0).Average();
        double word = mixed.Select(r => r.WordReactionMs).DefaultIfEmpty(0).Average();

        var area = new ChartArea("StroopArea");
        area.BackColor = Theme.Panel;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisY.MajorGrid.LineColor = Color.FromArgb(47, 53, 64);
        area.AxisX.LabelStyle.ForeColor = Theme.Muted;
        area.AxisY.LabelStyle.ForeColor = Theme.Muted;
        chartStroop.ChartAreas.Add(area);
        chartStroop.Titles.Add(mixed.Count == 0
            ? "STROOP ETKİSİ\n(Seviye 2 veya 3 oyna)"
            : $"STROOP ETKİSİ\nfark: {ink - word:+0;-0;0} ms");
        chartStroop.Titles[0].ForeColor = Theme.Text;
        chartStroop.Titles[0].Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        var series = new Series("Tepki (ms)")
        {
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = true,
            LabelFormat = "0",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            LabelForeColor = Theme.Text,
            ChartArea = "StroopArea"
        };
        int inkIndex = series.Points.AddXY("Yazı rengi", ink);
        series.Points[inkIndex].Color = Theme.Accent;
        int wordIndex = series.Points.AddXY("Kelime", word);
        series.Points[wordIndex].Color = Theme.Success;
        chartStroop.Series.Add(series);
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        if (_results.Count == 0)
        {
            MessageBox.Show("Silinecek oyun kaydı yok.", "Kayıt yok",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult answer = MessageBox.Show(
            "Bütün oyun geçmişin, skorların, rozetlerin ve seviye kilitlerin sıfırlanacak.\n" +
            "Bu işlem geri alınamaz. Devam edilsin mi?",
            "Geçmişi temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
            return;

        _animationTimer.Stop();
        DatabaseService.DeleteResults(_user.UserId);
        LoadHistory();
        StartChartAnimation();
    }

    private void BtnExportCsv_Click(object? sender, EventArgs e)
    {
        if (_results.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak oyun kaydı yok.", "Kayıt yok",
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
            FileService.ExportResultsToCsv(dialog.FileName, _results);
            MessageBox.Show("Oyun geçmişi CSV dosyasına kaydedildi.", "Dosya kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + exception.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Üç grafiği seçilen konuma PNG resim dosyası olarak kaydeder.</summary>
    private void BtnSaveCharts_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Grafikleri PNG olarak kaydet",
            Filter = "PNG resmi (*.png)|*.png",
            FileName = $"RenkTuzagi_{_user.Username}_grafik.png",
            DefaultExt = "png",
            AddExtension = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            string folder = Path.GetDirectoryName(dialog.FileName) ?? Environment.CurrentDirectory;
            string baseName = Path.GetFileNameWithoutExtension(dialog.FileName);
            chartCorrectWrong.SaveImage(Path.Combine(folder, baseName + "_dogru_yanlis.png"), ChartImageFormat.Png);
            chartReaction.SaveImage(Path.Combine(folder, baseName + "_tepki_suresi.png"), ChartImageFormat.Png);
            chartLevelBest.SaveImage(Path.Combine(folder, baseName + "_seviye_puan.png"), ChartImageFormat.Png);
            chartStroop.SaveImage(Path.Combine(folder, baseName + "_stroop.png"), ChartImageFormat.Png);
            MessageBox.Show("Dört grafik PNG dosyası olarak kaydedildi:\n" + folder, "Grafikler kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show("Grafikler kaydedilemedi:\n" + exception.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigureCorrectWrongChart(int correct, int wrong)
    {
        chartCorrectWrong.Series.Clear();
        chartCorrectWrong.ChartAreas.Clear();
        chartCorrectWrong.Titles.Clear();

        var area = new ChartArea("AccuracyArea");
        area.BackColor = Theme.Panel;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisY.MajorGrid.LineColor = Color.FromArgb(47, 53, 64);
        area.AxisX.LabelStyle.ForeColor = Theme.Muted;
        area.AxisY.LabelStyle.ForeColor = Theme.Muted;
        area.AxisX.LineColor = Color.FromArgb(84, 92, 108);
        area.AxisY.LineColor = Color.FromArgb(84, 92, 108);
        chartCorrectWrong.ChartAreas.Add(area);
        chartCorrectWrong.Titles.Add("DOĞRU / YANLIŞ CEVAP SAYISI");
        chartCorrectWrong.Titles[0].ForeColor = Theme.Text;
        chartCorrectWrong.Titles[0].Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        var series = new Series("Cevaplar")
        {
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            LabelForeColor = Theme.Text,
            ChartArea = "AccuracyArea"
        };
        int correctPointIndex = series.Points.AddXY("Doğru", correct);
        series.Points[correctPointIndex].Color = Theme.Success;
        int wrongPointIndex = series.Points.AddXY("Yanlış", wrong);
        series.Points[wrongPointIndex].Color = Theme.Danger;
        chartCorrectWrong.Series.Add(series);
    }

    private void ConfigureReactionChart(List<GameResult> results)
    {
        chartReaction.Series.Clear();
        chartReaction.ChartAreas.Clear();
        chartReaction.Titles.Clear();

        var area = new ChartArea("ReactionArea");
        area.BackColor = Theme.Panel;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisY.MajorGrid.LineColor = Color.FromArgb(47, 53, 64);
        area.AxisX.LabelStyle.ForeColor = Theme.Muted;
        area.AxisY.LabelStyle.ForeColor = Theme.Muted;
        area.AxisX.LineColor = Color.FromArgb(84, 92, 108);
        area.AxisY.LineColor = Color.FromArgb(84, 92, 108);
        area.AxisY.Title = "Milisaniye (ms)";
        area.AxisY.TitleForeColor = Theme.Muted;
        chartReaction.ChartAreas.Add(area);
        chartReaction.Titles.Add("ORTALAMA TEPKİ SÜRESİ");
        chartReaction.Titles[0].ForeColor = Theme.Text;
        chartReaction.Titles[0].Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        var series = new Series("Ortalama tepki")
        {
            ChartType = SeriesChartType.Line,
            BorderWidth = 3,
            Color = Theme.Accent,
            MarkerStyle = MarkerStyle.Circle,
            MarkerSize = 8,
            MarkerColor = Theme.Accent,
            ChartArea = "ReactionArea"
        };

        List<GameResult> ordered = results.OrderBy(r => r.PlayedAt).ToList();
        for (int i = 0; i < ordered.Count; i++)
        {
            if (ordered[i].AverageReactionMs > 0)
                series.Points.AddXY($"Oyun {i + 1}", ordered[i].AverageReactionMs);
        }

        chartReaction.Series.Add(series);
    }
}
