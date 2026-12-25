namespace RenkTuzagi.Forms;

public partial class LeaderboardForm
{
    private Label lblTitle = null!;
    private Button btnClose = null!;
    private TabControl tabs = null!;
    private TabPage tabPlayers = null!;
    private TabPage tabGames = null!;
    private DataGridView dgvPlayers = null!;
    private DataGridView dgvGames = null!;

    private void InitializeComponent()
    {
        lblTitle = new Label();
        btnClose = new Button();
        tabs = new TabControl();
        tabPlayers = new TabPage();
        tabGames = new TabPage();
        dgvPlayers = new DataGridView();
        dgvGames = new DataGridView();
        SuspendLayout();
        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(237, 239, 243);
        lblTitle.Location = new Point(30, 22);
        lblTitle.Text = "Skor Tablosu";
        // btnClose
        btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClose.Location = new Point(835, 28);
        btnClose.Size = new Size(135, 40);
        btnClose.Text = "← GERİ";
        // dgvPlayers
        dgvPlayers.AllowUserToAddRows = false;
        dgvPlayers.AllowUserToDeleteRows = false;
        dgvPlayers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPlayers.BorderStyle = BorderStyle.None;
        dgvPlayers.Dock = DockStyle.Fill;
        dgvPlayers.Name = "dgvPlayers";
        dgvPlayers.ReadOnly = true;
        dgvPlayers.RowHeadersVisible = false;
        dgvPlayers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // dgvGames
        dgvGames.AllowUserToAddRows = false;
        dgvGames.AllowUserToDeleteRows = false;
        dgvGames.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGames.BorderStyle = BorderStyle.None;
        dgvGames.Dock = DockStyle.Fill;
        dgvGames.Name = "dgvGames";
        dgvGames.ReadOnly = true;
        dgvGames.RowHeadersVisible = false;
        dgvGames.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // tabPlayers
        tabPlayers.Controls.Add(dgvPlayers);
        tabPlayers.Text = "Oyuncu sıralaması";
        // tabGames
        tabGames.Controls.Add(dgvGames);
        tabGames.Text = "Tüm oyunlar";
        // tabs
        tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabs.Controls.Add(tabPlayers);
        tabs.Controls.Add(tabGames);
        tabs.Location = new Point(30, 90);
        tabs.Size = new Size(940, 480);
        // LeaderboardForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 17, 21);
        ClientSize = new Size(1000, 600);
        Controls.Add(tabs);
        Controls.Add(btnClose);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(800, 500);
        Name = "LeaderboardForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Renk Tuzağı · Skor Tablosu";
        ResumeLayout(false);
        PerformLayout();
    }
}
