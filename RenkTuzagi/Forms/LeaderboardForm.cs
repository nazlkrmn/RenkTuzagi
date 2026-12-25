using RenkTuzagi.Models;
using RenkTuzagi.Services;

namespace RenkTuzagi.Forms;

public partial class LeaderboardForm : Form
{
    public LeaderboardForm()
    {
        InitializeComponent();
        Theme.StyleSecondary(btnClose);
        btnClose.Click += (_, _) => Close();
        CancelButton = btnClose; // Esc de geri döner
        ControlBox = false;      // pencere yalnızca GERİ düğmesiyle kapanır

        SetupGrid(dgvPlayers);
        AddColumn(dgvPlayers, "SIRA", nameof(PlayerSummary.Rank), 45);
        AddColumn(dgvPlayers, "OYUNCU", nameof(PlayerSummary.Username), 130);
        AddColumn(dgvPlayers, "OYUN", nameof(PlayerSummary.GameCount), 55);
        AddColumn(dgvPlayers, "EN İYİ", nameof(PlayerSummary.BestScore), 65);
        AddColumn(dgvPlayers, "SEVİYE 1", nameof(PlayerSummary.BestLevel1), 70);
        AddColumn(dgvPlayers, "SEVİYE 2", nameof(PlayerSummary.BestLevel2), 70);
        AddColumn(dgvPlayers, "SEVİYE 3", nameof(PlayerSummary.BestLevel3), 70);
        AddColumn(dgvPlayers, "DOĞRU", nameof(PlayerSummary.TotalCorrect), 60);
        AddColumn(dgvPlayers, "YANLIŞ", nameof(PlayerSummary.TotalWrong), 60);
        AddColumn(dgvPlayers, "KAYIT TARİHİ", nameof(PlayerSummary.RegisteredAt), 100, "dd.MM.yyyy");

        SetupGrid(dgvGames);
        AddColumn(dgvGames, "TARİH", nameof(GameResult.PlayedAt), 120, "dd.MM.yyyy HH:mm");
        AddColumn(dgvGames, "OYUNCU", nameof(GameResult.Username), 110);
        AddColumn(dgvGames, "SEVİYE", nameof(GameResult.LevelName), 160);
        AddColumn(dgvGames, "PUAN", nameof(GameResult.Score), 55);
        AddColumn(dgvGames, "DOĞRU", nameof(GameResult.CorrectCount), 55);
        AddColumn(dgvGames, "YANLIŞ", nameof(GameResult.WrongCount), 55);
        AddColumn(dgvGames, "ORT. TEPKİ (ms)", nameof(GameResult.AverageReactionMs), 90, "0");

        dgvPlayers.DataSource = DatabaseService.GetLeaderboard();
        dgvGames.DataSource = DatabaseService.GetAllResults();
    }

    private static void SetupGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Theme.Panel;
        grid.GridColor = Theme.CardLight;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.CardLight;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Text;
        grid.DefaultCellStyle.BackColor = Theme.Panel;
        grid.DefaultCellStyle.ForeColor = Theme.Text;
        grid.DefaultCellStyle.SelectionBackColor = Theme.Card;
        grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
    }

    private static void AddColumn(DataGridView grid, string header, string property, int weight, string format = "")
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            FillWeight = weight,
            DefaultCellStyle = new DataGridViewCellStyle { Format = format }
        });
    }
}
