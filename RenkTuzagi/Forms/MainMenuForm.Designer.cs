using System.Drawing;

namespace RenkTuzagi.Forms;

public partial class MainMenuForm
{
    private MenuStrip menuMain = null!;
    private ToolStripMenuItem menuFile = null!;
    private ToolStripMenuItem menuStatistics = null!;
    private ToolStripMenuItem menuLogout = null!;
    private ToolStripMenuItem menuHistory = null!;
    private ToolStripMenuItem menuExportCsv = null!;
    private ToolStripMenuItem menuHelp = null!;
    private ToolStripMenuItem menuRules = null!;
    private ToolStripMenuItem menuGameLog = null!;
    private Label lblLevel1Status = null!;
    private Label lblLevel2Status = null!;
    private Label lblLevel3Status = null!;
    private Label lblBrand = null!;
    private Label lblWelcome = null!;
    private Label lblHero = null!;
    private Label lblSubtitle = null!;
    private Panel panelBestScore = null!;
    private Label lblBestCaption = null!;
    private Label lblBestScore = null!;
    private Panel panelLevel1 = null!;
    private Panel panelLevel2 = null!;
    private Panel panelLevel3 = null!;
    private Label lblLevel1Title = null!;
    private Label lblLevel2Title = null!;
    private Label lblLevel3Title = null!;
    private Label lblLevel1Description = null!;
    private Label lblLevel2Description = null!;
    private Label lblLevel3Description = null!;
    private Button btnLevel1 = null!;
    private Button btnLevel2 = null!;
    private Button btnLevel3 = null!;
    private Button btnHistory = null!;
    private Button btnLeaderboard = null!;
    private Button btnBadges = null!;
    private ToolStripMenuItem menuBadges = null!;
    private ToolStripMenuItem menuLeaderboard = null!;
    private Button btnLogout = null!;
    private Label lblFooter = null!;

