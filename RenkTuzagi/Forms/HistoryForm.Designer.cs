using System.Drawing;
using System.Windows.Forms.DataVisualization.Charting;

namespace RenkTuzagi.Forms;

public partial class HistoryForm
{
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Button btnClose = null!;
    private Label lblSummary = null!;
    private Chart chartCorrectWrong = null!;
    private Chart chartReaction = null!;
    private Chart chartLevelBest = null!;
    private Chart chartStroop = null!;
    private Button btnExportCsv = null!;
    private Button btnSaveCharts = null!;
    private Button btnClear = null!;
    private DataGridView dgvHistory = null!;
    private Label lblEmptyState = null!;

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSubtitle = new Label();
        btnClose = new Button();
        lblSummary = new Label();
        chartCorrectWrong = new Chart();
        chartReaction = new Chart();
        chartLevelBest = new Chart();
        chartStroop = new Chart();
        btnExportCsv = new Button();
        btnSaveCharts = new Button();
        btnClear = new Button();
        dgvHistory = new DataGridView();
        lblEmptyState = new Label();
        ((System.ComponentModel.ISupportInitialize)chartCorrectWrong).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chartReaction).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chartLevelBest).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chartStroop).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        SuspendLayout();
        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(237, 239, 243);
        lblTitle.Location = new Point(42, 31);
        lblTitle.Text = "İstatistiklerim";
        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(163, 170, 182);
        lblSubtitle.Location = new Point(48, 82);
        lblSubtitle.Text = "Oyun geçmişin, doğruluk oranların ve tepki süren.";
        // btnClose
        btnClose.BackColor = Color.FromArgb(43, 48, 58);
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(62, 69, 82);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(940, 38);
        btnClose.Size = new Size(135, 40);
        btnClose.Text = "← GERİ";
        btnClose.UseVisualStyleBackColor = false;
        // btnSaveCharts
        btnSaveCharts.Location = new Point(600, 38);
        btnSaveCharts.Name = "btnSaveCharts";
        btnSaveCharts.Size = new Size(165, 40);
        btnSaveCharts.Text = "GRAFİKLERİ KAYDET";
        btnSaveCharts.UseVisualStyleBackColor = false;
        // btnClear
        btnClear.Location = new Point(420, 38);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(165, 40);
        btnClear.Text = "GEÇMİŞİ TEMİZLE";
        btnClear.UseVisualStyleBackColor = false;
        // btnExportCsv
        btnExportCsv.Location = new Point(775, 38);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(155, 40);
        btnExportCsv.Text = "CSV'YE AKTAR";
        btnExportCsv.UseVisualStyleBackColor = false;
        // lblSummary
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(57, 201, 146);
        lblSummary.Location = new Point(49, 119);
        lblSummary.Text = "Henüz oyun verisi yok.";
        // chartCorrectWrong
        chartCorrectWrong.BackColor = Color.FromArgb(24, 27, 33);
        chartCorrectWrong.Location = new Point(45, 156);
        chartCorrectWrong.Name = "chartCorrectWrong";
        chartCorrectWrong.Size = new Size(247, 255);
        // chartReaction
        chartReaction.BackColor = Color.FromArgb(24, 27, 33);
        chartReaction.Location = new Point(306, 156);
        chartReaction.Name = "chartReaction";
        chartReaction.Size = new Size(247, 255);
        // chartLevelBest
        chartLevelBest.BackColor = Color.FromArgb(24, 27, 33);
        chartLevelBest.Location = new Point(567, 156);
        chartLevelBest.Name = "chartLevelBest";
        chartLevelBest.Size = new Size(247, 255);
        // chartStroop
        chartStroop.BackColor = Color.FromArgb(24, 27, 33);
        chartStroop.Location = new Point(828, 156);
        chartStroop.Name = "chartStroop";
        chartStroop.Size = new Size(247, 255);
        // dgvHistory
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.AllowUserToResizeRows = false;
        dgvHistory.BackgroundColor = Color.FromArgb(24, 27, 33);
        dgvHistory.BorderStyle = BorderStyle.None;
        dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgvHistory.ColumnHeadersHeight = 38;
        dgvHistory.EnableHeadersVisualStyles = false;
        dgvHistory.Location = new Point(45, 440);
        dgvHistory.MultiSelect = false;
        dgvHistory.ReadOnly = true;
        dgvHistory.RowHeadersVisible = false;
        dgvHistory.RowTemplate.Height = 34;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.Size = new Size(1030, 260);
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(43, 48, 58);
        dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        dgvHistory.DefaultCellStyle.BackColor = Color.FromArgb(24, 27, 33);
        dgvHistory.DefaultCellStyle.ForeColor = Color.FromArgb(226, 230, 236);
        dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 66, 96);
        dgvHistory.DefaultCellStyle.SelectionForeColor = Color.White;
        dgvHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 32, 39);
        dgvHistory.GridColor = Color.FromArgb(47, 53, 64);
        // lblEmptyState
        lblEmptyState.Font = new Font("Segoe UI", 10F);
        lblEmptyState.ForeColor = Color.FromArgb(163, 170, 182);
        lblEmptyState.Location = new Point(45, 718);
        lblEmptyState.Size = new Size(1030, 30);
        lblEmptyState.Text = "Grafiklerde gösterilecek veri bulunamadı. Bir oyun tamamladıktan sonra istatistikler burada görünecek.";
        lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
        // HistoryForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(15, 17, 21);
        ClientSize = new Size(1120, 770);
        Controls.Add(lblEmptyState);
        Controls.Add(dgvHistory);
        Controls.Add(chartReaction);
        Controls.Add(chartCorrectWrong);
        Controls.Add(chartLevelBest);
        Controls.Add(chartStroop);
        Controls.Add(btnSaveCharts);
        Controls.Add(btnClear);
        Controls.Add(btnExportCsv);
        Controls.Add(lblSummary);
        Controls.Add(btnClose);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "HistoryForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Renk Tuzağı · İstatistikler";
        ((System.ComponentModel.ISupportInitialize)chartCorrectWrong).EndInit();
        ((System.ComponentModel.ISupportInitialize)chartReaction).EndInit();
        ((System.ComponentModel.ISupportInitialize)chartLevelBest).EndInit();
        ((System.ComponentModel.ISupportInitialize)chartStroop).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
