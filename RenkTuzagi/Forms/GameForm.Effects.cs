using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

/// <summary>
/// Oyun ekranının animasyonları: kelime efekti, sallanma, uçan puan,
/// son 10 saniye uyarısı ve buton basılma tepkisi.
/// </summary>
public partial class GameForm
{
    private static readonly int[] ShakeOffsets = { -14, 14, -10, 10, -6, 6, 0 };

    private readonly System.Windows.Forms.Timer _popTimer = new() { Interval = 30 };
    private readonly System.Windows.Forms.Timer _shakeTimer = new() { Interval = 28 };
    private readonly System.Windows.Forms.Timer _floatTimer = new() { Interval = 30 };
    private readonly System.Windows.Forms.Timer _beatTimer = new() { Interval = 220 };
    private readonly System.Windows.Forms.Timer _pressTimer = new() { Interval = 100 };
    private readonly Label _floatLabel = new() { AutoSize = true, Visible = false };

    private int _popStep;
    private int _shakeStep;
    private int _floatStep;
    private int _panelHomeLeft;
    private Button? _pressedButton;
    private Rectangle _pressedBounds;

    private void InitializeEffects()
    {
        _floatLabel.Font = new Font("Segoe UI Black", 22F, FontStyle.Bold);
        _floatLabel.ForeColor = Theme.Success;
        panelPlay.Controls.Add(_floatLabel);

        _popTimer.Tick += (_, _) =>
        {
            _popStep++;
            SetStimulusScale(Math.Min(1f, 0.8f + _popStep * 0.05f));
            if (_popStep >= 4)
                _popTimer.Stop();
        };

        _shakeTimer.Tick += (_, _) =>
        {
            panelPlay.Left = _panelHomeLeft + ShakeOffsets[_shakeStep];
            _shakeStep++;
            if (_shakeStep >= ShakeOffsets.Length)
                _shakeTimer.Stop();
        };

        _floatTimer.Tick += (_, _) =>
        {
            _floatStep++;
            _floatLabel.Top -= 4;
            if (_floatStep >= 16)
            {
                _floatTimer.Stop();
                _floatLabel.Visible = false;
            }
        };

        _beatTimer.Tick += (_, _) =>
        {
            _beatTimer.Stop();
            SetTimeFont(22F);
        };

        _pressTimer.Tick += (_, _) => ReleaseButton();

        FormClosed += (_, _) =>
        {
            _popTimer.Dispose();
            _shakeTimer.Dispose();
            _floatTimer.Dispose();
            _beatTimer.Dispose();
            _pressTimer.Dispose();
        };
    }

    /// <summary>Yeni kelime hafif küçük başlayıp hızla tam boyuna gelir.</summary>
    private void PopWord()
    {
        if (_appliedStimulusFontSize <= 0)
            return;

        _popStep = 0;
        SetStimulusScale(0.8f);
        _popTimer.Start();
    }

    private void SetStimulusScale(float scale)
    {
        Font previous = lblStimulus.Font;
        lblStimulus.Font = new Font("Segoe UI Black", _appliedStimulusFontSize * scale, FontStyle.Bold);
        previous.Dispose();
    }

    /// <summary>Yanlış cevapta oyun kartı sağa sola sallanır.</summary>
    private void Shake()
    {
        _shakeStep = 0;
        _shakeTimer.Start();
    }

    /// <summary>Kazanılan puan kelimenin yanında yukarı doğru süzülür.</summary>
    private void FloatPoints(int points)
    {
        _floatLabel.Text = $"+{points}";
        _floatLabel.Location = new Point((int)(panelPlay.ClientSize.Width * 0.72), lblStimulus.Bottom - 40);
        _floatLabel.Visible = true;
        _floatLabel.BringToFront();
        _floatStep = 0;
        _floatTimer.Start();
    }

    /// <summary>Son 10 saniyede süre sayacı kalp atışı gibi büyür.</summary>
    private void Heartbeat()
    {
        SetTimeFont(30F);
        SoundService.Tick();
        _beatTimer.Start();
    }

    private void SetTimeFont(float size)
    {
        Font previous = lblTimeValue.Font;
        lblTimeValue.Font = new Font("Segoe UI Semibold", size, FontStyle.Bold);
        previous.Dispose();
    }

    /// <summary>Seçilen buton kısa süre içeri çöker.</summary>
    private void PressButton(Button button)
    {
        ReleaseButton();
        _pressedButton = button;
        _pressedBounds = button.Bounds;
        button.Bounds = Rectangle.Inflate(_pressedBounds, -5, -5);
        _pressTimer.Start();
    }

    private void ReleaseButton()
    {
        _pressTimer.Stop();
        if (_pressedButton is null)
            return;

        _pressedButton.Bounds = _pressedBounds;
        _pressedButton = null;
    }

    /// <summary>Yarım kalan animasyonları bitirip kontrolleri eski haline getirir.</summary>
    private void ResetEffects()
    {
        ReleaseButton();

        if (_popTimer.Enabled)
        {
            _popTimer.Stop();
            SetStimulusScale(1f);
        }

        if (_shakeTimer.Enabled)
        {
            _shakeTimer.Stop();
            panelPlay.Left = _panelHomeLeft;
        }

        _floatTimer.Stop();
        _floatLabel.Visible = false;
    }
}
