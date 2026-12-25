using RenkTuzagi.Models;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

/// <summary>Oyuncunun rozet koleksiyonu. Rozetler veritabanındaki oyun sonuçlarından hesaplanır.</summary>
public sealed class BadgeForm : Form
{
    public BadgeForm(AppUser user)
    {
        SuspendLayout();
        Text = "Renk Tuzağı · Rozet Koleksiyonum";
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(720, 560);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Background;

        List<GameResult> results = DatabaseService.GetAllResults()
            .Where(r => r.UserId == user.UserId)
            .ToList();
        int earnedTotal = BadgeView.Catalog.Count(b => results.Any(r => r.Badge == b.Name));

        Controls.Add(new Label
        {
            Text = $"Rozet Koleksiyonum  ·  {earnedTotal} / {BadgeView.Catalog.Length}",
            Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
            ForeColor = Theme.Text,
            AutoSize = true,
            Location = new Point(24, 18)
        });

        var btnBack = new Button
        {
            Text = "← GERİ",
            Location = new Point(566, 18),
            Size = new Size(130, 40)
        };
        Theme.StyleSecondary(btnBack);
        btnBack.Click += (_, _) => Close();
        Controls.Add(btnBack);
        CancelButton = btnBack; // Esc de geri döner
        ControlBox = false;     // pencere yalnızca GERİ düğmesiyle kapanır

        for (int i = 0; i < BadgeView.Catalog.Length; i++)
        {
            string name = BadgeView.Catalog[i].Name;
            int count = results.Count(r => r.Badge == name);
            Controls.Add(new BadgeView(name, count > 0, count, true)
            {
                Location = new Point(24 + i % 3 * 228, 72 + i / 3 * 236),
                Size = new Size(216, 224),
                BackColor = Theme.Panel
            });
        }

        // Ekran ölçeklendirmesi (%125 / %150) kontroller eklendikten sonra uygulanır.
        ResumeLayout(false);
        PerformLayout();
    }
}
