using System.Drawing;

namespace RenkTuzagi.Forms;

public partial class RegisterForm
{
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblUsername = null!;
    private Label lblPassword = null!;
    private Label lblConfirmPassword = null!;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private TextBox txtConfirmPassword = null!;
    private Button btnCreate = null!;
    private Button btnCancel = null!;
    private Label lblRules = null!;

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblUsername = new Label();
        lblPassword = new Label();
        lblConfirmPassword = new Label();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        txtConfirmPassword = new TextBox();
        btnCreate = new Button();
        btnCancel = new Button();
        lblRules = new Label();
        SuspendLayout();
        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(237, 239, 243);
        lblTitle.Location = new Point(48, 34);
        lblTitle.Text = "Hesap oluştur";
        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(163, 170, 182);
        lblSubtitle.Location = new Point(53, 84);
        lblSubtitle.Text = "Kişisel skor geçmişin bu hesaba kaydedilecek.";
        // lblUsername
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblUsername.ForeColor = Color.FromArgb(214, 218, 226);
        lblUsername.Location = new Point(53, 139);
        lblUsername.Text = "KULLANICI ADI";
        // txtUsername
        txtUsername.BackColor = Color.FromArgb(32, 36, 44);
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 10.5F);
        txtUsername.ForeColor = Color.White;
        txtUsername.Location = new Point(53, 164);
        txtUsername.Size = new Size(390, 31);
        // lblPassword
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(214, 218, 226);
        lblPassword.Location = new Point(53, 214);
        lblPassword.Text = "PAROLA";
        // txtPassword
        txtPassword.BackColor = Color.FromArgb(32, 36, 44);
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10.5F);
        txtPassword.ForeColor = Color.White;
        txtPassword.Location = new Point(53, 239);
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(390, 31);
        // lblConfirmPassword
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblConfirmPassword.ForeColor = Color.FromArgb(214, 218, 226);
        lblConfirmPassword.Location = new Point(53, 289);
        lblConfirmPassword.Text = "PAROLA TEKRAR";
        // txtConfirmPassword
        txtConfirmPassword.BackColor = Color.FromArgb(32, 36, 44);
        txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
        txtConfirmPassword.Font = new Font("Segoe UI", 10.5F);
        txtConfirmPassword.ForeColor = Color.White;
        txtConfirmPassword.Location = new Point(53, 314);
        txtConfirmPassword.PasswordChar = '●';
        txtConfirmPassword.Size = new Size(390, 31);
        // btnCreate
        btnCreate.BackColor = Color.FromArgb(62, 104, 190);
        btnCreate.Cursor = Cursors.Hand;
        btnCreate.FlatAppearance.BorderSize = 0;
        btnCreate.FlatStyle = FlatStyle.Flat;
        btnCreate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnCreate.ForeColor = Color.White;
        btnCreate.Location = new Point(53, 390);
        btnCreate.Size = new Size(390, 46);
        btnCreate.Text = "HESABI OLUŞTUR";
        btnCreate.UseVisualStyleBackColor = false;
        // btnCancel
        btnCancel.BackColor = Color.FromArgb(43, 48, 58);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnCancel.ForeColor = Color.White;
        btnCancel.Location = new Point(53, 449);
        btnCancel.Size = new Size(390, 42);
        btnCancel.Text = "VAZGEÇ";
        btnCancel.UseVisualStyleBackColor = false;
        // lblRules
        lblRules.Font = new Font("Segoe UI", 8.5F);
        lblRules.ForeColor = Color.FromArgb(134, 142, 156);
        lblRules.Location = new Point(53, 506);
        lblRules.Size = new Size(390, 40);
        lblRules.Text = "Kullanıcı adı: 3–24 karakter  ·  Parola: en az 8 karakter";
        lblRules.TextAlign = ContentAlignment.MiddleCenter;
        // RegisterForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 17, 21);
        ClientSize = new Size(500, 590);
        Controls.Add(lblRules);
        Controls.Add(btnCancel);
        Controls.Add(btnCreate);
        Controls.Add(txtConfirmPassword);
        Controls.Add(lblConfirmPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Renk Tuzağı · Kayıt";
        ResumeLayout(false);
        PerformLayout();
    }
}
