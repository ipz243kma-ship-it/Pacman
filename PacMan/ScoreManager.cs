using System;
using System.Data.SQLite;
using System.IO;

public class ScoreManager
{
    private const string DatabaseFile = "records.db";
    private const string ConnectionString = "Data Source=" + DatabaseFile;

    public ScoreManager()
    {
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        if (!File.Exists(DatabaseFile))
        {
            SQLiteConnection.CreateFile(DatabaseFile);
        }

        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Records (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Score INTEGER
                );";

            using (var command = new SQLiteCommand(createTableQuery, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }

    public int GetHighScore()
    {
        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string query = "SELECT MAX(Score) FROM Records";
            using (var command = new SQLiteCommand(query, connection))
            {
                object result = command.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }
    }

    public void SaveScore(int score)
    {
        using (var connection = new SQLiteConnection(ConnectionString))
        {
            connection.Open();
            string query = "INSERT INTO Records (Score) VALUES (@score)";
            using (var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@score", score);
                command.ExecuteNonQuery();
            }
        }
    }
}
