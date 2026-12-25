using System.Drawing;

namespace RenkTuzagi.Forms;

public partial class GameForm
{
    private Panel panelHeader = null!;
    private Label lblGameTitle = null!;
    private Label lblLevelName = null!;
    private Label lblTimeCaption = null!;
    private Label lblTimeValue = null!;
    private Label lblScoreCaption = null!;
    private Label lblScoreValue = null!;
    private Label lblQuestionCaption = null!;
    private Label lblQuestionValue = null!;
    private Label lblStreakCaption = null!;
    private Label lblStreakValue = null!;
    private ProgressBar progressTime = null!;
    private Panel panelPlay = null!;
    private Label lblSmallHeading = null!;
    private Label lblInstruction = null!;
    private Label lblStimulus = null!;
    private Label lblFeedback = null!;
    private Label lblHelp = null!;
    private Button btnRed = null!;
    private Button btnBlue = null!;
    private Button btnGreen = null!;
    private Button btnYellow = null!;
    private Button btnPurple = null!;
    private Button btnPink = null!;
    private Button btnStartRound = null!;
    private Button btnExit = null!;

    private void InitializeComponent()
    {
        panelHeader = new Panel();
        lblGameTitle = new Label();
        lblLevelName = new Label();
        lblTimeCaption = new Label();
        lblTimeValue = new Label();
        lblScoreCaption = new Label();
        lblScoreValue = new Label();
        lblQuestionCaption = new Label();
        lblQuestionValue = new Label();
        lblStreakCaption = new Label();
        lblStreakValue = new Label();
        progressTime = new ProgressBar();
        panelPlay = new Panel();
        lblSmallHeading = new Label();
        lblInstruction = new Label();
        lblStimulus = new Label();
        lblFeedback = new Label();
        lblHelp = new Label();
        btnRed = new Button();
        btnBlue = new Button();
        btnGreen = new Button();
        btnYellow = new Button();
        btnPurple = new Button();
        btnPink = new Button();
        btnStartRound = new Button();
        btnExit = new Button();
        panelHeader.SuspendLayout();
        panelPlay.SuspendLayout();
        SuspendLayout();
        // panelHeader
        panelHeader.BackColor = Color.FromArgb(24, 27, 33);
        panelHeader.Controls.Add(btnExit);
        panelHeader.Controls.Add(lblStreakValue);
        panelHeader.Controls.Add(lblStreakCaption);
        panelHeader.Controls.Add(lblQuestionValue);
        panelHeader.Controls.Add(lblQuestionCaption);
        panelHeader.Controls.Add(lblScoreValue);
        panelHeader.Controls.Add(lblScoreCaption);
        panelHeader.Controls.Add(lblTimeValue);
        panelHeader.Controls.Add(lblTimeCaption);
        panelHeader.Controls.Add(lblLevelName);
        panelHeader.Controls.Add(lblGameTitle);
        panelHeader.Location = new Point(30, 30);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(1120, 132);
        // lblGameTitle
        lblGameTitle.AutoSize = true;
        lblGameTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        lblGameTitle.ForeColor = Color.FromArgb(237, 239, 243);
        lblGameTitle.Location = new Point(25, 19);
        lblGameTitle.Text = "RENK TUZAĞI";
        // lblLevelName
        lblLevelName.AutoSize = true;
        lblLevelName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblLevelName.ForeColor = Color.FromArgb(140, 170, 228);
        lblLevelName.Location = new Point(27, 68);
        lblLevelName.Text = "SEVİYE";
        // lblTimeCaption
        lblTimeCaption.AutoSize = true;
        lblTimeCaption.Font = new Font("Segoe UI", 8F);
        lblTimeCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblTimeCaption.Location = new Point(370, 22);
        lblTimeCaption.Text = "KALAN SÜRE";
        // lblTimeValue
        lblTimeValue.AutoSize = true;
        lblTimeValue.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblTimeValue.ForeColor = Color.FromArgb(255, 190, 92);
        lblTimeValue.Location = new Point(367, 48);
        lblTimeValue.Text = "60";
        // lblScoreCaption
        lblScoreCaption.AutoSize = true;
        lblScoreCaption.Font = new Font("Segoe UI", 8F);
        lblScoreCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblScoreCaption.Location = new Point(535, 22);
        lblScoreCaption.Text = "PUAN";
        // lblScoreValue
        lblScoreValue.AutoSize = true;
        lblScoreValue.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblScoreValue.ForeColor = Color.FromArgb(57, 201, 146);
        lblScoreValue.Location = new Point(531, 48);
        lblScoreValue.Text = "0";
        // lblQuestionCaption
        lblQuestionCaption.AutoSize = true;
        lblQuestionCaption.Font = new Font("Segoe UI", 8F);
        lblQuestionCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblQuestionCaption.Location = new Point(699, 22);
        lblQuestionCaption.Text = "SORU";
        // lblQuestionValue
        lblQuestionValue.AutoSize = true;
        lblQuestionValue.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblQuestionValue.ForeColor = Color.FromArgb(237, 239, 243);
        lblQuestionValue.Location = new Point(695, 48);
        lblQuestionValue.Text = "0";
        // lblStreakCaption
        lblStreakCaption.AutoSize = true;
        lblStreakCaption.Font = new Font("Segoe UI", 8F);
        lblStreakCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblStreakCaption.Location = new Point(866, 22);
        lblStreakCaption.Text = "DOĞRU SERİSİ";
        // lblStreakValue
        lblStreakValue.AutoSize = true;
        lblStreakValue.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblStreakValue.ForeColor = Color.FromArgb(140, 170, 228);
        lblStreakValue.Location = new Point(863, 48);
        lblStreakValue.Text = "0";
        // progressTime
        progressTime.Location = new Point(31, 173);
        progressTime.Name = "progressTime";
        progressTime.Size = new Size(1118, 8);
        progressTime.Style = ProgressBarStyle.Continuous;
        // panelPlay
        panelPlay.BackColor = Color.FromArgb(24, 27, 33);
        panelPlay.Controls.Add(btnPink);
        panelPlay.Controls.Add(btnPurple);
        panelPlay.Controls.Add(btnYellow);
        panelPlay.Controls.Add(btnGreen);
        panelPlay.Controls.Add(btnBlue);
        panelPlay.Controls.Add(btnRed);
        panelPlay.Controls.Add(lblHelp);
        panelPlay.Controls.Add(lblFeedback);
        panelPlay.Controls.Add(lblStimulus);
        panelPlay.Controls.Add(lblInstruction);
        panelPlay.Controls.Add(lblSmallHeading);
        panelPlay.Controls.Add(btnStartRound);
        panelPlay.Location = new Point(30, 205);
        panelPlay.Name = "panelPlay";
        panelPlay.Size = new Size(1120, 500);
        // lblSmallHeading
        lblSmallHeading.AutoSize = true;
        lblSmallHeading.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblSmallHeading.ForeColor = Color.FromArgb(163, 170, 182);
        lblSmallHeading.Location = new Point(31, 25);
        lblSmallHeading.Text = "GÖREVİ DİKKATLE OKU";
        // lblInstruction
        lblInstruction.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        lblInstruction.ForeColor = Color.FromArgb(237, 239, 243);
        lblInstruction.Location = new Point(31, 62);
        lblInstruction.Size = new Size(1058, 42);
        lblInstruction.Text = "GÖREVE HAZIR OLDUĞUNDA OYUNA BAŞLA BUTONUNA BAS";
        lblInstruction.TextAlign = ContentAlignment.MiddleCenter;
        // lblStimulus
        lblStimulus.Font = new Font("Segoe UI Black", 43F, FontStyle.Bold);
        lblStimulus.ForeColor = Color.FromArgb(237, 239, 243);
        lblStimulus.Location = new Point(31, 112);
        lblStimulus.Size = new Size(1058, 100);
        lblStimulus.Text = "HAZIR MISIN?";
        lblStimulus.TextAlign = ContentAlignment.MiddleCenter;
        // lblFeedback
        lblFeedback.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblFeedback.ForeColor = Color.FromArgb(163, 170, 182);
        lblFeedback.Location = new Point(31, 218);
        lblFeedback.Size = new Size(1058, 30);
        lblFeedback.Text = "Doğru seçimi yaparak puan kazan.";
        lblFeedback.TextAlign = ContentAlignment.MiddleCenter;
        // btnRed
        btnRed.BackColor = Color.FromArgb(220, 65, 78);
        btnRed.Cursor = Cursors.Hand;
        btnRed.FlatAppearance.BorderColor = Color.FromArgb(235, 240, 248);
        btnRed.FlatStyle = FlatStyle.Flat;
        btnRed.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnRed.ForeColor = Color.White;
        btnRed.Location = new Point(60, 270);
        btnRed.Size = new Size(235, 66);
        btnRed.Text = "KIRMIZI";
        btnRed.UseVisualStyleBackColor = false;
        // btnBlue
        btnBlue.BackColor = Color.FromArgb(55, 125, 225);
        btnBlue.Cursor = Cursors.Hand;
        btnBlue.FlatAppearance.BorderColor = Color.FromArgb(235, 240, 248);
        btnBlue.FlatStyle = FlatStyle.Flat;
        btnBlue.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnBlue.ForeColor = Color.White;
        btnBlue.Location = new Point(315, 270);
        btnBlue.Size = new Size(235, 66);
        btnBlue.Text = "MAVİ";
        btnBlue.UseVisualStyleBackColor = false;
        // btnGreen
        btnGreen.BackColor = Color.FromArgb(35, 157, 111);
        btnGreen.Cursor = Cursors.Hand;
        btnGreen.FlatAppearance.BorderColor = Color.FromArgb(235, 240, 248);
        btnGreen.FlatStyle = FlatStyle.Flat;
        btnGreen.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnGreen.ForeColor = Color.White;
        btnGreen.Location = new Point(570, 270);
        btnGreen.Size = new Size(235, 66);
        btnGreen.Text = "YEŞİL";
        btnGreen.UseVisualStyleBackColor = false;
        // btnYellow
        btnYellow.BackColor = Color.FromArgb(245, 190, 55);
        btnYellow.Cursor = Cursors.Hand;
        btnYellow.FlatAppearance.BorderColor = Color.FromArgb(235, 240, 248);
        btnYellow.FlatStyle = FlatStyle.Flat;
        btnYellow.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnYellow.ForeColor = Color.FromArgb(35, 39, 48);
        btnYellow.Location = new Point(825, 270);
        btnYellow.Size = new Size(235, 66);
        btnYellow.Text = "SARI";
        btnYellow.UseVisualStyleBackColor = false;
        // btnPurple
        btnPurple.BackColor = Color.FromArgb(139, 92, 205);
        btnPurple.Cursor = Cursors.Hand;
        btnPurple.FlatAppearance.BorderColor = Color.FromArgb(235, 240, 248);
        btnPurple.FlatStyle = FlatStyle.Flat;
        btnPurple.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnPurple.ForeColor = Color.White;
        btnPurple.Location = new Point(315, 350);
        btnPurple.Size = new Size(235, 60);
        btnPurple.Text = "MOR";
        btnPurple.UseVisualStyleBackColor = false;
        // btnPink
        btnPink.BackColor = Color.FromArgb(255, 105, 190);
        btnPink.Cursor = Cursors.Hand;
        btnPink.FlatAppearance.BorderColor = Color.FromArgb(235, 240, 248);
        btnPink.FlatStyle = FlatStyle.Flat;
        btnPink.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnPink.ForeColor = Color.White;
        btnPink.Location = new Point(570, 350);
        btnPink.Size = new Size(235, 60);
        btnPink.Text = "PEMBE";
        btnPink.UseVisualStyleBackColor = false;
        // lblHelp
        lblHelp.AutoSize = false;
        lblHelp.Font = new Font("Segoe UI", 8.5F);
        lblHelp.ForeColor = Color.FromArgb(124, 132, 146);
        lblHelp.Location = new Point(31, 414);
        lblHelp.Size = new Size(1058, 20);
        lblHelp.TextAlign = ContentAlignment.MiddleCenter;
        lblHelp.Text = "İpucu: Kelimenin anlamı ile ekranda görünen yazı rengini birbirinden ayır.";
        // btnStartRound
        btnStartRound.BackColor = Color.FromArgb(62, 104, 190);
        btnStartRound.Cursor = Cursors.Hand;
        btnStartRound.FlatAppearance.BorderSize = 0;
        btnStartRound.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 122, 208);
        btnStartRound.FlatStyle = FlatStyle.Flat;
        btnStartRound.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        btnStartRound.ForeColor = Color.White;
        btnStartRound.Location = new Point(380, 360);
        btnStartRound.Size = new Size(360, 46);
        btnStartRound.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        btnStartRound.FlatAppearance.BorderSize = 1;
        btnStartRound.FlatAppearance.BorderColor = Color.FromArgb(160, 185, 232);
        btnStartRound.Text = "OYUNA BAŞLA";
        btnStartRound.UseVisualStyleBackColor = false;
        // btnExit
        btnExit.BackColor = Color.FromArgb(43, 48, 58);
        btnExit.Cursor = Cursors.Hand;
        btnExit.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(900, 44);
        btnExit.Size = new Size(200, 42);
        btnExit.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnExit.Text = "← SEVİYE SEÇİMİ";
        btnExit.UseVisualStyleBackColor = false;
        // GameForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 17, 21);
        ClientSize = new Size(1100, 680);
        Controls.Add(panelPlay);
        Controls.Add(progressTime);
        Controls.Add(panelHeader);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "GameForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Renk Tuzağı · Oyun";
        MinimumSize = new Size(900, 560);
        btnStartRound.Enabled = true;
        btnStartRound.Visible = true;
        btnStartRound.TabStop = true;
        btnStartRound.BringToFront();
        btnExit.BringToFront();
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelPlay.ResumeLayout(false);
        panelPlay.PerformLayout();
        ResumeLayout(false);
    }
}