    private void InitializeComponent()
    {
        menuMain = new MenuStrip();
        menuFile = new ToolStripMenuItem();
        menuStatistics = new ToolStripMenuItem();
        menuLogout = new ToolStripMenuItem();
        menuHistory = new ToolStripMenuItem();
        menuExportCsv = new ToolStripMenuItem();
        menuHelp = new ToolStripMenuItem();
        menuRules = new ToolStripMenuItem();
        menuGameLog = new ToolStripMenuItem();
        lblLevel1Status = new Label();
        lblLevel2Status = new Label();
        lblLevel3Status = new Label();
        lblBrand = new Label();
        lblWelcome = new Label();
        lblHero = new Label();
        lblSubtitle = new Label();
        panelBestScore = new Panel();
        lblBestCaption = new Label();
        lblBestScore = new Label();
        panelLevel1 = new Panel();
        panelLevel2 = new Panel();
        panelLevel3 = new Panel();
        lblLevel1Title = new Label();
        lblLevel2Title = new Label();
        lblLevel3Title = new Label();
        lblLevel1Description = new Label();
        lblLevel2Description = new Label();
        lblLevel3Description = new Label();
        btnLevel1 = new Button();
        btnLevel2 = new Button();
        btnLevel3 = new Button();
        btnHistory = new Button();
        btnLeaderboard = new Button();
        btnBadges = new Button();
        menuBadges = new ToolStripMenuItem();
        menuLeaderboard = new ToolStripMenuItem();
        btnLogout = new Button();
        lblFooter = new Label();
        menuMain.SuspendLayout();
        panelBestScore.SuspendLayout();
        panelLevel1.SuspendLayout();
        panelLevel2.SuspendLayout();
        panelLevel3.SuspendLayout();
        SuspendLayout();
        // menuMain
        menuMain.BackColor = Color.FromArgb(24, 27, 33);
        menuMain.ForeColor = Color.FromArgb(237, 239, 243);
        menuMain.Items.AddRange(new ToolStripItem[] { menuFile, menuStatistics, menuHelp });
        menuMain.Location = new Point(0, 0);
        menuMain.Name = "menuMain";
        menuMain.Size = new Size(1120, 29);
        menuMain.Text = "menuStrip1";
        // menuFile
        menuFile.ForeColor = Color.FromArgb(237, 239, 243);
        menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuLogout });
        menuFile.Text = "Oyun";
        // menuLogout
        menuLogout.Text = "Oturumu kapat";
        // menuStatistics
        menuStatistics.ForeColor = Color.FromArgb(237, 239, 243);
        menuStatistics.DropDownItems.AddRange(new ToolStripItem[] { menuHistory, menuLeaderboard, menuBadges, menuExportCsv });
        menuStatistics.Text = "Raporlar";
        // menuHistory
        menuHistory.Text = "İstatistikler ve geçmiş";
        menuHistory.ShortcutKeys = Keys.Control | Keys.I;
        // menuLeaderboard
        menuLeaderboard.Text = "Skor tablosu (tüm oyuncular)";
        menuLeaderboard.ShortcutKeys = Keys.Control | Keys.T;
        // menuBadges
        menuBadges.Text = "Rozet koleksiyonum";
        menuBadges.ShortcutKeys = Keys.Control | Keys.R;
        // menuExportCsv
        menuExportCsv.Text = "Oyun geçmişini CSV olarak kaydet...";
        menuExportCsv.ShortcutKeys = Keys.Control | Keys.S;
        // menuHelp
        menuHelp.ForeColor = Color.FromArgb(237, 239, 243);
        menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuRules, menuGameLog });
        menuHelp.Text = "Yardım";
        // menuRules
        menuRules.Text = "Nasıl oynanır? (kurallar dosyası)";
        menuRules.ShortcutKeys = Keys.F1;
        // menuGameLog
        menuGameLog.Text = "Oyun günlüğü (son 15 kayıt)";
        // lblBrand
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
        lblBrand.ForeColor = Color.FromArgb(140, 170, 228);
        lblBrand.Location = new Point(48, 63);
        lblBrand.Text = "RENK / TUZAĞI";
        // lblWelcome
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Segoe UI", 10F);
        lblWelcome.ForeColor = Color.FromArgb(163, 170, 182);
        lblWelcome.Location = new Point(49, 111);
        lblWelcome.Text = "MERHABA, OYUNCU";
        // lblHero
        lblHero.AutoSize = true;
        lblHero.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold);
        lblHero.ForeColor = Color.FromArgb(237, 239, 243);
        lblHero.Location = new Point(45, 139);
        lblHero.Text = "Tuzağa düşmeden kaç puan?";
        // lblSubtitle
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.FromArgb(163, 170, 182);
        lblSubtitle.Location = new Point(50, 191);
        lblSubtitle.Size = new Size(700, 45);
        lblSubtitle.Text = "Renklerin söylediğine değil, görevin istediğine odaklan. Bir seviye seç ve en iyi skorunu geliştir.";
        // panelBestScore
        panelBestScore.BackColor = Color.FromArgb(32, 36, 44);
        panelBestScore.Controls.Add(lblBestScore);
        panelBestScore.Controls.Add(lblBestCaption);
        panelBestScore.Location = new Point(837, 85);
        panelBestScore.Name = "panelBestScore";
        panelBestScore.Size = new Size(235, 126);
        // lblBestCaption
        lblBestCaption.AutoSize = true;
        lblBestCaption.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblBestCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblBestCaption.Location = new Point(20, 19);
        lblBestCaption.Text = "KİŞİSEL EN İYİ SKOR";
        // lblBestScore
        lblBestScore.AutoSize = true;
        lblBestScore.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
        lblBestScore.ForeColor = Color.FromArgb(57, 201, 146);
        lblBestScore.Location = new Point(17, 49);
        lblBestScore.Text = "0";
        // panelLevel1
        panelLevel1.BackColor = Color.FromArgb(24, 27, 33);
        panelLevel1.Controls.Add(lblLevel1Status);
        panelLevel1.Controls.Add(btnLevel1);
        panelLevel1.Controls.Add(lblLevel1Description);
        panelLevel1.Controls.Add(lblLevel1Title);
        panelLevel1.Location = new Point(50, 250);
        panelLevel1.Name = "panelLevel1";
        panelLevel1.Size = new Size(315, 262);
        // lblLevel1Title
        lblLevel1Title.AutoSize = true;
        lblLevel1Title.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
        lblLevel1Title.ForeColor = Color.FromArgb(237, 239, 243);
        lblLevel1Title.Location = new Point(22, 24);
        lblLevel1Title.Text = "01  İlk Adım";
        // lblLevel1Description
        lblLevel1Description.Font = new Font("Segoe UI", 9.5F);
        lblLevel1Description.ForeColor = Color.FromArgb(163, 170, 182);
        lblLevel1Description.Location = new Point(26, 77);
        lblLevel1Description.Size = new Size(260, 82);
        lblLevel1Description.Text = "45 saniye · 4 renk\nSadece yazı rengini seç.\nBaşlangıç seviyesi.";
        // lblLevel1Status
        lblLevel1Status.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblLevel1Status.ForeColor = Color.FromArgb(57, 201, 146);
        lblLevel1Status.Location = new Point(26, 172);
        lblLevel1Status.Size = new Size(265, 24);
        lblLevel1Status.Text = "En iyi: 0 puan";
        lblLevel1Status.TextAlign = ContentAlignment.MiddleLeft;
        // btnLevel1
        btnLevel1.BackColor = Color.FromArgb(62, 104, 190);
        btnLevel1.Cursor = Cursors.Hand;
        btnLevel1.FlatAppearance.BorderSize = 0;
        btnLevel1.FlatStyle = FlatStyle.Flat;
        btnLevel1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnLevel1.ForeColor = Color.White;
        btnLevel1.Location = new Point(25, 202);
        btnLevel1.Size = new Size(265, 48);
        btnLevel1.Text = "İLK ADIMI AT  →";
        btnLevel1.UseVisualStyleBackColor = false;
        // panelLevel2
        panelLevel2.BackColor = Color.FromArgb(24, 27, 33);
        panelLevel2.Controls.Add(lblLevel2Status);
        panelLevel2.Controls.Add(btnLevel2);
        panelLevel2.Controls.Add(lblLevel2Description);
        panelLevel2.Controls.Add(lblLevel2Title);
        panelLevel2.Location = new Point(402, 250);
        panelLevel2.Name = "panelLevel2";
        panelLevel2.Size = new Size(315, 262);
        // lblLevel2Title
        lblLevel2Title.AutoSize = true;
        lblLevel2Title.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
        lblLevel2Title.ForeColor = Color.FromArgb(237, 239, 243);
        lblLevel2Title.Location = new Point(22, 24);
        lblLevel2Title.Text = "02  Şaşırtmaca";
        // lblLevel2Description
        lblLevel2Description.Font = new Font("Segoe UI", 9.5F);
        lblLevel2Description.ForeColor = Color.FromArgb(163, 170, 182);
        lblLevel2Description.Location = new Point(26, 77);
        lblLevel2Description.Size = new Size(260, 82);
        lblLevel2Description.Text = "40 saniye · 5 renk\nGörev rastgele değişir.\n3 doğru cevapta seri bonusu.";
        // lblLevel2Status
        lblLevel2Status.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblLevel2Status.ForeColor = Color.FromArgb(57, 201, 146);
        lblLevel2Status.Location = new Point(26, 172);
        lblLevel2Status.Size = new Size(265, 24);
        lblLevel2Status.Text = "En iyi: 0 puan";
        lblLevel2Status.TextAlign = ContentAlignment.MiddleLeft;
        // btnLevel2
        btnLevel2.BackColor = Color.FromArgb(62, 104, 190);
        btnLevel2.Cursor = Cursors.Hand;
        btnLevel2.FlatAppearance.BorderSize = 0;
        btnLevel2.FlatStyle = FlatStyle.Flat;
        btnLevel2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnLevel2.ForeColor = Color.White;
        btnLevel2.Location = new Point(25, 202);
        btnLevel2.Size = new Size(265, 48);
        btnLevel2.Text = "ŞAŞIRMADAN GEÇ  →";
        btnLevel2.UseVisualStyleBackColor = false;
        // panelLevel3
        panelLevel3.BackColor = Color.FromArgb(24, 27, 33);
        panelLevel3.Controls.Add(lblLevel3Status);
        panelLevel3.Controls.Add(btnLevel3);
        panelLevel3.Controls.Add(lblLevel3Description);
        panelLevel3.Controls.Add(lblLevel3Title);
        panelLevel3.Location = new Point(754, 250);
        panelLevel3.Name = "panelLevel3";
        panelLevel3.Size = new Size(315, 262);
        // lblLevel3Title
        lblLevel3Title.AutoSize = true;
        lblLevel3Title.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
        lblLevel3Title.ForeColor = Color.FromArgb(237, 239, 243);
        lblLevel3Title.Location = new Point(22, 24);
        lblLevel3Title.Text = "03  Büyük Tuzak";
        // lblLevel3Description
        lblLevel3Description.Font = new Font("Segoe UI", 9.5F);
        lblLevel3Description.ForeColor = Color.FromArgb(163, 170, 182);
        lblLevel3Description.Location = new Point(26, 77);
        lblLevel3Description.Size = new Size(260, 92);
        lblLevel3Description.Text = "35 saniye · 6 renk\nGörev rastgele değişir.\nYanlış cevap 2 saniye götürür.\n4 doğru cevapta yüksek bonus.";
        // lblLevel3Status
        lblLevel3Status.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblLevel3Status.ForeColor = Color.FromArgb(57, 201, 146);
        lblLevel3Status.Location = new Point(26, 172);
        lblLevel3Status.Size = new Size(265, 24);
        lblLevel3Status.Text = "En iyi: 0 puan";
        lblLevel3Status.TextAlign = ContentAlignment.MiddleLeft;
        // btnLevel3
        btnLevel3.BackColor = Color.FromArgb(62, 104, 190);
        btnLevel3.Cursor = Cursors.Hand;
        btnLevel3.FlatAppearance.BorderSize = 0;
        btnLevel3.FlatStyle = FlatStyle.Flat;
        btnLevel3.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnLevel3.ForeColor = Color.White;
        btnLevel3.Location = new Point(25, 202);
        btnLevel3.Size = new Size(265, 48);
        btnLevel3.Text = "BÜYÜK TUZAĞA GİR  →";
        btnLevel3.UseVisualStyleBackColor = false;
        // btnHistory
        btnHistory.BackColor = Color.FromArgb(43, 48, 58);
        btnHistory.Cursor = Cursors.Hand;
        btnHistory.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnHistory.ForeColor = Color.White;
        btnHistory.Location = new Point(50, 528);
        btnHistory.Size = new Size(230, 43);
        btnHistory.Text = "İSTATİSTİKLERİM  ↗";
        btnHistory.UseVisualStyleBackColor = false;
        // btnLeaderboard
        btnLeaderboard.Location = new Point(295, 528);
        btnLeaderboard.Size = new Size(230, 43);
        btnLeaderboard.Text = "SKOR TABLOSU";
        btnLeaderboard.UseVisualStyleBackColor = false;
        // btnBadges
        btnBadges.Location = new Point(540, 528);
        btnBadges.Size = new Size(200, 43);
        btnBadges.Text = "ROZETLERİM";
        btnBadges.UseVisualStyleBackColor = false;
        // btnLogout
        btnLogout.BackColor = Color.FromArgb(24, 27, 33);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9F);
        btnLogout.ForeColor = Color.FromArgb(163, 170, 182);
        btnLogout.Location = new Point(911, 528);
        btnLogout.Size = new Size(158, 43);
        btnLogout.Text = "OTURUMU KAPAT";
        btnLogout.UseVisualStyleBackColor = false;
        // lblFooter
        lblFooter.AutoSize = true;
        lblFooter.Font = new Font("Segoe UI", 8F);
        lblFooter.ForeColor = Color.FromArgb(118, 126, 140);
        lblFooter.Location = new Point(756, 541);
        lblFooter.Text = "BAK  ·  ALDANMA  ·  SEÇ";
        // MainMenuForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 17, 21);
        ClientSize = new Size(1120, 590);
        Controls.Add(lblFooter);
        Controls.Add(btnLogout);
        Controls.Add(btnHistory);
        Controls.Add(btnLeaderboard);
        Controls.Add(btnBadges);
        Controls.Add(panelLevel3);
        Controls.Add(panelLevel2);
        Controls.Add(panelLevel1);
        Controls.Add(panelBestScore);
        Controls.Add(lblSubtitle);
        Controls.Add(lblHero);
        Controls.Add(lblWelcome);
        Controls.Add(lblBrand);
        Controls.Add(menuMain);
        Font = new Font("Segoe UI", 9F);
        MainMenuStrip = menuMain;
        MinimumSize = new Size(1136, 629);
        Name = "MainMenuForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Renk Tuzağı · Ana Menü";
        menuMain.ResumeLayout(false);
        menuMain.PerformLayout();
        panelBestScore.ResumeLayout(false);
        panelBestScore.PerformLayout();
        panelLevel1.ResumeLayout(false);
        panelLevel1.PerformLayout();
        panelLevel2.ResumeLayout(false);
        panelLevel2.PerformLayout();
        panelLevel3.ResumeLayout(false);
        panelLevel3.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
