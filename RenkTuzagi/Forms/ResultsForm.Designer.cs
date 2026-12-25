using System.Drawing;

namespace RenkTuzagi.Forms;

public partial class ResultsForm
{
    private Label lblEyebrow = null!;
    private Label lblTitle = null!;
    private Label lblScoreCaption = null!;
    private Label lblScore = null!;
    private Panel panelMetrics = null!;
    private Label lblCorrectCaption = null!;
    private Label lblCorrect = null!;
    private Label lblWrongCaption = null!;
    private Label lblWrong = null!;
    private Label lblAccuracyCaption = null!;
    private Label lblAccuracy = null!;
    private Label lblReactionCaption = null!;
    private Label lblReaction = null!;
    private Label lblLevel = null!;
    private Label lblBadge = null!;
    private Label lblAnalysisTitle = null!;
    private Label lblAnalysis = null!;
    private Label lblFact = null!;
    private Label lblMessage = null!;
    private Button btnSaveReport = null!;
    private Button btnBack = null!;

    private void InitializeComponent()
    {
        lblEyebrow = new Label();
        lblTitle = new Label();
        lblScoreCaption = new Label();
        lblScore = new Label();
        panelMetrics = new Panel();
        lblCorrectCaption = new Label();
        lblCorrect = new Label();
        lblWrongCaption = new Label();
        lblWrong = new Label();
        lblAccuracyCaption = new Label();
        lblAccuracy = new Label();
        lblReactionCaption = new Label();
        lblReaction = new Label();
        lblLevel = new Label();
        lblBadge = new Label();
        lblAnalysisTitle = new Label();
        lblAnalysis = new Label();
        lblFact = new Label();
        lblMessage = new Label();
        btnSaveReport = new Button();
        btnBack = new Button();
        panelMetrics.SuspendLayout();
        SuspendLayout();
        // lblEyebrow
        lblEyebrow.AutoSize = true;
        lblEyebrow.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblEyebrow.ForeColor = Color.FromArgb(140, 170, 228);
        lblEyebrow.Location = new Point(54, 44);
        lblEyebrow.Text = "OTURUM TAMAMLANDI";
        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 27F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(237, 239, 243);
        lblTitle.Location = new Point(50, 75);
        lblTitle.Text = "Güzel iş çıkardın!";
        // lblLevel
        lblLevel.AutoSize = true;
        lblLevel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblLevel.ForeColor = Color.FromArgb(163, 170, 182);
        lblLevel.Location = new Point(56, 127);
        lblLevel.Text = "SEVİYE";
        // lblBadge
        lblBadge.AutoSize = true;
        lblBadge.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblBadge.ForeColor = Color.FromArgb(255, 190, 92);
        lblBadge.Location = new Point(510, 127);
        lblBadge.Text = "ROZETİN";
        // lblScoreCaption
        lblScoreCaption.AutoSize = true;
        lblScoreCaption.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblScoreCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblScoreCaption.Location = new Point(56, 183);
        lblScoreCaption.Text = "TOPLAM PUAN";
        // lblScore
        lblScore.AutoSize = true;
        lblScore.Font = new Font("Segoe UI Black", 48F, FontStyle.Bold);
        lblScore.ForeColor = Color.FromArgb(57, 201, 146);
        lblScore.Location = new Point(48, 207);
        lblScore.Text = "0";
        // panelMetrics
        panelMetrics.BackColor = Color.FromArgb(24, 27, 33);
        panelMetrics.Controls.Add(lblReaction);
        panelMetrics.Controls.Add(lblReactionCaption);
        panelMetrics.Controls.Add(lblAccuracy);
        panelMetrics.Controls.Add(lblAccuracyCaption);
        panelMetrics.Controls.Add(lblWrong);
        panelMetrics.Controls.Add(lblWrongCaption);
        panelMetrics.Controls.Add(lblCorrect);
        panelMetrics.Controls.Add(lblCorrectCaption);
        panelMetrics.Location = new Point(510, 176);
        panelMetrics.Size = new Size(510, 210);
        // lblCorrectCaption
        lblCorrectCaption.AutoSize = true;
        lblCorrectCaption.Font = new Font("Segoe UI", 8.5F);
        lblCorrectCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblCorrectCaption.Location = new Point(30, 28);
        lblCorrectCaption.Text = "DOĞRU CEVAP";
        // lblCorrect
        lblCorrect.AutoSize = true;
        lblCorrect.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        lblCorrect.ForeColor = Color.FromArgb(57, 201, 146);
        lblCorrect.Location = new Point(27, 53);
        lblCorrect.Text = "0";
        // lblWrongCaption
        lblWrongCaption.AutoSize = true;
        lblWrongCaption.Font = new Font("Segoe UI", 8.5F);
        lblWrongCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblWrongCaption.Location = new Point(155, 28);
        lblWrongCaption.Text = "YANLIŞ CEVAP";
        // lblWrong
        lblWrong.AutoSize = true;
        lblWrong.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        lblWrong.ForeColor = Color.FromArgb(255, 107, 120);
        lblWrong.Location = new Point(151, 53);
        lblWrong.Text = "0";
        // lblAccuracyCaption
        lblAccuracyCaption.AutoSize = true;
        lblAccuracyCaption.Font = new Font("Segoe UI", 8.5F);
        lblAccuracyCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblAccuracyCaption.Location = new Point(284, 28);
        lblAccuracyCaption.Text = "BAŞARI ORANI";
        // lblAccuracy
        lblAccuracy.AutoSize = true;
        lblAccuracy.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        lblAccuracy.ForeColor = Color.FromArgb(140, 170, 228);
        lblAccuracy.Location = new Point(280, 53);
        lblAccuracy.Text = "%0";
        // lblReactionCaption
        lblReactionCaption.AutoSize = true;
        lblReactionCaption.Font = new Font("Segoe UI", 8.5F);
        lblReactionCaption.ForeColor = Color.FromArgb(163, 170, 182);
        lblReactionCaption.Location = new Point(30, 127);
        lblReactionCaption.Text = "ORTALAMA TEPKİ SÜRESİ";
        // lblReaction
        lblReaction.AutoSize = true;
        lblReaction.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
        lblReaction.ForeColor = Color.FromArgb(255, 190, 92);
        lblReaction.Location = new Point(27, 151);
        lblReaction.Text = "0 ms";
        // lblMessage
        lblMessage.Font = new Font("Segoe UI", 10F);
        lblMessage.ForeColor = Color.FromArgb(163, 170, 182);
        lblMessage.Location = new Point(56, 330);
        lblMessage.Size = new Size(400, 70);
        lblMessage.Text = "Her denemede biraz daha gelişebilirsin.";
        // btnSaveReport
        btnSaveReport.BackColor = Color.FromArgb(62, 104, 190);
        btnSaveReport.Cursor = Cursors.Hand;
        btnSaveReport.FlatAppearance.BorderSize = 0;
        btnSaveReport.FlatStyle = FlatStyle.Flat;
        btnSaveReport.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnSaveReport.ForeColor = Color.White;
        btnSaveReport.Location = new Point(510, 438);
        btnSaveReport.Size = new Size(245, 52);
        btnSaveReport.Text = "SONUÇ KARNESİNİ KAYDET  ↓";
        btnSaveReport.UseVisualStyleBackColor = false;
        // btnBack
        btnBack.BackColor = Color.FromArgb(43, 48, 58);
        btnBack.Cursor = Cursors.Hand;
        btnBack.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnBack.ForeColor = Color.White;
        btnBack.Location = new Point(775, 438);
        btnBack.Size = new Size(245, 52);
        btnBack.Text = "ANA MENÜYE DÖN";
        btnBack.UseVisualStyleBackColor = false;
        // lblAnalysisTitle
        lblAnalysisTitle.AutoSize = true;
        lblAnalysisTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblAnalysisTitle.ForeColor = Color.FromArgb(140, 170, 228);
        lblAnalysisTitle.Location = new Point(56, 505);
        lblAnalysisTitle.Text = "ODAK ANALİZİN";
        // lblAnalysis
        lblAnalysis.Font = new Font("Segoe UI", 10.5F);
        lblAnalysis.ForeColor = Color.FromArgb(237, 239, 243);
        lblAnalysis.Location = new Point(56, 528);
        lblAnalysis.Size = new Size(964, 52);
        // lblFact
        lblFact.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblFact.ForeColor = Color.FromArgb(163, 170, 182);
        lblFact.Location = new Point(56, 584);
        lblFact.Size = new Size(964, 48);
        // ResultsForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 17, 21);
        ClientSize = new Size(1080, 645);
        Controls.Add(btnBack);
        Controls.Add(btnSaveReport);
        Controls.Add(lblMessage);
        Controls.Add(panelMetrics);
        Controls.Add(lblScore);
        Controls.Add(lblScoreCaption);
        Controls.Add(lblLevel);
        Controls.Add(lblBadge);
        Controls.Add(lblAnalysisTitle);
        Controls.Add(lblAnalysis);
        Controls.Add(lblFact);
        Controls.Add(lblTitle);
        Controls.Add(lblEyebrow);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ResultsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Renk Tuzağı · Sonuç";
        panelMetrics.ResumeLayout(false);
        panelMetrics.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
