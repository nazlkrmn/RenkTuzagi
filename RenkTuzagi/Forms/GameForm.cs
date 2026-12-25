using System.Diagnostics;
using System.Drawing;
using RenkTuzagi.Models;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

public partial class GameForm : Form
{
    private readonly AppUser _user;
    private readonly LevelSettings _settings;
    private readonly System.Windows.Forms.Timer _gameTimer;
    private readonly Stopwatch _reactionWatch = new();
    private readonly Random _random = new();
    private readonly List<double> _reactionTimes = new();
    private readonly List<double> _inkTimes = new();
    private readonly List<double> _wordTimes = new();
    private readonly System.Windows.Forms.Timer _countdownTimer = new() { Interval = 700 };
    private readonly System.Windows.Forms.Timer _flashTimer = new() { Interval = 160 };
    private int _countdown;
    private bool _countingDown;
    private readonly Button[] _optionButtons;
    private readonly (string Name, Color Color)[] _colorCatalog =
    {
        ("KIRMIZI", Color.FromArgb(255, 83, 99)),
        ("MAVİ", Color.FromArgb(83, 151, 255)),
        ("YEŞİL", Color.FromArgb(57, 201, 146)),
        ("SARI", Color.FromArgb(255, 202, 74)),
        ("MOR", Color.FromArgb(181, 124, 255)),
        ("PEMBE", Color.FromArgb(255, 105, 190))
    };

    private string _wordColor = string.Empty;
    private string _inkColor = string.Empty;
    private string _correctAnswer = string.Empty;
    private bool _askingForInk = true;
    private bool _roundStarted;
    private bool _gameFinished;
    private int _remainingSeconds;
    private int _score;
    private int _correctCount;
    private int _wrongCount;
    private int _questionCount;
    private int _currentStreak;
    private float _appliedStimulusFontSize = -1f;
    private bool _isApplyingLayout;

    public GameForm(AppUser user, GameLevel level)
    {
        _user = user;
        _settings = LevelSettings.For(level);
        _remainingSeconds = _settings.DurationSeconds;

        InitializeComponent();

        // DPI / ekran boyutu farklarından etkilenmemesi için formu ekrana sığdır.
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        Theme.StylePrimary(btnStartRound);
        btnStartRound.Enabled = true;
        btnStartRound.Visible = true;
        btnStartRound.BringToFront();
        btnExit.Visible = true;
        btnExit.Enabled = true;
        btnExit.BringToFront();
        KeyPreview = true;
        KeyDown += GameForm_KeyDown;
        Theme.StyleSecondary(btnExit);

        _optionButtons = new[] { btnRed, btnBlue, btnGreen, btnYellow, btnPurple, btnPink };
        for (int i = 0; i < _optionButtons.Length; i++)
        {
            Button button = _optionButtons[i];
            Theme.StyleSecondary(button);
            button.BackColor = _colorCatalog[i].Color;
            button.ForeColor = i == 3 ? Color.FromArgb(35, 39, 48) : Color.White;
            button.FlatAppearance.BorderColor = Color.FromArgb(225, 235, 248);
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button.TabStop = false;
            Theme.RoundCorners(button);
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(_colorCatalog[i].Color, 0.12f);
            button.UseVisualStyleBackColor = false;
            button.Click += OptionButton_Click;
            button.Enabled = false;
            button.Visible = i < _settings.ColorCount;
            button.Tag = _colorCatalog[i].Name;
            button.Text = $"{i + 1}  ·  {_colorCatalog[i].Name}";
        }

        lblLevelName.Text = _settings.DisplayName;
        lblTimeValue.Text = _remainingSeconds.ToString();
        lblInstruction.Text = _settings.Description;
        lblStimulus.Text = "HAZIR MISIN?";
        lblFeedback.Text = "Hazır olduğunda OYUNA BAŞLA (Enter). Cevaplar için 1-6 tuşlarını da kullanabilirsin.";
        lblHelp.Text = "1-6: cevap ver  ·  M: sesi aç/kapat  ·  Esc: seviye seçimi";
        progressTime.Maximum = _settings.DurationSeconds;
        progressTime.Value = _settings.DurationSeconds;

        _gameTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _gameTimer.Tick += GameTimer_Tick;
        btnStartRound.Click += BtnStartRound_Click;
        btnExit.Click += BtnExit_Click;
        InitializeEffects();
        _countdownTimer.Tick += CountdownTimer_Tick;
        _flashTimer.Tick += (_, _) =>
        {
            _flashTimer.Stop();
            panelPlay.BackColor = Theme.Panel;
        };
        FormClosed += (_, _) =>
        {
            _gameTimer.Dispose();
            _countdownTimer.Dispose();
            _flashTimer.Dispose();
        };
        Resize += (_, _) => ApplyResponsiveLayout();
        Shown += (_, _) => ApplyResponsiveLayout();
    }

