using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Threading;

namespace Finpro
{
    public partial class MatchSimulation : Form
    {
        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\Ryan\Documents\Visual Studio 2022\My Projects\Finpro\Database.mdf"";Integrated Security=True;Connect Timeout=30;";

        private int currentMatchWeek;
        private int currentFixtureId;
        private string currentSeasonHalf;
        private Label matchWeekLabel;
        private Label matchLabel;
        private Button simButton;
        private Button backButton;
        private TextBox resultTextBox;
        private Match currentMatch;
        private Random rnd = new Random();
        private FixtureListForm parentForm;

        public MatchSimulation(string homeTeam, string awayTeam, int matchWeek, int fixtureId, string seasonHalf, FixtureListForm parent)
        {
            InitializeComponent();
            this.Text = "Match Simulation";
            this.Size = new Size(700, 600);
            this.parentForm = parent;

            currentMatchWeek = matchWeek;
            currentFixtureId = fixtureId;
            currentSeasonHalf = seasonHalf;

            currentMatch = new Match()
            {
                HomeTeam = homeTeam,
                AwayTeam = awayTeam,
                Matchweek = matchWeek,
                FixtureID = fixtureId,
                SeasonHalf = seasonHalf
            };

            InitializeCustomComponents();
            UpdateMatchDisplay();

            // Ensure tables exist before simulation
            CreateAssistersTableIfNotExists();
            CreateGoalscorersTableIfNotExists();
        }

        private void InitializeCustomComponents()
        {
            matchWeekLabel = new Label()
            {
                Text = $"Matchweek: {currentMatchWeek}",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            this.Controls.Add(matchWeekLabel);

            matchLabel = new Label()
            {
                Text = $"Match: {currentMatch.HomeTeam} vs {currentMatch.AwayTeam}",
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Regular)
            };
            this.Controls.Add(matchLabel);

            simButton = new Button()
            {
                Text = "Simulate This Match",
                Location = new Point(20, 100),
                Size = new Size(150, 30)
            };
            simButton.Click += SimButton_Click;
            this.Controls.Add(simButton);

            Button simAllButton = new Button()
            {
                Text = "Simulate Full Matchweek",
                Location = new Point(180, 100),
                Size = new Size(150, 30)
            };
            simAllButton.Click += SimAllButton_Click;
            this.Controls.Add(simAllButton);

            backButton = new Button()
            {
                Text = "Back to Fixtures",
                Location = new Point(340, 100),
                Size = new Size(120, 30)
            };
            backButton.Click += BackButton_Click;
            this.Controls.Add(backButton);

            resultTextBox = new TextBox()
            {
                Location = new Point(20, 150),
                Size = new Size(650, 400),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9, FontStyle.Regular)
            };
            this.Controls.Add(resultTextBox);
        }

