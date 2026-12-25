using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

/// <summary>Yeni seviye açıldığında gösterilen konfetili kutlama penceresi.</summary>
public sealed class CelebrationForm : Form
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 30 };
    private readonly List<(float X, float Y, float Speed, Color Color)> _pieces = new();
    private readonly Random _random = new();

    public CelebrationForm(string levelName)
    {
        Text = "Renk Tuzağı · Yeni seviye";
        ClientSize = new Size(520, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Panel;
        DoubleBuffered = true;

        Color[] colors = { Color.FromArgb(255, 83, 99), Color.FromArgb(83, 151, 255),
            Color.FromArgb(57, 201, 146), Color.FromArgb(255, 202, 74), Color.FromArgb(181, 124, 255) };
        for (int i = 0; i < 90; i++)
        {
            _pieces.Add((_random.Next(520), -_random.Next(320), 2 + _random.Next(5),
                colors[_random.Next(colors.Length)]));
        }

        var button = new Button
        {
            Text = "DEVAM",
            Size = new Size(200, 46),
            Location = new Point(160, 240),
            DialogResult = DialogResult.OK
        };
        Controls.Add(button);
        Theme.StylePrimary(button);
        AcceptButton = button;
        CancelButton = button;

        Paint += (_, e) =>
        {
            foreach (var piece in _pieces)
            {
                using var brush = new SolidBrush(piece.Color);
                e.Graphics.FillRectangle(brush, piece.X, piece.Y, 7, 11);
            }

            var area = new Rectangle(0, 80, ClientSize.Width, 120);
            using var title = new Font("Segoe UI Black", 22F, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, "Tebrikler!\n" + levelName + "\nkilidi açıldı", title,
                area, Theme.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
        };

        _timer.Tick += (_, _) =>
        {
            for (int i = 0; i < _pieces.Count; i++)
            {
                var piece = _pieces[i];
                float y = piece.Y + piece.Speed;
                if (y > ClientSize.Height)
                    y = -12;
                _pieces[i] = (piece.X, y, piece.Speed, piece.Color);
            }
            Invalidate();
        };
        Shown += (_, _) => _timer.Start();
        FormClosed += (_, _) => _timer.Dispose();
    }
}