    /// <summary>
    /// Tüm oyun kontrollerini gerçek pencere boyutuna göre yeniden yerleştirir.
    /// Böylece Windows ekran ölçeklendirmesi (%125 / %150) düğmeleri pencere dışına itemez.
    /// </summary>
    private void ApplyResponsiveLayout()
    {
        if (_isApplyingLayout || IsDisposed || !IsHandleCreated || ClientSize.Width < 700 || ClientSize.Height < 450)
            return;

        _isApplyingLayout = true;
        try
        {
            ResetEffects();
            int formWidth = ClientSize.Width;
            int formHeight = ClientSize.Height;
            int margin = Math.Clamp(formWidth / 55, 18, 30);
            int headerHeight = Math.Clamp(formHeight / 8, 96, 124);
            int contentWidth = Math.Max(1, formWidth - 2 * margin);

            panelHeader.SetBounds(margin, margin, contentWidth, headerHeight);
            progressTime.SetBounds(margin, margin + headerHeight + 10, contentWidth, 8);

            int playTop = progressTime.Bottom + margin;
            int playHeight = Math.Max(380, formHeight - playTop - margin);
            panelPlay.SetBounds(margin, playTop, contentWidth, playHeight);
            _panelHomeLeft = margin;

            int width = panelPlay.ClientSize.Width;
            int height = panelPlay.ClientSize.Height;
            int side = Math.Clamp(width / 38, 20, 34);
            int innerWidth = width - side * 2;

            // Üst başlık ve sayaçlar.
            // GERİ DÖN düğmesi üst bilgi çubuğunun sağ köşesindedir; böylece renk
            // butonlarından tamamen ayrıdır ve oyun sırasında yanlışlıkla tıklanmaz.
            int headerWidth = panelHeader.ClientSize.Width;
            int backWidth = Math.Clamp(headerWidth / 6, 160, 220);
            int backHeight = 40;
            btnExit.SetBounds(headerWidth - backWidth - 22, Math.Max(8, (headerHeight - backHeight) / 2), backWidth, backHeight);

            lblGameTitle.Location = new Point(24, 17);
            lblLevelName.Location = new Point(26, Math.Max(62, headerHeight / 2 + 8));
            int statsStart = (int)(headerWidth * 0.28);
            int statsEnd = btnExit.Left - 24;
            int statStep = Math.Max(90, (statsEnd - statsStart) / 4);
            Label[] captions = { lblTimeCaption, lblScoreCaption, lblQuestionCaption, lblStreakCaption };
            Label[] values = { lblTimeValue, lblScoreValue, lblQuestionValue, lblStreakValue };
            for (int i = 0; i < captions.Length; i++)
            {
                int x = statsStart + i * statStep;
                captions[i].Location = new Point(x, 17);
                values[i].Location = new Point(x, 45);
            }

            // Önce kelimenin yazı boyutu belirlenir; etiket yükseklikleri yazı tipine göre
            // hesaplandığı için Windows ölçeklendirmesinde harfler kesilmez.
            float stimulusSize = Math.Clamp(height * 0.08f, 32f, 66f);
            if (Math.Abs(stimulusSize - _appliedStimulusFontSize) > 0.5f)
            {
                Font previousFont = lblStimulus.Font;
                lblStimulus.Font = new Font("Segoe UI Black", stimulusSize, FontStyle.Bold);
                previousFont.Dispose();
                _appliedStimulusFontSize = stimulusSize;
            }

            int instructionHeight = lblInstruction.Font.Height + 8;
            int stimulusHeight = lblStimulus.Font.Height + 12;
            int feedbackHeight = lblFeedback.Font.Height + 8;
            int helpHeight = lblHelp.Font.Height + 8;
            int actionHeight = Math.Clamp(height / 10, 48, 60);

            int colorCount = Math.Clamp(_settings.ColorCount, 1, _optionButtons.Length);
            int perRow = colorCount <= 4 ? colorCount : 3;
            int rowCount = (colorCount + perRow - 1) / perRow;
            int gap = 20;

            // Butonlar dışındaki her şeyin kapladığı yükseklik; kalan alan butonlara verilir.
            int fixedHeight = instructionHeight + 8 + stimulusHeight + 4 + feedbackHeight + 20
                + 14 + helpHeight + 12 + actionHeight;
            int availableForRows = height - fixedHeight - 56 - (rowCount - 1) * gap;
            int optionHeight = Math.Clamp(availableForRows / rowCount, 44, rowCount == 1 ? 130 : 100);
            int rowsHeight = rowCount * optionHeight + (rowCount - 1) * gap;

            // İçerik kartın ortasında durur.
            int instructionY = Math.Max(40, (height - fixedHeight - rowsHeight) / 2);
            int stimulusY = instructionY + instructionHeight + 8;
            int feedbackY = stimulusY + stimulusHeight + 4;
            int firstRowY = feedbackY + feedbackHeight + 20;
            int helpY = firstRowY + rowsHeight + 14;
            int actionY = helpY + helpHeight + 12;

            lblSmallHeading.Location = new Point(side, 15);
            lblInstruction.SetBounds(side, instructionY, innerWidth, instructionHeight);
            lblInstruction.TextAlign = ContentAlignment.MiddleCenter;
            lblStimulus.SetBounds(side, stimulusY, innerWidth, stimulusHeight);
            lblStimulus.TextAlign = ContentAlignment.MiddleCenter;
            lblFeedback.SetBounds(side, feedbackY, innerWidth, feedbackHeight);
            lblFeedback.TextAlign = ContentAlignment.MiddleCenter;
            lblHelp.SetBounds(side, helpY, innerWidth, helpHeight);
            lblHelp.TextAlign = ContentAlignment.MiddleCenter;

            // Renk butonları eşit boyutlu, ortalanmış bir ızgaraya yerleşir:
            // 4 renk -> tek satır (4), 5 renk -> 3 + 2, 6 renk -> 3 + 3.
            int maxOptionWidth = perRow == 4 ? 260 : 300;
            int optionWidth = Math.Min(maxOptionWidth, (innerWidth - gap * (perRow - 1)) / perRow);
            for (int i = 0; i < _optionButtons.Length; i++)
            {
                Button button = _optionButtons[i];
                if (i >= colorCount)
                {
                    button.Visible = false;
                    continue;
                }

                int row = i / perRow;
                int column = i % perRow;
                int itemsInRow = Math.Min(perRow, colorCount - row * perRow);
                int rowWidth = itemsInRow * optionWidth + (itemsInRow - 1) * gap;
                int rowStart = (width - rowWidth) / 2;
                button.SetBounds(rowStart + column * (optionWidth + gap),
                    firstRowY + row * (optionHeight + gap),
                    optionWidth, optionHeight);
                button.Visible = true;
                button.BringToFront();
            }

            // Başlat düğmesi oyun kartında ortalanır.
            int startWidth = Math.Min(360, Math.Max(280, innerWidth / 3));
            btnStartRound.SetBounds((width - startWidth) / 2, actionY, startWidth, actionHeight);
            btnStartRound.Visible = !_roundStarted && !_gameFinished && !_countingDown;
            btnStartRound.Enabled = !_roundStarted && !_gameFinished && !_countingDown;
            btnStartRound.Text = "OYUNA BAŞLA";
            btnStartRound.BringToFront();

            btnExit.Visible = true;
            btnExit.Enabled = true;
            btnExit.Text = "← SEVİYE SEÇİMİ";
            btnExit.BringToFront();
        }
        finally
        {
            _isApplyingLayout = false;
        }
    }

