using System.Drawing;

namespace RenkTuzagi.Forms;

public partial class LoginForm
{
    private Panel panelBrand = null!;
    private Panel panelLogin = null!;
    private Panel panelLogo = null!;
    private Label lblBrandTitle = null!;
    private Label lblBrandDescription = null!;
    private Label lblCopyright = null!;
    private Label lblLoginTitle = null!;
    private Label lblLoginDescription = null!;
    private Label lblUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Button btnRegister = null!;
    private Label lblHint = null!;

    private void InitializeComponent()
    {
        panelBrand = new Panel();
        panelLogin = new Panel();
        panelLogo = new Panel();
        lblBrandTitle = new Label();
        lblBrandDescription = new Label();
        lblCopyright = new Label();
        lblLoginTitle = new Label();
        lblLoginDescription = new Label();
        lblUsername = new Label();
        lblPassword = new Label();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnRegister = new Button();
        lblHint = new Label();
        panelBrand.SuspendLayout();
        panelLogin.SuspendLayout();
        SuspendLayout();
        // 
        // panelBrand
        // 
        panelBrand.BackColor = Color.FromArgb(27, 31, 39);
        panelBrand.Controls.Add(lblCopyright);
        panelBrand.Controls.Add(lblBrandDescription);
        panelBrand.Controls.Add(lblBrandTitle);
        panelBrand.Controls.Add(panelLogo);
        panelBrand.Dock = DockStyle.Left;
        panelBrand.Location = new Point(0, 0);
        panelBrand.Name = "panelBrand";
        panelBrand.Size = new Size(440, 660);
        // 
        // panelLogo
        // 
        panelLogo.Location = new Point(48, 70);
        panelLogo.Name = "panelLogo";
        panelLogo.Size = new Size(96, 96);
        // 
        // lblBrandTitle
        // 
        lblBrandTitle.Font = new Font("Segoe UI Semibold", 29F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.White;
        lblBrandTitle.Location = new Point(48, 181);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.Size = new Size(340, 112);
        lblBrandTitle.Text = "Tuzağa\ndüşme.";
        // 
        // lblBrandDescription
        // 
        lblBrandDescription.Font = new Font("Segoe UI", 11F);
        lblBrandDescription.ForeColor = Color.FromArgb(186, 192, 202);
        lblBrandDescription.Location = new Point(52, 322);
        lblBrandDescription.Name = "lblBrandDescription";
        lblBrandDescription.Size = new Size(330, 92);
        lblBrandDescription.Text = "Renk ile kelime arasındaki çelişkiye odaklan.\nDikkatini test et, skorunu geliştir ve\nilerlemeni grafiklerle takip et.";
        // 
        // lblCopyright
        // 
        lblCopyright.AutoSize = true;
        lblCopyright.Font = new Font("Segoe UI", 8.5F);
        lblCopyright.ForeColor = Color.FromArgb(124, 132, 146);
        lblCopyright.Location = new Point(52, 612);
        lblCopyright.Name = "lblCopyright";
        lblCopyright.Text = "RENK TUZAĞI  ·  WINDOWS FORMS";
        // 
        // panelLogin
        // 
        panelLogin.BackColor = Color.FromArgb(15, 17, 21);
        panelLogin.Controls.Add(lblHint);
        panelLogin.Controls.Add(btnRegister);
        panelLogin.Controls.Add(btnLogin);
        panelLogin.Controls.Add(txtPassword);
        panelLogin.Controls.Add(txtUsername);
        panelLogin.Controls.Add(lblPassword);
        panelLogin.Controls.Add(lblUsername);
        panelLogin.Controls.Add(lblLoginDescription);
        panelLogin.Controls.Add(lblLoginTitle);
        panelLogin.Dock = DockStyle.Fill;
        panelLogin.Location = new Point(440, 0);
        panelLogin.Name = "panelLogin";
        panelLogin.Size = new Size(560, 660);
        // 
        // lblLoginTitle
        // 
        lblLoginTitle.AutoSize = true;
        lblLoginTitle.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold);
        lblLoginTitle.ForeColor = Color.FromArgb(237, 239, 243);
        lblLoginTitle.Location = new Point(68, 111);
        lblLoginTitle.Name = "lblLoginTitle";
        lblLoginTitle.Text = "Hazır mısın?";
        // 
        // lblLoginDescription
        // 
        lblLoginDescription.AutoSize = true;
        lblLoginDescription.Font = new Font("Segoe UI", 10F);
        lblLoginDescription.ForeColor = Color.FromArgb(163, 170, 182);
        lblLoginDescription.Location = new Point(73, 160);
        lblLoginDescription.Name = "lblLoginDescription";
        lblLoginDescription.Text = "Devam etmek için hesabına giriş yap.";
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblUsername.ForeColor = Color.FromArgb(214, 218, 226);
        lblUsername.Location = new Point(73, 230);
        lblUsername.Name = "lblUsername";
        lblUsername.Text = "KULLANICI ADI";
        // 
        // txtUsername
        // 
        txtUsername.BackColor = Color.FromArgb(32, 36, 44);
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 11F);
        txtUsername.ForeColor = Color.White;
        txtUsername.Location = new Point(73, 258);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(400, 32);
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(214, 218, 226);
        lblPassword.Location = new Point(73, 316);
        lblPassword.Name = "lblPassword";
        lblPassword.Text = "PAROLA";
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Color.FromArgb(32, 36, 44);
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 11F);
        txtPassword.ForeColor = Color.White;
        txtPassword.Location = new Point(73, 344);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(400, 32);
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(62, 104, 190);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(73, 416);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(400, 48);
        btnLogin.Text = "GİRİŞ YAP";
        btnLogin.UseVisualStyleBackColor = false;
        // 
        // btnRegister
        // 
        btnRegister.BackColor = Color.FromArgb(32, 36, 44);
        btnRegister.Cursor = Cursors.Hand;
        btnRegister.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnRegister.ForeColor = Color.FromArgb(226, 230, 236);
        btnRegister.Location = new Point(73, 478);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(400, 44);
        btnRegister.Text = "Yeni hesap oluştur";
        btnRegister.UseVisualStyleBackColor = false;
        // 
        // lblHint
        // 
        lblHint.Font = new Font("Segoe UI", 8.5F);
        lblHint.ForeColor = Color.FromArgb(124, 132, 146);
        lblHint.Location = new Point(73, 548);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(400, 34);
        lblHint.Text = "Hesap bilgilerin SQLite veritabanında saklanır.";
        lblHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 17, 21);
        ClientSize = new Size(1000, 660);
        Controls.Add(panelLogin);
        Controls.Add(panelBrand);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renk Tuzağı · Giriş";
        panelBrand.ResumeLayout(false);
        panelBrand.PerformLayout();
        panelLogin.ResumeLayout(false);
        panelLogin.PerformLayout();
        ResumeLayout(false);
    }
}
