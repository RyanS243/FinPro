using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace FootballTransferApp
{
    public partial class TeamOverviewForm : Form
    {
         string connectionString = ConfigurationManager.ConnectionStrings["Database"].ConnectionString;

        private List<Player> myPlayers = new List<Player>();
        private const string buyingClub = "Kingston FC";
        private const string saveFile = "savegame.xml";

        public TeamOverviewForm(bool isNewGame)
        {
            InitializeComponent();
            InitializeForm();

            if (isNewGame)
            {
                ResetLeagueTable();
                ResetGoalscorers();
                ResetAssisters();
                ResetGameState();      // Reset game state for new game
                LoadPlayers();
            }
            else
            {
                LoadGame();           // Load saved game state
            }

            DisplayBackstory();
        }

        private void InitializeForm()
        {
            this.Text = "Team Overview";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Save Game button
            Button saveButton = new Button();
            saveButton.Text = "Save Game";
            saveButton.Size = new Size(200, 40);
            saveButton.Location = new Point((this.ClientSize.Width - saveButton.Width) / 2, 450);
            saveButton.Click += SaveButton_Click;
            this.Controls.Add(saveButton);

            // Continue button
            Button continueButton = new Button();
            continueButton.Text = "Continue to Transfers";
            continueButton.Size = new Size(200, 40);
            continueButton.Location = new Point((this.ClientSize.Width - continueButton.Width) / 2, 500);
            continueButton.Click += ContinueButton_Click;
            this.Controls.Add(continueButton);
        }

        // --- Reset Game State for new game ---
        private void ResetGameState()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Clear fixtures for new game
                    string clearFixtures = "DELETE FROM Fixtures";
                    string clearReverseFixtures = "DELETE FROM ReverseFixtures";

                    using (SqlCommand cmd1 = new SqlCommand(clearFixtures, conn))
                    using (SqlCommand cmd2 = new SqlCommand(clearReverseFixtures, conn))
                    {
                        cmd1.ExecuteNonQuery();
                        cmd2.ExecuteNonQuery();
                    }

                    // Reset game state in database
                    string clearQuery = "DELETE FROM GameSettings";
                    using (SqlCommand cmd = new SqlCommand(clearQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Mark as new game
                    SaveGameSetting("IsNewGame", "true", conn);
                    SaveGameSetting("CurrentMatchday", "1", conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting game state: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveGameSetting(string key, string value, SqlConnection conn)
        {
            string checkQuery = "SELECT COUNT(*) FROM GameSettings WHERE SettingKey = @Key";
            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@Key", key);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    // Update existing
                    string updateQuery = "UPDATE GameSettings SET Value = @Value WHERE SettingKey = @Key";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@Key", key);
                        updateCmd.Parameters.AddWithValue("@Value", value);
                        updateCmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Insert new
                    string insertQuery = "INSERT INTO GameSettings (SettingKey, Value) VALUES (@Key, @Value)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Key", key);
                        insertCmd.Parameters.AddWithValue("@Value", value);
                        insertCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // --- NEW: Reset League Table for new game ---
        private void ResetLeagueTable()
        {
            string sql = @"
                UPDATE LeagueTable
                SET MatchesPlayed = 0,
                    Wins = 0,
                    Draws = 0,
                    Losses = 0,
                    GoalsFor = 0,
                    GoalsAgainst = 0,
                    Points = 0;
            ";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting league table: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetGoalscorers()
        {
            string sql = "DELETE FROM Goalscorers";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting goalscorers: " + ex.Message);
            }
        }

        private void ResetAssisters()
        {
            string sql = "DELETE FROM Assisters";

            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting assisters: " + ex.Message);
            }
        }

        private void LoadPlayers()
        {
            myPlayers.Clear();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT p.PlayerName, p.PlayerAge, p.PlayerRating, pv.MarketValue, po.PlayerPosition
                    FROM Player p
                    JOIN Teams t ON p.PlayerName = t.PlayerName
                    JOIN PlayerValue pv ON p.PlayerName = pv.PlayerName
                    JOIN Position po ON p.PlayerName = po.PlayerName
                    WHERE t.TeamName = @TeamName
                    ORDER BY p.PlayerRating DESC";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@TeamName", buyingClub);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Player player = new Player()
                            {
                                Name = reader["PlayerName"].ToString(),
                                Age = Convert.ToInt32(reader["PlayerAge"]),
                                Rating = Convert.ToInt32(reader["PlayerRating"]),
                                MarketValue = Convert.ToInt32(reader["MarketValue"]),
                                Position = reader["PlayerPosition"].ToString(),
                            };
                            myPlayers.Add(player);
                        }
                    }
                }
            }
        }

        private void DisplayBackstory()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label)
                    ctrl.Dispose();
            }

            Label backstoryLabel = new Label();
            backstoryLabel.Text =
                "Welcome to Kingston FC! You are inheriting the next footballing powerhouse. " +
                "However, other teams are on their way up and will overtake you. " +
                "Sign the right players, Make the perfect team. Keep Kingston FC on top.";
            backstoryLabel.Size = new Size(760, 80);
            backstoryLabel.Location = new Point(20, 20);
            backstoryLabel.Font = new Font("Arial", 12, FontStyle.Italic);
            backstoryLabel.ForeColor = Color.DarkBlue;
            backstoryLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(backstoryLabel);

            int yOffset = 120;
            foreach (var player in myPlayers)
            {
                Label playerLabel = new Label();
                playerLabel.Text = $"{player.Name} | Age: {player.Age} | Rating: {player.Rating} | Value: €{player.MarketValue:N0} | Position: {player.Position}";
                playerLabel.Location = new Point(50, yOffset);
                playerLabel.Size = new Size(700, 25);
                playerLabel.Font = new Font("Arial", 9);
                this.Controls.Add(playerLabel);
                yOffset += 30;
            }
        }

        private void ContinueButton_Click(object sender, EventArgs e)
        {
            MainForm transferForm = new MainForm();
            transferForm.Show();
            this.Hide();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            SaveGame();
            MessageBox.Show("Game saved successfully!", "Save Game", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveGame()
        {
            // First save to XML file
            var gameData = new GameData
            {
                TeamName = buyingClub,
                Players = myPlayers
            };

            XmlSerializer serializer = new XmlSerializer(typeof(GameData));
            using (FileStream fs = new FileStream(saveFile, FileMode.Create))
            {
                serializer.Serialize(fs, gameData);
            }

            // Also save current matchday state to database
            SaveGameStateToDatabase();
        }

        private void SaveGameStateToDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load current matchday from database to preserve it
                    int currentMatchday = GetCurrentMatchdayFromDatabase();

                    // Update game settings to mark as not new game
                    SaveGameSetting("IsNewGame", "false", conn);
                    SaveGameSetting("CurrentMatchday", currentMatchday.ToString(), conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving game state to database: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int GetCurrentMatchdayFromDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Try to get saved matchday
                    string query = "SELECT Value FROM GameSettings WHERE SettingKey = 'CurrentMatchday'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }
                    }

                    // If no saved matchday, calculate from fixtures
                    query = @"
                        SELECT MAX(Matchday) as CurrentMatchday 
                        FROM (
                            SELECT Matchday, COUNT(*) as TotalMatches,
                            SUM(CASE WHEN Result IS NOT NULL AND Result != 'TBD' THEN 1 ELSE 0 END) as PlayedMatches
                            FROM (
                                SELECT Matchday, Result FROM Fixtures
                                UNION ALL
                                SELECT Matchday, Result FROM ReverseFixtures
                            ) as AllMatches
                            GROUP BY Matchday
                            HAVING COUNT(*) = SUM(CASE WHEN Result IS NOT NULL AND Result != 'TBD' THEN 1 ELSE 0 END)
                        ) as CompletedMatchdays";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            int lastCompleted = Convert.ToInt32(result);
                            // Return next matchday, but don't exceed 26
                            return Math.Min(lastCompleted + 1, 26);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting current matchday: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return 1; // Default to matchday 1
        }

        private void LoadGame()
        {
            if (!File.Exists(saveFile))
            {
                MessageBox.Show("No saved game found. Starting a new game.", "Load Game");
                LoadPlayers();
                return;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(GameData));
                using (FileStream fs = new FileStream(saveFile, FileMode.Open))
                {
                    GameData gameData = (GameData)serializer.Deserialize(fs);
                    myPlayers = gameData.Players ?? new List<Player>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading game: {ex.Message}. Starting a new game.", "Load Game Error");
                LoadPlayers();
            }
        }

        public class Player
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public int Rating { get; set; }
            public int MarketValue { get; set; }
            public string Position { get; set; }
        }

        public class GameData
        {
            public string TeamName { get; set; }
            public List<Player> Players { get; set; }
        }
    }
}