    private void BtnStartRound_Click(object? sender, EventArgs e)
    {
        if (_roundStarted || _gameFinished || _countingDown)
            return;

        _countingDown = true;
        _countdown = 3;
        btnStartRound.Enabled = false;
        btnStartRound.Visible = false;
        lblInstruction.Text = "HAZIRLAN!";
        lblStimulus.Text = _countdown.ToString();
        SoundService.Tick();
        _countdownTimer.Start();
    }

    private void CountdownTimer_Tick(object? sender, EventArgs e)
    {
        _countdown--;
        if (_countdown > 0)
        {
            lblStimulus.Text = _countdown.ToString();
            SoundService.Tick();
            return;
        }

        _countdownTimer.Stop();
        _countingDown = false;
        StartRound();
    }

    private void StartRound()
    {
        _roundStarted = true;
        btnStartRound.Enabled = false;
        btnStartRound.Visible = false;
        ApplyResponsiveLayout();
        lblFeedback.Text = "Hızlı ol ama görevi doğru oku!";
        foreach (Button button in _optionButtons.Take(_settings.ColorCount))
            button.Enabled = true;

        GenerateQuestion();
        _reactionWatch.Restart();
        _gameTimer.Start();
    }

    private void GenerateQuestion()
    {
        string[] activeNames = _colorCatalog.Take(_settings.ColorCount).Select(c => c.Name).ToArray();
        _wordColor = activeNames[_random.Next(activeNames.Length)];

        do
        {
            _inkColor = activeNames[_random.Next(activeNames.Length)];
        }
        while (_inkColor == _wordColor);

        _askingForInk = !_settings.RandomTask || _random.Next(2) == 0;
        _correctAnswer = _askingForInk ? _inkColor : _wordColor;

        lblStimulus.Text = _wordColor;
        lblStimulus.ForeColor = _colorCatalog.First(c => c.Name == _inkColor).Color;
        PopWord();
        lblInstruction.Text = _askingForInk
            ? "YAZI HANGİ RENKTE?  ·  YAZI RENGİNİ SEÇ"
            : "HANGİ KELİME YAZIYOR?  ·  KELİMENİN ANLAMINI SEÇ";

        for (int i = 0; i < _optionButtons.Length; i++)
        {
            bool visible = i < _settings.ColorCount;
            _optionButtons[i].Visible = visible;
            _optionButtons[i].Enabled = visible;
            if (visible)
                _optionButtons[i].Text = $"{i + 1}  ·  {_colorCatalog[i].Name}";
        }
    }