        private void CreateAssistersTableIfNotExists()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Assisters' AND xtype='U')
                        CREATE TABLE Assisters (
                            AssistID INT IDENTITY(1,1) PRIMARY KEY,
                            FixtureID INT,
                            TeamName NVARCHAR(100),
                            PlayerName NVARCHAR(100),
                            Assists INT,
                            Matchday INT
                        )";
                    using (SqlCommand cmd = new SqlCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating Assisters table: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateGoalscorersTableIfNotExists()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Goalscorers' AND xtype='U')
                        CREATE TABLE Goalscorers (
                            GoalID INT IDENTITY(1,1) PRIMARY KEY,
                            FixtureID INT,
                            TeamName NVARCHAR(100),
                            PlayerName NVARCHAR(100),
                            Goals INT,
                            Matchday INT
                        )";
                    using (SqlCommand cmd = new SqlCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating Goalscorers table: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateMatchDisplay()
        {
            matchWeekLabel.Text = $"Matchweek: {currentMatchWeek}";
            matchLabel.Text = $"Match: {currentMatch.HomeTeam} vs {currentMatch.AwayTeam}";
        }

        private void SimButton_Click(object sender, EventArgs e)
        {
            try
            {
                simButton.Enabled = false;
                resultTextBox.Clear();
                resultTextBox.AppendText($"Simulating {currentMatch.HomeTeam} vs {currentMatch.AwayTeam}...\r\n");
                resultTextBox.AppendText("==========================================\r\n\r\n");

                // Convert Match to Fixture for simulation
                Fixture currentFixture = new Fixture()
                {
                    FixtureID = currentMatch.FixtureID,
                    HomeTeam = currentMatch.HomeTeam,
                    AwayTeam = currentMatch.AwayTeam,
                    Result = "Not Played"
                };

                // Simulate only this specific match
                bool isKingstonMatch = (currentMatch.HomeTeam == "Kingston FC" || currentMatch.AwayTeam == "Kingston FC");
                SimulateSingleMatch(currentFixture, isKingstonMatch);

                resultTextBox.AppendText("==========================================\r\n");
                resultTextBox.AppendText("Match simulation completed!\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error simulating match: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                simButton.Enabled = true;
            }
        }

        private void SimAllButton_Click(object sender, EventArgs e)
        {
            try
            {
                simButton.Enabled = false;
                resultTextBox.Clear();
                resultTextBox.AppendText($"Simulating ALL matches in Matchweek {currentMatchWeek}...\r\n");
                resultTextBox.AppendText("==========================================\r\n\r\n");

                // Get all fixtures for this matchweek
                List<Fixture> matchweekFixtures = GetMatchweekFixtures(currentMatchWeek);

                // Simulate all matches in the matchweek
                foreach (var fixture in matchweekFixtures)
                {
                    if (fixture.Result == "Not Played" || fixture.Result == "TBD")
                    {
                        bool isKingstonMatch = (fixture.HomeTeam == "Kingston FC" || fixture.AwayTeam == "Kingston FC");
                        SimulateSingleMatch(fixture, isKingstonMatch);
                        resultTextBox.AppendText("\r\n");
                    }
                }

                resultTextBox.AppendText("==========================================\r\n");
                resultTextBox.AppendText($"All Matchweek {currentMatchWeek} matches completed!\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error simulating matches: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                simButton.Enabled = true;
            }
        }

        private List<Fixture> GetMatchweekFixtures(int matchweek)
        {
            List<Fixture> fixtures = new List<Fixture>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT FixtureID, HomeTeam, AwayTeam, Result 
                    FROM Fixtures 
                    WHERE Matchday = @MatchWeek
                    
                    UNION ALL
                    
                    SELECT FixtureID, HomeTeam, AwayTeam, Result 
                    FROM ReverseFixtures 
                    WHERE Matchday = @MatchWeek
                    
                    ORDER BY FixtureID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MatchWeek", matchweek);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fixtures.Add(new Fixture()
                            {
                                FixtureID = Convert.ToInt32(reader["FixtureID"]),
                                HomeTeam = reader["HomeTeam"].ToString(),
                                AwayTeam = reader["AwayTeam"].ToString(),
                                Result = reader["Result"] != DBNull.Value ? reader["Result"].ToString() : "Not Played"
                            });
                        }
                    }
                }
            }

