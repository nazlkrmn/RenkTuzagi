using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

public partial class RegisterForm : Form
{
    public string CreatedUsername { get; private set; } = string.Empty;

    public RegisterForm()
    {
        InitializeComponent();
        Theme.StylePrimary(btnCreate);
        Theme.StyleSecondary(btnCancel);
        btnCreate.Click += BtnCreate_Click;
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        AcceptButton = btnCreate;
        CancelButton = btnCancel;
    }

    private void BtnCreate_Click(object? sender, EventArgs e)
    {
        if (txtPassword.Text != txtConfirmPassword.Text)
        {
            MessageBox.Show("Girdiğin parolalar birbiriyle aynı değil.", "Parola kontrolü",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtConfirmPassword.Focus();
            return;
        }

        bool created = DatabaseService.CreateUser(txtUsername.Text, txtPassword.Text, out string message);
        if (!created)
        {
            MessageBox.Show(message, "Kayıt oluşturulamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CreatedUsername = txtUsername.Text.Trim();
        MessageBox.Show(message, "Kayıt başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }
}
