using System.Drawing;
using System.Windows.Forms;

namespace RenkTuzagi.Services;

/// <summary>
/// Formlarda ortak renk ve kontrol stillerini tanımlar.
/// </summary>
internal static class Theme
{
    public static readonly Color Background = Color.FromArgb(15, 17, 21);
    public static readonly Color Panel = Color.FromArgb(24, 27, 33);
    public static readonly Color Card = Color.FromArgb(32, 36, 44);
    public static readonly Color CardLight = Color.FromArgb(43, 48, 58);
    public static readonly Color Accent = Color.FromArgb(62, 104, 190);
    public static readonly Color AccentHover = Color.FromArgb(80, 122, 208);
    public static readonly Color Text = Color.FromArgb(237, 239, 243);
    public static readonly Color Muted = Color.FromArgb(163, 170, 182);
    public static readonly Color Success = Color.FromArgb(57, 201, 146);
    public static readonly Color Danger = Color.FromArgb(255, 107, 120);
    public static readonly Color Warning = Color.FromArgb(255, 190, 92);

    public static void StylePrimary(Button button)
    {
        button.BackColor = Accent;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = AccentHover;
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        RoundCorners(button);
    }

    /// <summary>Butonun köşelerini yuvarlatır; boyut değişince yeniden uygular.</summary>
    public static void RoundCorners(Button button)
    {
        button.SizeChanged -= ApplyRoundRegion;
        button.SizeChanged += ApplyRoundRegion;
        ApplyRoundRegion(button, EventArgs.Empty);
    }

    private static void ApplyRoundRegion(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.Width < 24 || button.Height < 24)
            return;

        const int d = 18;
        using var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(button.Width - d, 0, d, d, 270, 90);
        path.AddArc(button.Width - d, button.Height - d, d, d, 0, 90);
        path.AddArc(0, button.Height - d, d, d, 90, 90);
        path.CloseFigure();
        button.Region = new Region(path);
    }

    public static void StyleSecondary(Button button)
    {
        button.BackColor = CardLight;
        button.ForeColor = Text;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 60, 72);
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
    }

    public static void StyleMenu(MenuStrip menu)
    {
        menu.BackColor = Panel;
        menu.ForeColor = Text;
        menu.RenderMode = ToolStripRenderMode.System;
        menu.Font = new Font("Segoe UI", 9F);
    }
}
