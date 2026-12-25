using System.Drawing.Drawing2D;

namespace RenkTuzagi.Forms;

/// <summary>
/// Ana menü animasyonları: arka planda süzülen renkler ve renk adları,
/// açılışta yükselen ve fare üzerine gelince kalkan seviye kartları.
/// </summary>
public partial class MainMenuForm
{
    private sealed class Floater
    {
        public float X, Y, Speed, Size;
        public Color Color;
        public string? Word;
    }

    private readonly System.Windows.Forms.Timer _menuTimer = new() { Interval = 33 };
    private readonly List<Floater> _floaters = new();
    private Panel[] _cards = Array.Empty<Panel>();
    private int _cardHomeTop;
    private readonly Dictionary<Control, Point> _homes = new();
    private Size _designSize;

    private void InitializeEffects()
    {
        DoubleBuffered = true;
        AutoScroll = true; // küçük ekranlarda alttaki düğmelere kaydırarak ulaşılır

        Color[] colors =
        {
            Color.FromArgb(255, 83, 99), Color.FromArgb(83, 151, 255), Color.FromArgb(57, 201, 146),
            Color.FromArgb(255, 202, 74), Color.FromArgb(181, 124, 255)
        };
        string[] words = { "KIRMIZI", "MAVİ", "YEŞİL", "SARI", "MOR" };
        var random = new Random();
        for (int i = 0; i < 22; i++)
        {
            _floaters.Add(new Floater
            {
                X = (float)random.NextDouble(),
                Y = (float)random.NextDouble(),
                Speed = 0.0008f + (float)random.NextDouble() * 0.0018f,
                Size = 14 + random.Next(46),
                Color = colors[random.Next(colors.Length)],
                // Her üç şekilden biri, başka renkle boyanmış bir renk adıdır.
                Word = i % 3 == 0 ? words[random.Next(words.Length)] : null
            });
        }

        _cards = new[] { panelLevel1, panelLevel2, panelLevel3 };
        Color[] stripes = { colors[2], colors[3], colors[0] };
        for (int i = 0; i < _cards.Length; i++)
        {
            Color stripe = stripes[i];
            _cards[i].Paint += (sender, e) =>
            {
                using var brush = new SolidBrush(stripe);
                e.Graphics.FillRectangle(brush, 0, 0, ((Panel)sender!).Width, 6);
            };
        }

        Paint += MainMenuForm_Paint;
        _menuTimer.Tick += MenuTimer_Tick;
        Load += (_, _) =>
        {
            // İlk yerleşim kaydedilir; pencere büyüyünce içerik bu konumlara göre ortalanır.
            foreach (Control control in Controls)
            {
                if (control != menuMain)
                    _homes[control] = control.Location;
            }
            _designSize = new Size(panelLevel1.Left + panelLevel3.Right,
                btnHistory.Bottom + btnHistory.Height / 2);
            CenterContent();
        };
        Resize += (_, _) => CenterContent();
        Shown += (_, _) =>
        {
            for (int i = 0; i < _cards.Length; i++)
                _cards[i].Top = _cardHomeTop + 40 + i * 35;
            _menuTimer.Start();
        };
        FormClosed += (_, _) => _menuTimer.Dispose();
    }

    private void MenuTimer_Tick(object? sender, EventArgs e)
    {
        if (!Visible || WindowState == FormWindowState.Minimized)
            return;

        foreach (Floater floater in _floaters)
        {
            floater.Y -= floater.Speed;
            if (floater.Y < -0.1f)
                floater.Y = 1.1f;
        }

        foreach (Panel card in _cards)
        {
            bool hover = card.ClientRectangle.Contains(card.PointToClient(Cursor.Position));
            int target = _cardHomeTop + AutoScrollPosition.Y - (hover ? 10 : 0);
            int distance = target - card.Top;
            if (distance != 0)
                card.Top += Math.Abs(distance) < 4 ? distance : distance / 4;
        }

        Invalidate();
    }

    /// <summary>Tam ekranda ve büyük pencerede bütün içeriği ortalar.</summary>
    private void CenterContent()
    {
        if (_homes.Count == 0 || WindowState == FormWindowState.Minimized)
            return;

        int offsetX = Math.Max(0, (ClientSize.Width - _designSize.Width) / 2);
        int offsetY = Math.Max(0, (ClientSize.Height - _designSize.Height) / 2);

        foreach (var (control, home) in _homes)
        {
            control.Location = new Point(home.X + offsetX + AutoScrollPosition.X,
                home.Y + offsetY + AutoScrollPosition.Y);
        }

        _cardHomeTop = _homes[panelLevel1].Y + offsetY;
        Invalidate();
    }

    private void MainMenuForm_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (Floater floater in _floaters)
        {
            float x = floater.X * ClientSize.Width;
            float y = floater.Y * ClientSize.Height;

            // Yazıların üstüne gelen şekiller çizilmez; metin her zaman okunur kalır.
            var area = new RectangleF(x, y, floater.Size * 3, floater.Size);
            if (new Control[] { lblBrand, lblWelcome, lblHero, lblSubtitle, lblFooter }
                .Any(label => area.IntersectsWith(label.Bounds)))
                continue;

            if (floater.Word is null)
            {
                using var brush = new SolidBrush(Color.FromArgb(34, floater.Color));
                g.FillEllipse(brush, x, y, floater.Size, floater.Size);
            }
            else
            {
                using var font = new Font("Segoe UI Black", 10F + floater.Size / 5, FontStyle.Bold);
                using var brush = new SolidBrush(Color.FromArgb(48, floater.Color));
                g.DrawString(floater.Word, font, brush, x, y);
            }
        }
    }
}
