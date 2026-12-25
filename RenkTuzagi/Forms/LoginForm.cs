using RenkTuzagi.Models;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        panelLogo.Paint += PanelLogo_Paint;
        _logoTimer.Tick += (_, _) =>
        {
            _logoAngle = (_logoAngle + 2) % 360;
            panelLogo.Invalidate();
        };
        _logoTimer.Start();
        FormClosed += (_, _) => _logoTimer.Dispose();
        // Halka dönerken titremeyi önlemek için çift tamponlama.
        typeof(Panel).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?
            .SetValue(panelLogo, true);
        Theme.StylePrimary(btnLogin);
        Theme.StyleSecondary(btnRegister);
        btnLogin.Click += BtnLogin_Click;
        btnRegister.Click += BtnRegister_Click;
        AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
        {
            MessageBox.Show("Kullanıcı adı ve parola alanlarını doldur.", "Eksik bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            AppUser? user = DatabaseService.Authenticate(txtUsername.Text, txtPassword.Text);
            if (user is null)
            {
                MessageBox.Show("Kullanıcı adı veya parola hatalı.", "Giriş başarısız",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            var mainForm = new MainMenuForm(user);
            mainForm.FormClosed += (_, _) => Close();
            Hide();
            mainForm.Show();
        }
        catch (Exception exception)
        {
            MessageBox.Show("Giriş sırasında bir hata oluştu:\n" + exception.Message,
                "Veritabanı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        using var registerForm = new RegisterForm();
        if (registerForm.ShowDialog(this) == DialogResult.OK)
        {
            txtUsername.Text = registerForm.CreatedUsername;
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }

    private readonly System.Windows.Forms.Timer _logoTimer = new() { Interval = 30 };
    private float _logoAngle;

    /// <summary>Odak amblemi: oyun renklerinden bir halka, içinde hedef noktası.</summary>
    private void PanelLogo_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        float size = Math.Min(panelLogo.ClientSize.Width, panelLogo.ClientSize.Height);
        float ring = size * 0.09f;

        Color[] colors =
        {
            Color.FromArgb(255, 83, 99), Color.FromArgb(83, 151, 255),
            Color.FromArgb(57, 201, 146), Color.FromArgb(255, 202, 74)
        };
        for (int i = 0; i < colors.Length; i++)
        {
            using var arcPen = new Pen(colors[i], ring);
            g.DrawArc(arcPen, ring, ring, size - 2 * ring, size - 2 * ring, _logoAngle + i * 90 + 8, 74);
        }

        using var innerPen = new Pen(Theme.Text, size * 0.045f);
        float inner = size * 0.27f;
        g.DrawEllipse(innerPen, inner, inner, size - 2 * inner, size - 2 * inner);

        using var dot = new SolidBrush(Theme.Text);
        float radius = size * 0.08f;
        g.FillEllipse(dot, size / 2 - radius, size / 2 - radius, 2 * radius, 2 * radius);
    }
}
