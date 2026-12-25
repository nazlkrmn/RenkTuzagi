using System.ComponentModel;
using System.Drawing.Drawing2D;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

/// <summary>
/// Kurdeleli, simgeli bir madalya çizen animasyonlu kontrol.
/// Kazanılan rozet büyüyerek gelir ve üzerinden ışık geçer; kilitli rozet gri durur.
/// </summary>
[DesignerCategory("Code")]
public sealed class BadgeView : Control
{
    /// <summary>Rozet adları ve kazanma koşulları (GameResult.Badge ile aynı adlar).</summary>
    public static readonly (string Name, string Rule, Color Color)[] Catalog =
    {
        ("Yeni Başlayan", "5'ten az cevapla bir tur bitir", Color.FromArgb(57, 201, 146)),
        ("Acemi Avcı", "%75 altı doğrulukla tur bitir", Color.FromArgb(205, 127, 80)),
        ("Dikkatli Göz", "%75 doğruluk", Color.FromArgb(83, 151, 255)),
        ("Hızlı Tetik", "%75 doğruluk, 1200 ms altı", Color.FromArgb(255, 107, 120)),
        ("Tuzağa Düşmez", "%95 doğruluk", Color.FromArgb(181, 124, 255)),
        ("Şimşek Refleks", "%95 doğruluk, 1200 ms altı", Color.FromArgb(255, 202, 74))
    };

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 30 };
    private readonly int _index;
    private readonly bool _earned;
    private readonly int _count;
    private readonly bool _showText;
    private int _frame;

    public BadgeView(string name, bool earned, int count, bool showText)
    {
        _index = Math.Max(0, Array.FindIndex(Catalog, b => b.Name == name));
        _earned = earned;
        _count = count;
        _showText = showText;
        DoubleBuffered = true;

        _timer.Tick += (_, _) =>
        {
            _frame++;
            Invalidate();
        };
        if (earned)
            _timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var badge = Catalog[_index];
        Color main = _earned ? badge.Color : Color.FromArgb(84, 90, 102);
        float area = _showText ? Height * 0.62f : Height;
        float size = Math.Min(Width, area) * 0.78f;

        // Giriş animasyonu: küçükten büyür, hafifçe taşıp yerine oturur.
        float t = _earned ? Math.Min(1f, _frame / 20f) : 1f;
        float scale = t < 1f ? 1f + 0.12f * MathF.Sin(t * MathF.PI) - (1f - t) * 0.7f : 1f;
        float d = size * 0.82f * scale;
        float cx = Width / 2f;
        float cy = area * 0.42f;

        // Kurdeleler
        using (var ribbon = new SolidBrush(ControlPaint.Dark(main, 0.1f)))
        {
            g.FillPolygon(ribbon, new[]
            {
                new PointF(cx - d * 0.34f, cy + d * 0.2f), new PointF(cx - d * 0.04f, cy + d * 0.3f),
                new PointF(cx - d * 0.2f, cy + d * 0.7f), new PointF(cx - d * 0.3f, cy + d * 0.54f),
                new PointF(cx - d * 0.45f, cy + d * 0.6f)
            });
            g.FillPolygon(ribbon, new[]
            {
                new PointF(cx + d * 0.34f, cy + d * 0.2f), new PointF(cx + d * 0.04f, cy + d * 0.3f),
                new PointF(cx + d * 0.2f, cy + d * 0.7f), new PointF(cx + d * 0.3f, cy + d * 0.54f),
                new PointF(cx + d * 0.45f, cy + d * 0.6f)
            });
        }

        // Madalya
        var circle = new RectangleF(cx - d / 2, cy - d / 2, d, d);
        using (var fill = new SolidBrush(main))
            g.FillEllipse(fill, circle);
        using (var rim = new Pen(ControlPaint.Light(main, 0.6f), Math.Max(2f, d * 0.05f)))
            g.DrawEllipse(rim, RectangleF.Inflate(circle, -d * 0.09f, -d * 0.09f));

        DrawIcon(g, cx, cy, d * 0.26f, _earned ? Color.White : Color.FromArgb(150, 156, 168));

        // Madalyanın üzerinden geçen ışık
        if (_earned && _frame > 20)
        {
            float shine = (_frame % 70) / 35f;
            if (shine <= 1f)
            {
                using var path = new GraphicsPath();
                path.AddEllipse(circle);
                GraphicsState state = g.Save();
                g.SetClip(path);
                using var light = new Pen(Color.FromArgb(90, 255, 255, 255), d * 0.16f);
                float x = circle.Left - d * 0.5f + shine * d * 2f;
                g.DrawLine(light, x, circle.Top - 5, x - d * 0.5f, circle.Bottom + 5);
                g.Restore(state);
            }
        }

        if (!_showText)
            return;

        using var title = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        using var small = new Font("Segoe UI", 8.5F);
        string info = _earned ? $"{_count} kez kazandın" : "Kilitli: " + badge.Rule;
        var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak;
        int top = (int)(area + 2);
        TextRenderer.DrawText(g, badge.Name, title, new Rectangle(0, top, Width, title.Height + 4),
            _earned ? Theme.Text : Theme.Muted, flags);
        TextRenderer.DrawText(g, info, small, new Rectangle(0, top + title.Height + 6, Width, Height - top - title.Height - 6),
            Theme.Muted, flags);
    }

    /// <summary>Her rozetin kendi simgesi: filiz, hedef, göz, şimşek, kalkan, yıldız.</summary>
    private void DrawIcon(Graphics g, float x, float y, float r, Color color)
    {
        using var pen = new Pen(color, Math.Max(2f, r * 0.2f));
        using var brush = new SolidBrush(color);
        PointF P(float dx, float dy) => new(x + dx * r, y + dy * r);

        switch (_index)
        {
            case 0: // filiz
                g.DrawLine(pen, P(0, 0.9f), P(0, -0.2f));
                g.FillEllipse(brush, x - r * 0.95f, y - r * 0.6f, r * 0.9f, r * 0.55f);
                g.FillEllipse(brush, x + r * 0.05f, y - r * 0.9f, r * 0.9f, r * 0.55f);
                break;
            case 1: // hedef
                g.DrawEllipse(pen, x - r * 0.8f, y - r * 0.8f, r * 1.6f, r * 1.6f);
                g.FillEllipse(brush, x - r * 0.25f, y - r * 0.25f, r * 0.5f, r * 0.5f);
                break;
            case 2: // göz
                g.DrawBezier(pen, P(-1, 0), P(-0.4f, -0.8f), P(0.4f, -0.8f), P(1, 0));
                g.DrawBezier(pen, P(-1, 0), P(-0.4f, 0.8f), P(0.4f, 0.8f), P(1, 0));
                g.FillEllipse(brush, x - r * 0.3f, y - r * 0.3f, r * 0.6f, r * 0.6f);
                break;
            case 3: // şimşek
                g.FillPolygon(brush, new[] { P(0.2f, -1), P(-0.6f, 0.15f), P(-0.05f, 0.15f),
                    P(-0.2f, 1), P(0.6f, -0.15f), P(0.05f, -0.15f) });
                break;
            case 4: // kalkan
                g.FillPolygon(brush, new[] { P(0, -0.95f), P(0.8f, -0.6f), P(0.65f, 0.4f),
                    P(0, 0.95f), P(-0.65f, 0.4f), P(-0.8f, -0.6f) });
                break;
            default: // yıldız
                var star = new PointF[10];
                for (int i = 0; i < 10; i++)
                {
                    float angle = -MathF.PI / 2 + i * MathF.PI / 5;
                    float length = i % 2 == 0 ? 1.05f : 0.45f;
                    star[i] = P(MathF.Cos(angle) * length, MathF.Sin(angle) * length);
                }
                g.FillPolygon(brush, star);
                break;
        }
    }
}