    private void OptionButton_Click(object? sender, EventArgs e)
    {
        if (!_roundStarted || _gameFinished || sender is not Button selectedButton)
            return;

        _reactionWatch.Stop();
        double elapsed = _reactionWatch.Elapsed.TotalMilliseconds;
        _reactionTimes.Add(elapsed);
        (_askingForInk ? _inkTimes : _wordTimes).Add(elapsed);
        _questionCount++;
        PressButton(selectedButton);

        if (string.Equals(selectedButton.Tag as string, _correctAnswer, StringComparison.Ordinal))
        {
            _correctCount++;
            _currentStreak++;
            // Seri çarpanı: 5 doğruda x2, 10 doğruda x3.
            int multiplier = 1 + Math.Min(2, _currentStreak / 5);
            int points = _settings.CorrectAnswerPoints * multiplier;
            bool streakBonus = _settings.StreakTarget > 0 && _currentStreak % _settings.StreakTarget == 0;
            _score += points + (streakBonus ? _settings.StreakBonus : 0);

            string message = multiplier > 1
                ? $"SERİ x{multiplier}!  +{points} puan"
                : $"Tuzaktan kurtuldun! +{points} puan";
            if (streakBonus)
                message += $"  ·  seri bonusu +{_settings.StreakBonus}";

            lblFeedback.Text = message;
            lblFeedback.ForeColor = multiplier > 1 ? Theme.Warning : Theme.Success;
            Flash(Color.FromArgb(27, 62, 49));
            FloatPoints(points + (streakBonus ? _settings.StreakBonus : 0));
            SoundService.Correct();
        }
        else
        {
            _wrongCount++;
            _currentStreak = 0;
            lblFeedback.Text = _settings.WrongAnswerTimePenalty > 0
                ? $"Tuzağa düştün! -{_settings.WrongAnswerTimePenalty} saniye!"
                : "Tuzağa düştün! Sıradaki soruya odaklan.";
            lblFeedback.ForeColor = Theme.Danger;
            Flash(Color.FromArgb(72, 32, 40));
            Shake();
            SoundService.Wrong();
            _remainingSeconds = Math.Max(0, _remainingSeconds - _settings.WrongAnswerTimePenalty);
            UpdateTimeDisplay();
        }

        lblScoreValue.Text = _score.ToString("N0");
        lblQuestionValue.Text = _questionCount.ToString();
        lblStreakValue.Text = _currentStreak.ToString();

        if (_remainingSeconds <= 0)
        {
            FinishGame();
            return;
        }

        GenerateQuestion();
        _reactionWatch.Restart();
    }

