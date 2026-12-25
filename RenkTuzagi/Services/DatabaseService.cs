using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using RenkTuzagi.Models;

namespace RenkTuzagi.Services;

/// <summary>
/// SQLite bağlantısı, tablo oluşturma, kullanıcı ve oyun sonucu işlemleri.
/// </summary>
public static class DatabaseService
{
    private static readonly string DataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RenkTuzagi");

    public static string DatabasePath => Path.Combine(DataFolder, "renk_tuzagi.db");

    private static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = DatabasePath,
        ForeignKeys = true
    }.ToString();

    private static SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public static void Initialize()
    {
        Directory.CreateDirectory(DataFolder);
        CopyOldDatabase();

        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
                Username     TEXT NOT NULL COLLATE NOCASE UNIQUE,
                PasswordHash TEXT NOT NULL,
                PasswordSalt TEXT NOT NULL,
                CreatedAt    TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS GameResults (
                ResultId          INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId            INTEGER NOT NULL,
                Level             INTEGER NOT NULL,
                LevelName         TEXT NOT NULL,
                Score             INTEGER NOT NULL,
                CorrectCount      INTEGER NOT NULL,
                WrongCount        INTEGER NOT NULL,
                AverageReactionMs REAL NOT NULL,
                PlayedSeconds     INTEGER NOT NULL,
                PlayedAt          TEXT NOT NULL,
                FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS IX_GameResults_UserId_PlayedAt
            ON GameResults(UserId, PlayedAt DESC);
            """;
        command.ExecuteNonQuery();

        AddColumnIfMissing(connection, "InkReactionMs");
        AddColumnIfMissing(connection, "WordReactionMs");
    }

    /// <summary>Eski veritabanlarına yeni sütunu veri kaybetmeden ekler.</summary>
    private static void AddColumnIfMissing(SqliteConnection connection, string column)
    {
        using var check = connection.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM pragma_table_info('GameResults') WHERE name = $name;";
        check.Parameters.AddWithValue("$name", column);
        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
            return;

        using var alter = connection.CreateCommand();
        alter.CommandText = $"ALTER TABLE GameResults ADD COLUMN {column} REAL NOT NULL DEFAULT 0;";
        alter.ExecuteNonQuery();
    }

    /// <summary>Oyunun eski adıyla oluşturulmuş veritabanı varsa bir kez kopyalar.</summary>
    private static void CopyOldDatabase()
    {
        string oldPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StroopArena", "stroop_arena.db");

        if (!File.Exists(DatabasePath) && File.Exists(oldPath))
            File.Copy(oldPath, DatabasePath);
    }

    public static bool CreateUser(string username, string password, out string message)
    {
        username = username.Trim();
        if (username.Length < 3 || username.Length > 24)
        {
            message = "Kullanıcı adı 3 ile 24 karakter arasında olmalıdır.";
            return false;
        }

        if (password.Length < 8)
        {
            message = "Parola en az 8 karakter olmalıdır.";
            return false;
        }

        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            120_000,
            HashAlgorithmName.SHA256,
            32);

        try
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Users (Username, PasswordHash, PasswordSalt, CreatedAt)
                VALUES ($username, $hash, $salt, $createdAt);
                """;
            command.Parameters.AddWithValue("$username", username);
            command.Parameters.AddWithValue("$hash", Convert.ToBase64String(hash));
            command.Parameters.AddWithValue("$salt", Convert.ToBase64String(salt));
            command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("O"));
            command.ExecuteNonQuery();

            message = "Hesabın oluşturuldu. Giriş yapabilirsin.";
            return true;
        }
        catch (SqliteException exception) when (exception.SqliteErrorCode == 19)
        {
            message = "Bu kullanıcı adı zaten kullanılıyor. Başka bir ad dene.";
            return false;
        }
    }

    public static AppUser? Authenticate(string username, string password)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT UserId, Username, PasswordHash, PasswordSalt
            FROM Users
            WHERE Username = $username COLLATE NOCASE;
            """;
        command.Parameters.AddWithValue("$username", username.Trim());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        int userId = reader.GetInt32(0);
        string storedUsername = reader.GetString(1);
        byte[] storedHash = Convert.FromBase64String(reader.GetString(2));
        byte[] salt = Convert.FromBase64String(reader.GetString(3));

        byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            120_000,
            HashAlgorithmName.SHA256,
            32);

        if (!CryptographicOperations.FixedTimeEquals(storedHash, enteredHash))
            return null;

        return new AppUser { UserId = userId, Username = storedUsername };
    }

    public static void SaveResult(GameResult result)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO GameResults
            (UserId, Level, LevelName, Score, CorrectCount, WrongCount,
             AverageReactionMs, PlayedSeconds, PlayedAt, InkReactionMs, WordReactionMs)
            VALUES
            ($userId, $level, $levelName, $score, $correct, $wrong,
             $reaction, $playedSeconds, $playedAt, $ink, $word);
            """;
        command.Parameters.AddWithValue("$userId", result.UserId);
        command.Parameters.AddWithValue("$level", result.Level);
        command.Parameters.AddWithValue("$levelName", result.LevelName);
        command.Parameters.AddWithValue("$score", result.Score);
        command.Parameters.AddWithValue("$correct", result.CorrectCount);
        command.Parameters.AddWithValue("$wrong", result.WrongCount);
        command.Parameters.AddWithValue("$reaction", result.AverageReactionMs);
        command.Parameters.AddWithValue("$playedSeconds", result.PlayedSeconds);
        command.Parameters.AddWithValue("$playedAt", result.PlayedAt.ToString("O"));
        command.Parameters.AddWithValue("$ink", result.InkReactionMs);
        command.Parameters.AddWithValue("$word", result.WordReactionMs);
        command.ExecuteNonQuery();
    }

    public static List<GameResult> GetRecentResults(int userId, int limit = 20)
    {
        var results = new List<GameResult>();
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT r.ResultId, r.UserId, u.Username, r.Level, r.LevelName,
                   r.Score, r.CorrectCount, r.WrongCount, r.AverageReactionMs,
                   r.PlayedSeconds, r.PlayedAt, r.InkReactionMs, r.WordReactionMs
            FROM GameResults r
            INNER JOIN Users u ON u.UserId = r.UserId
            WHERE r.UserId = $userId
            ORDER BY r.PlayedAt DESC
            LIMIT $limit;
            """;
        command.Parameters.AddWithValue("$userId", userId);
        command.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 200));

        using var reader = command.ExecuteReader();
        while (reader.Read())
            results.Add(ReadResult(reader));

        return results;
    }

    public static int GetBestScore(int userId)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COALESCE(MAX(Score), 0) FROM GameResults WHERE UserId = $userId;";
        command.Parameters.AddWithValue("$userId", userId);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Kullanıcının belirli bir seviyedeki en yüksek puanı (seviye kilidi için).</summary>
    public static int GetBestScoreForLevel(int userId, int level)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COALESCE(MAX(Score), 0) FROM GameResults WHERE UserId = $userId AND Level = $level;";
        command.Parameters.AddWithValue("$userId", userId);
        command.Parameters.AddWithValue("$level", level);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Kayıtlı bütün oyuncuları en yüksek puana göre sıralar.</summary>
    public static List<PlayerSummary> GetLeaderboard()
    {
        var players = new List<PlayerSummary>();
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT u.Username,
                   COUNT(r.ResultId),
                   COALESCE(MAX(r.Score), 0),
                   COALESCE(MAX(CASE WHEN r.Level = 1 THEN r.Score END), 0),
                   COALESCE(MAX(CASE WHEN r.Level = 2 THEN r.Score END), 0),
                   COALESCE(MAX(CASE WHEN r.Level = 3 THEN r.Score END), 0),
                   COALESCE(SUM(r.CorrectCount), 0),
                   COALESCE(SUM(r.WrongCount), 0),
                   u.CreatedAt
            FROM Users u
            LEFT JOIN GameResults r ON r.UserId = u.UserId
            GROUP BY u.UserId, u.Username, u.CreatedAt
            ORDER BY 3 DESC, u.Username;
            """;

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            players.Add(new PlayerSummary
            {
                Rank = players.Count + 1,
                Username = reader.GetString(0),
                GameCount = reader.GetInt32(1),
                BestScore = reader.GetInt32(2),
                BestLevel1 = reader.GetInt32(3),
                BestLevel2 = reader.GetInt32(4),
                BestLevel3 = reader.GetInt32(5),
                TotalCorrect = reader.GetInt32(6),
                TotalWrong = reader.GetInt32(7),
                RegisteredAt = DateTime.Parse(reader.GetString(8), null, System.Globalization.DateTimeStyles.RoundtripKind).ToLocalTime()
            });
        }

        return players;
    }

    /// <summary>Bütün oyuncuların oynadığı bütün oyunları, en yeniden eskiye getirir.</summary>
    public static List<GameResult> GetAllResults()
    {
        var results = new List<GameResult>();
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT r.ResultId, r.UserId, u.Username, r.Level, r.LevelName,
                   r.Score, r.CorrectCount, r.WrongCount, r.AverageReactionMs,
                   r.PlayedSeconds, r.PlayedAt, r.InkReactionMs, r.WordReactionMs
            FROM GameResults r
            INNER JOIN Users u ON u.UserId = r.UserId
            ORDER BY r.PlayedAt DESC;
            """;

        using var reader = command.ExecuteReader();
        while (reader.Read())
            results.Add(ReadResult(reader));

        return results;
    }

    /// <summary>Yalnızca bu kullanıcının oyun sonuçlarını siler; hesabı kalır.</summary>
    public static int DeleteResults(int userId)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM GameResults WHERE UserId = $userId;";
        command.Parameters.AddWithValue("$userId", userId);
        return command.ExecuteNonQuery();
    }

    private static GameResult ReadResult(SqliteDataReader reader)
    {
        return new GameResult
        {
            ResultId = reader.GetInt32(0),
            UserId = reader.GetInt32(1),
            Username = reader.GetString(2),
            Level = reader.GetInt32(3),
            LevelName = reader.GetString(4),
            Score = reader.GetInt32(5),
            CorrectCount = reader.GetInt32(6),
            WrongCount = reader.GetInt32(7),
            AverageReactionMs = reader.GetDouble(8),
            PlayedSeconds = reader.GetInt32(9),
            PlayedAt = DateTime.Parse(reader.GetString(10), null, System.Globalization.DateTimeStyles.RoundtripKind).ToLocalTime(),
            InkReactionMs = reader.GetDouble(11),
            WordReactionMs = reader.GetDouble(12)
        };
    }
}