            return fixtures;
        }

        private void SimulateSingleMatch(Fixture fixture, bool showDetailedEvents)
        {
            if (showDetailedEvents)
            {
                resultTextBox.AppendText($"{fixture.HomeTeam} vs {fixture.AwayTeam}\r\n");
                Application.DoEvents();
                Thread.Sleep(100);
            }

            int homeRating = GetAverageRating(fixture.HomeTeam);
            int awayRating = GetAverageRating(fixture.AwayTeam);

            // Simulate match with goalscorer and assister tracking
            MatchResult matchResult = SimulateMatchWithEvents(fixture.HomeTeam, fixture.AwayTeam, homeRating, awayRating, showDetailedEvents);

            if (showDetailedEvents)
            {
                resultTextBox.AppendText($"  FINAL: {fixture.HomeTeam} {matchResult.HomeGoals} - {matchResult.AwayGoals} {fixture.AwayTeam}\r\n");
            }
            else
            {
                resultTextBox.AppendText($"{fixture.HomeTeam} {matchResult.HomeGoals} - {matchResult.AwayGoals} {fixture.AwayTeam}\r\n");
            }

            // Save result, goalscorers, and assisters
            SaveMatchResult(fixture.FixtureID, matchResult.HomeGoals, matchResult.AwayGoals, fixture.HomeTeam);
            SaveGoalscorers(fixture.FixtureID, fixture.HomeTeam, fixture.AwayTeam, matchResult.HomeGoalscorers, matchResult.AwayGoalscorers);
            SaveAssisters(fixture.FixtureID, fixture.HomeTeam, fixture.AwayTeam, matchResult.HomeAssisters, matchResult.AwayAssisters);
            UpdateLeagueTable(fixture.HomeTeam, fixture.AwayTeam, matchResult.HomeGoals, matchResult.AwayGoals);
            UpdatePlayerValues(currentMatchWeek);
        }

        private MatchResult SimulateMatchWithEvents(string homeTeam, string awayTeam, int homeRating, int awayRating, bool showEvents)
        {
            List<string> homeGoalscorers = new List<string>();
            List<string> awayGoalscorers = new List<string>();
            List<string> homeAssisters = new List<string>();
            List<string> awayAssisters = new List<string>();
            int homeGoals = 0;
            int awayGoals = 0;

            if (showEvents)
            {
                resultTextBox.AppendText($"{homeTeam} Avg Rating: {homeRating}\r\n");
                resultTextBox.AppendText($"{awayTeam} Avg Rating: {awayRating}\r\n");
                resultTextBox.AppendText("--------------------\r\n");
            }

            // Simulate 90 minutes
            for (int minute = 1; minute <= 90; minute++)
            {
                // Home team chance
                if (rnd.NextDouble() < homeRating / 4000.0)
                {
                    if (rnd.NextDouble() < 0.6) // 60% chance to score
                    {
                        homeGoals++;
                        string scorer = GetRandomPlayer(homeTeam, true);
                        homeGoalscorers.Add(scorer);

                        string assister = GetRandomPlayer(homeTeam, false);
                        homeAssisters.Add(assister);

                        if (showEvents)
                        {
                            resultTextBox.AppendText($"{minute}' - GOAL! {homeTeam} - {scorer} scores! (Assist: {assister}) {homeGoals}-{awayGoals}\r\n");
                            Application.DoEvents();
                            Thread.Sleep(100);
                        }
                    }
                    else if (showEvents)
                    {
                        resultTextBox.AppendText($"{minute}' - Chance for {homeTeam} (missed)\r\n");
                        Application.DoEvents();
                        Thread.Sleep(50);
                    }
                }

                // Away team chance
                if (rnd.NextDouble() < awayRating / 4000.0)
                {
                    if (rnd.NextDouble() < 0.6) // 60% chance to score
                    {
                        awayGoals++;
                        string scorer = GetRandomPlayer(awayTeam, true);
                        awayGoalscorers.Add(scorer);

                        string assister = GetRandomPlayer(awayTeam, false);
                        awayAssisters.Add(assister);

                        if (showEvents)
                        {
                            resultTextBox.AppendText($"{minute}' - GOAL! {awayTeam} - {scorer} scores! (Assist: {assister}) {homeGoals}-{awayGoals}\r\n");
                            Application.DoEvents();
                            Thread.Sleep(100);
                        }
                    }
                    else if (showEvents)
                    {
                        resultTextBox.AppendText($"{minute}' - Chance for {awayTeam} (missed)\r\n");
                        Application.DoEvents();
                        Thread.Sleep(50);
                    }
                }

                // Random events (cards, substitutions)
                if (minute % 25 == 0 && rnd.NextDouble() < 0.3 && showEvents)
                {
                    string team = rnd.NextDouble() < 0.5 ? homeTeam : awayTeam;
                    if (rnd.NextDouble() < 0.5)
                    {
                        resultTextBox.AppendText($"{minute}' - Yellow card for {team}\r\n");
                    }
                    else
                    {
                        resultTextBox.AppendText($"{minute}' - Substitution for {team}\r\n");
                    }
                    Application.DoEvents();
                    Thread.Sleep(50);
                }
            }

            if (showEvents)
            {
                resultTextBox.AppendText("--------------------\r\n");

                // Show goalscorers summary
                if (homeGoalscorers.Count > 0)
                {
                    var homeScorersGrouped = homeGoalscorers.GroupBy(x => x).Select(g => $"{g.Key} ({g.Count()})");
                    resultTextBox.AppendText($"{homeTeam} goalscorers: {string.Join(", ", homeScorersGrouped)}\r\n");
                }
                if (awayGoalscorers.Count > 0)
                {
                    var awayScorersGrouped = awayGoalscorers.GroupBy(x => x).Select(g => $"{g.Key} ({g.Count()})");
                    resultTextBox.AppendText($"{awayTeam} goalscorers: {string.Join(", ", awayScorersGrouped)}\r\n");
                }

                // Show assisters summary
                if (homeAssisters.Count > 0)
                {
                    var homeAssistersGrouped = homeAssisters.GroupBy(x => x).Select(g => $"{g.Key} ({g.Count()})");
                    resultTextBox.AppendText($"{homeTeam} assisters: {string.Join(", ", homeAssistersGrouped)}\r\n");
                }
                if (awayAssisters.Count > 0)
                {
                    var awayAssistersGrouped = awayAssisters.GroupBy(x => x).Select(g => $"{g.Key} ({g.Count()})");
                    resultTextBox.AppendText($"{awayTeam} assisters: {string.Join(", ", awayAssistersGrouped)}\r\n");
                }
            }

            return new MatchResult
            {
                HomeGoals = homeGoals,
                AwayGoals = awayGoals,
                HomeGoalscorers = homeGoalscorers,
                AwayGoalscorers = awayGoalscorers,
                HomeAssisters = homeAssisters,
                AwayAssisters = awayAssisters
            };
        }

        private string GetRandomPlayer(string teamName, bool preferAttackers)
        {
            List<Player> players = new List<Player>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT p.PlayerName, p.PlayerRating, pos.PlayerPosition
                                 FROM Player p
                                 JOIN Teams t ON p.PlayerName = t.PlayerName
                                 LEFT JOIN Position pos ON p.PlayerName = pos.PlayerName
                                 WHERE t.TeamName = @Team";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Team", teamName);

                    // FIXED: Use DataTable instead of DataReader
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        string name = row["PlayerName"].ToString();
                        string position = row["PlayerPosition"] != DBNull.Value ? row["PlayerPosition"].ToString() : "UNK";
                        int rating = Convert.ToInt32(row["PlayerRating"]);
                        players.Add(new Player { Name = name, Position = position, Rating = rating });
                    }
                }
            }

            if (players.Count == 0) return "Unknown Player";

            // Weight selection based on preference
            if (preferAttackers)
            {
                var attackers = players.Where(p => IsAttackingPosition(p.Position)).ToList();
                if (attackers.Count > 0)
                {
                    return WeightedRandomSelection(attackers);
                }
            }
            else
            {
                // For assists, prefer midfielders and attackers
                var creators = players.Where(p => IsCreativePosition(p.Position)).ToList();
                if (creators.Count > 0)
                {
                    return WeightedRandomSelection(creators);
                }
            }

            return WeightedRandomSelection(players);
        }

        private string WeightedRandomSelection(List<Player> players)
        {
            int totalWeight = players.Sum(p => p.Rating);
            int randomValue = rnd.Next(totalWeight);
            int currentWeight = 0;

            foreach (var player in players)
            {
                currentWeight += player.Rating;
                if (randomValue < currentWeight)
                    return player.Name;
            }

            return players.Last().Name;
        }

        private bool IsAttackingPosition(string position)
        {
            if (string.IsNullOrEmpty(position)) return false;
            string pos = position.ToUpper();
            return pos == "ST" || pos == "RW" || pos == "LW" || pos == "CAM" || pos == "FW" || pos == "CF";
        }

        private bool IsCreativePosition(string position)
        {
            if (string.IsNullOrEmpty(position)) return false;
            string pos = position.ToUpper();
            return pos == "CAM" || pos == "CM" || pos == "RW" || pos == "LW" || pos == "AM" || pos == "LM" || pos == "RM";
        }

        private int GetAverageRating(string teamName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT AVG(CAST(PlayerRating AS FLOAT)) 
                                 FROM Player p
                                 JOIN Teams t ON p.PlayerName = t.PlayerName
                                 WHERE t.TeamName = @Team";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Team", teamName);
                    object result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToInt32(result) : 75;
                }
            }
        }

        private void SaveMatchResult(int fixtureId, int homeGoals, int awayGoals, string homeTeam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Determine which table to update based on season half
                string tableName = currentSeasonHalf == "FirstHalf" ? "Fixtures" : "ReverseFixtures";
                string query = $@"UPDATE {tableName} SET Result = @Result 
                                 WHERE FixtureID = @FixtureID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Result", $"{homeGoals}-{awayGoals}");
                    cmd.Parameters.AddWithValue("@FixtureID", fixtureId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void SaveGoalscorers(int fixtureId, string homeTeam, string awayTeam, List<string> homeGoalscorers, List<string> awayGoalscorers)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Save home team goalscorers
                    var homeGrouped = homeGoalscorers.GroupBy(x => x).Select(g => new { Player = g.Key, Goals = g.Count() });
                    foreach (var scorer in homeGrouped)
                    {
                        string insertQuery = @"INSERT INTO Goalscorers (FixtureID, TeamName, PlayerName, Goals, Matchday) 
                                               VALUES (@FixtureID, @TeamName, @PlayerName, @Goals, @Matchday)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@FixtureID", fixtureId);
                            cmd.Parameters.AddWithValue("@TeamName", homeTeam);
                            cmd.Parameters.AddWithValue("@PlayerName", scorer.Player);
                            cmd.Parameters.AddWithValue("@Goals", scorer.Goals);
                            cmd.Parameters.AddWithValue("@Matchday", currentMatchWeek);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Save away team goalscorers
                    var awayGrouped = awayGoalscorers.GroupBy(x => x).Select(g => new { Player = g.Key, Goals = g.Count() });
                    foreach (var scorer in awayGrouped)
                    {
                        string insertQuery = @"INSERT INTO Goalscorers (FixtureID, TeamName, PlayerName, Goals, Matchday) 
                                               VALUES (@FixtureID, @TeamName, @PlayerName, @Goals, @Matchday)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@FixtureID", fixtureId);
                            cmd.Parameters.AddWithValue("@TeamName", awayTeam);
                            cmd.Parameters.AddWithValue("@PlayerName", scorer.Player);
                            cmd.Parameters.AddWithValue("@Goals", scorer.Goals);
                            cmd.Parameters.AddWithValue("@Matchday", currentMatchWeek);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving goalscorers: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAssisters(int fixtureId, string homeTeam, string awayTeam, List<string> homeAssisters, List<string> awayAssisters)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Save home team assisters
                    var homeGrouped = homeAssisters.GroupBy(x => x).Select(g => new { Player = g.Key, Assists = g.Count() });
                    foreach (var assister in homeGrouped)
                    {
                        string insertQuery = @"INSERT INTO Assisters (FixtureID, TeamName, PlayerName, Assists, Matchday) 
                                               VALUES (@FixtureID, @TeamName, @PlayerName, @Assists, @Matchday)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@FixtureID", fixtureId);
                            cmd.Parameters.AddWithValue("@TeamName", homeTeam);
                            cmd.Parameters.AddWithValue("@PlayerName", assister.Player);
                            cmd.Parameters.AddWithValue("@Assists", assister.Assists);
                            cmd.Parameters.AddWithValue("@Matchday", currentMatchWeek);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Save away team assisters
                    var awayGrouped = awayAssisters.GroupBy(x => x).Select(g => new { Player = g.Key, Assists = g.Count() });
                    foreach (var assister in awayGrouped)
                    {
                        string insertQuery = @"INSERT INTO Assisters (FixtureID, TeamName, PlayerName, Assists, Matchday) 
                                               VALUES (@FixtureID, @TeamName, @PlayerName, @Assists, @Matchday)";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@FixtureID", fixtureId);
                            cmd.Parameters.AddWithValue("@TeamName", awayTeam);
                            cmd.Parameters.AddWithValue("@PlayerName", assister.Player);
                            cmd.Parameters.AddWithValue("@Assists", assister.Assists);
                            cmd.Parameters.AddWithValue("@Matchday", currentMatchWeek);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving assisters: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePlayerValues(int matchday)
        {
            try
            {
                // Use separate connections to avoid DataReader conflicts
                UpdatePlayerValuesFromGoals();
                UpdatePlayerValuesFromAssists();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating player values: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePlayerValuesFromGoals()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        WITH TeamTopScorers AS (
                            SELECT 
                                TeamName,
                                PlayerName,
                                SUM(Goals) as TotalGoals,
                                ROW_NUMBER() OVER (PARTITION BY TeamName ORDER BY SUM(Goals) DESC) as TeamRank
                            FROM Goalscorers 
                            GROUP BY TeamName, PlayerName
                        ),
                        PlayerGoals AS (
                            SELECT 
                                PlayerName,
                                TeamName,
                                SUM(Goals) as TotalGoals
                            FROM Goalscorers 
                            GROUP BY PlayerName, TeamName
                        ),
                        CurrentValues AS (
                            SELECT PlayerName, MarketValue 
                            FROM PlayerValue
                        )
                        
                        SELECT 
                            pg.PlayerName,
                            pg.TeamName,
                            pg.TotalGoals,
                            ts.TeamRank,
                            cv.MarketValue as CurrentValue
                        FROM PlayerGoals pg
                        LEFT JOIN TeamTopScorers ts ON pg.PlayerName = ts.PlayerName AND pg.TeamName = ts.TeamName
                        LEFT JOIN CurrentValues cv ON pg.PlayerName = cv.PlayerName
                        WHERE pg.TotalGoals >= 3 OR ts.TeamRank = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // FIXED: Use DataTable instead of DataReader
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        foreach (DataRow row in dt.Rows)
                        {
                            string playerName = row["PlayerName"].ToString();
                            int totalGoals = Convert.ToInt32(row["TotalGoals"]);
                            int? teamRank = row["TeamRank"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["TeamRank"]);
                            int currentValue = Convert.ToInt32(row["CurrentValue"]);

                            int newValue = CalculateNewPlayerValueFromGoals(currentValue, totalGoals, teamRank);
                            if (newValue > currentValue)
                            {
                                UpdatePlayerValueInDatabase(playerName, newValue);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating player values from goals: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePlayerValuesFromAssists()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        WITH TeamTopAssisters AS (
                            SELECT 
                                TeamName,
                                PlayerName,
                                SUM(Assists) as TotalAssists,
                                ROW_NUMBER() OVER (PARTITION BY TeamName ORDER BY SUM(Assists) DESC) as TeamRank
                            FROM Assisters 
                            GROUP BY TeamName, PlayerName
                        ),
                        PlayerAssists AS (
                            SELECT 
                                PlayerName,
                                TeamName,
                                SUM(Assists) as TotalAssists
                            FROM Assisters 
                            GROUP BY PlayerName, TeamName
                        ),
                        CurrentValues AS (
                            SELECT PlayerName, MarketValue 
                            FROM PlayerValue
                        )
                        
                        SELECT 
                            pa.PlayerName,
                            pa.TeamName,
                            pa.TotalAssists,
                            ta.TeamRank,
                            cv.MarketValue as CurrentValue
                        FROM PlayerAssists pa
                        LEFT JOIN TeamTopAssisters ta ON pa.PlayerName = ta.PlayerName AND pa.TeamName = ta.TeamName
                        LEFT JOIN CurrentValues cv ON pa.PlayerName = cv.PlayerName
                        WHERE pa.TotalAssists >= 3 OR ta.TeamRank = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // FIXED: Use DataTable instead of DataReader
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        foreach (DataRow row in dt.Rows)
                        {
                            string playerName = row["PlayerName"].ToString();
                            int totalAssists = Convert.ToInt32(row["TotalAssists"]);
                            int? teamRank = row["TeamRank"] == DBNull.Value ? null : (int?)Convert.ToInt32(row["TeamRank"]);
                            int currentValue = Convert.ToInt32(row["CurrentValue"]);

                            int newValue = CalculateNewPlayerValueFromAssists(currentValue, totalAssists, teamRank);
                            if (newValue > currentValue)
                            {
                                UpdatePlayerValueInDatabase(playerName, newValue);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating player values from assists: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int CalculateNewPlayerValueFromGoals(int currentValue, int totalGoals, int? teamRank)
        {
            decimal increasePercentage = 0m;

            // Base increase for scoring more than 3 goals
            if (totalGoals >= 3)
            {
                increasePercentage += 0.10m; // 10% base increase

                // Additional increases for more goals
                if (totalGoals >= 5) increasePercentage += 0.02m;
                if (totalGoals >= 10) increasePercentage += 0.04m;
                if (totalGoals >= 15) increasePercentage += 0.06m;
            }

            // Additional increase for being team's top scorer
            if (teamRank == 1)
            {
                increasePercentage += 0.10m; // 10% for being top scorer
            }

            // Calculate new value (capped at 200% increase maximum)
            int newValue = (int)(currentValue * (1 + Math.Min(increasePercentage, 1.0m)));
            return newValue;
        }

        private int CalculateNewPlayerValueFromAssists(int currentValue, int totalAssists, int? teamRank)
        {
            decimal increasePercentage = 0m;

            // Base increase for assists
            if (totalAssists >= 3)
            {
                increasePercentage += 0.05m;

                if (totalAssists >= 5) increasePercentage += 0.03m;
                if (totalAssists >= 7) increasePercentage += 0.05m;
                if (totalAssists >= 12) increasePercentage += 0.1m;
            }

            // Additional increase for being team's top assister
            if (teamRank == 1)
            {
                increasePercentage += 0.08m; // 8% for being top assister
            }

            // Calculate new value (capped at 200% increase maximum)
            int newValue = (int)(currentValue * (1 + Math.Min(increasePercentage, 1.0m)));
            return newValue;
        }

        private void UpdatePlayerValueInDatabase(string playerName, int newValue)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string updateQuery = @"UPDATE PlayerValue 
                                          SET MarketValue = @NewValue 
                                          WHERE PlayerName = @PlayerName";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewValue", newValue);
                        cmd.Parameters.AddWithValue("@PlayerName", playerName);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating player value for {playerName}: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateLeagueTable(string homeTeam, string awayTeam, int homeGoals, int awayGoals)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Update home team
                    UpdateTeamStats(conn, homeTeam, homeGoals, awayGoals,
                        homeGoals > awayGoals ? "win" : homeGoals == awayGoals ? "draw" : "loss");

                    // Update away team
                    UpdateTeamStats(conn, awayTeam, awayGoals, homeGoals,
                        awayGoals > homeGoals ? "win" : awayGoals == homeGoals ? "draw" : "loss");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating league table: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTeamStats(SqlConnection conn, string teamName, int goalsFor, int goalsAgainst, string result)
        {
            try
            {
                // Check if team exists in league table
                string checkQuery = "SELECT COUNT(*) FROM LeagueTable WHERE TeamName = @TeamName";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@TeamName", teamName);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        // Insert new team
                        string insertQuery = @"INSERT INTO LeagueTable 
                            (TeamName, MatchesPlayed, Wins, Draws, Losses, GoalsFor, GoalsAgainst, Points)
                            VALUES (@TeamName, 0, 0, 0, 0, 0, 0, 0)";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@TeamName", teamName);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }

                // Update team stats
                string updateQuery = @"UPDATE LeagueTable SET
                    MatchesPlayed = MatchesPlayed + 1,
                    Wins = Wins + CASE WHEN @Result = 'win' THEN 1 ELSE 0 END,
                    Draws = Draws + CASE WHEN @Result = 'draw' THEN 1 ELSE 0 END,
                    Losses = Losses + CASE WHEN @Result = 'loss' THEN 1 ELSE 0 END,
                    GoalsFor = GoalsFor + @GoalsFor,
                    GoalsAgainst = GoalsAgainst + @GoalsAgainst,
                    Points = Points + CASE 
                        WHEN @Result = 'win' THEN 3 
                        WHEN @Result = 'draw' THEN 1 
                        ELSE 0 END
                    WHERE TeamName = @TeamName";

                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@TeamName", teamName);
                    cmd.Parameters.AddWithValue("@Result", result);
                    cmd.Parameters.AddWithValue("@GoalsFor", goalsFor);
                    cmd.Parameters.AddWithValue("@GoalsAgainst", goalsAgainst);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating team stats for {teamName}: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            if (parentForm != null)
            {
                parentForm.RefreshData();
                parentForm.Show();
            }
            this.Close();
        }

        // Inner classes
        private class Match
        {
            public int FixtureID { get; set; }
            public string HomeTeam { get; set; }
            public string AwayTeam { get; set; }
            public int Matchweek { get; set; }
            public string SeasonHalf { get; set; }
        }

        private class Fixture
        {
            public int FixtureID { get; set; }
            public string HomeTeam { get; set; }
            public string AwayTeam { get; set; }
            public string Result { get; set; }
        }

        private class Player
        {
            public string Name { get; set; }
            public string Position { get; set; }
            public int Rating { get; set; }
        }

        private class MatchResult
        {
            public int HomeGoals { get; set; }
            public int AwayGoals { get; set; }
            public List<string> HomeGoalscorers { get; set; } = new List<string>();
            public List<string> AwayGoalscorers { get; set; } = new List<string>();
            public List<string> HomeAssisters { get; set; } = new List<string>();
            public List<string> AwayAssisters { get; set; } = new List<string>();
        }
    }
}