    /// <summary>Oyun kartını kısa süre yeşil ya da kırmızıya boyar.</summary>
    private void Flash(Color color)
    {
        _flashTimer.Stop();
        panelPlay.BackColor = color;
        _flashTimer.Start();
    }

    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        _remainingSeconds = Math.Max(0, _remainingSeconds - 1);
        UpdateTimeDisplay();

        if (_remainingSeconds <= 0)
            FinishGame();
        else if (_remainingSeconds <= 10)
            Heartbeat();
    }

    private void UpdateTimeDisplay()
    {
        lblTimeValue.Text = _remainingSeconds.ToString();
        progressTime.Value = Math.Clamp(_remainingSeconds, progressTime.Minimum, progressTime.Maximum);

        if (_remainingSeconds <= 10)
            lblTimeValue.ForeColor = Theme.Danger;
        else
            lblTimeValue.ForeColor = Theme.Warning;
    }

    private void FinishGame()
    {
        if (_gameFinished)
            return;

        _gameFinished = true;
        _roundStarted = false;
        _gameTimer.Stop();
        _reactionWatch.Stop();
        ResetEffects();
        foreach (Button button in _optionButtons)
            button.Enabled = false;

        double averageReaction = _reactionTimes.Count == 0 ? 0 : _reactionTimes.Average();
        var result = new GameResult
        {
            UserId = _user.UserId,
            Username = _user.Username,
            Level = (int)_settings.Level,
            LevelName = _settings.DisplayName,
            Score = _score,
            CorrectCount = _correctCount,
            WrongCount = _wrongCount,
            AverageReactionMs = averageReaction,
            PlayedSeconds = _settings.DurationSeconds - _remainingSeconds,
            PlayedAt = DateTime.Now,
            InkReactionMs = _inkTimes.Count == 0 ? 0 : _inkTimes.Average(),
            WordReactionMs = _wordTimes.Count == 0 ? 0 : _wordTimes.Average()
        };

        try
        {
            DatabaseService.SaveResult(result);
        }
        catch (Exception exception)
        {
            MessageBox.Show("Oyun sonucu veritabanına kaydedilemedi:\n" + exception.Message,
                "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        try
        {
            // Dosyalama: her oyun sonucu oyun_gunlugu.txt dosyasına da eklenir.
            FileService.AppendGameLog(result);
        }
        catch (Exception)
        {
            // Günlük dosyası yazılamazsa oyun akışı bozulmasın.
        }

        using var resultsForm = new ResultsForm(_user, result);
        resultsForm.ShowDialog(this);
        Close();
    }

    private void GameForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            BtnExit_Click(this, EventArgs.Empty);
            return;
        }

        if (e.KeyCode == Keys.M)
        {
            SoundService.Enabled = !SoundService.Enabled;
            lblFeedback.Text = SoundService.Enabled ? "Ses açık." : "Ses kapalı.";
            return;
        }

        int index = e.KeyCode switch
        {
            >= Keys.D1 and <= Keys.D6 => e.KeyCode - Keys.D1,
            >= Keys.NumPad1 and <= Keys.NumPad6 => e.KeyCode - Keys.NumPad1,
            _ => -1
        };
        if (index >= 0 && index < _settings.ColorCount)
        {
            e.SuppressKeyPress = true;
            OptionButton_Click(_optionButtons[index], EventArgs.Empty);
            return;
        }

        if (e.KeyCode == Keys.Enter && !_roundStarted && !_gameFinished)
        {
            e.SuppressKeyPress = true;
            BtnStartRound_Click(this, EventArgs.Empty);
        }
    }

    private void BtnExit_Click(object? sender, EventArgs e)
    {
        if (_roundStarted && !_gameFinished)
        {
            DialogResult answer = MessageBox.Show(
                "Bu turun sonucu kaydedilmeyecek. Seviye seçimine dönmek istiyor musun?",
                "Seviye seçimine dön",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;
        }

        _countdownTimer.Stop();
        _gameTimer.Stop();
        _reactionWatch.Stop();
        Close();
    }
}
