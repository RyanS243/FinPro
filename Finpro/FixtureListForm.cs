using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Finpro
{
    public partial class FixtureListForm : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["Database"].ConnectionString;
        private const string GAME_STATE_KEY = "GameState";
        private const string CURRENT_MATCHDAY_KEY = "CurrentMatchday";
        private const string IS_NEW_GAME_KEY = "IsNewGame";

        private DataGridView fixturesGridView;
        private DataGridView leagueTableGridView;
        private Button simulateWeekButton;
        private Button refreshButton;
        private ComboBox matchdayComboBox;
        private Label titleLabel;
        private Label leagueTableLabel;
        private Label fixturesLabel;
        private Button mainMenuButton;
        private Button leagueTableButton;
        private Button goalscorersButton;
        private Button assistersButton;
        private Button nextMatchdayButton;
        private Button prevMatchdayButton;
        private Label currentMatchdayLabel;
        private int currentMatchday = 1;
        private int totalMatchdays = 26;

        public FixtureListForm()
        {
            InitializeComponent();
            this.Text = "Premier League - Fixtures & Table";
            this.Size = new Size(1000, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            InitializeCustomComponents();

            // Check if it's a new game
            if (IsNewGame())
            {
                // New game - generate fixtures and start at matchday 1
                AutoGenerateFixtures();
                currentMatchday = 1;
                SaveGameState();
            }
            else
            {
                // Load existing game state
                LoadGameState();
            }

            LoadMatchdays();
            LoadCurrentMatchdayFromDatabase(); // Load based on actual played matches
            LoadFixtures(currentMatchday);
            LoadLeagueTable();
        }

        private bool IsNewGame()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check if we have a saved game state
                string query = "SELECT Value FROM GameSettings WHERE SettingKey = @Key";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Key", IS_NEW_GAME_KEY);
                    object result = cmd.ExecuteScalar();

                    // If no setting exists or it's set to true, it's a new game
                    if (result == null || result == DBNull.Value)
                        return true;

                    return Convert.ToBoolean(result);
                }
            }
        }

        private void LoadGameState()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Load current matchday from saved state
                string query = "SELECT Value FROM GameSettings WHERE SettingKey = @Key";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Key", CURRENT_MATCHDAY_KEY);
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        currentMatchday = Convert.ToInt32(result);
                    }
                    else
                    {
                        // Fallback: determine matchday from database state
                        currentMatchday = DetermineCurrentMatchdayFromDatabase();
                    }
                }
            }
        }

        private int DetermineCurrentMatchdayFromDatabase()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Find the last matchday where all matches are played
                string query = @"
                    SELECT MAX(Matchday) as LastCompletedMatchday 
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
                        // Return next matchday, but don't exceed total
                        return Math.Min(lastCompleted + 1, totalMatchdays);
                    }
                }
            }
            return 1; // Default to matchday 1 if no matches played
        }

        private void SaveGameState()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Save current matchday
                SaveGameSetting(CURRENT_MATCHDAY_KEY, currentMatchday.ToString(), conn);

                // Mark that we're no longer in a new game
                SaveGameSetting(IS_NEW_GAME_KEY, "false", conn);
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

        private void InitializeCustomComponents()
        {
            // Title Label
            titleLabel = new Label()
            {
                Text = "Premier League - Kingston FC",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            this.Controls.Add(titleLabel);

            // Main Menu Button
            mainMenuButton = new Button()
            {
                Text = "Main Menu",
                Location = new Point(800, 20),
                Size = new Size(100, 30),
                Font = new Font("Arial", 10, FontStyle.Regular),
                BackColor = Color.LightGray
            };
            mainMenuButton.Click += MainMenuButton_Click;
            this.Controls.Add(mainMenuButton);

            // Current Matchday Label
            currentMatchdayLabel = new Label()
            {
                Text = $"Current Matchday: {currentMatchday}",
                Location = new Point(20, 70),
                AutoSize = true,
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.DarkRed
            };
            this.Controls.Add(currentMatchdayLabel);

            // Matchday Navigation
            prevMatchdayButton = new Button()
            {
                Text = "← Previous",
                Location = new Point(180, 68),
                Size = new Size(90, 25),
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.LightGray,
                Enabled = false
            };
            prevMatchdayButton.Click += PrevMatchdayButton_Click;
            this.Controls.Add(prevMatchdayButton);

            nextMatchdayButton = new Button()
            {
                Text = "Next →",
                Location = new Point(280, 68),
                Size = new Size(90, 25),
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.LightGray,
                Enabled = false
            };
            nextMatchdayButton.Click += NextMatchdayButton_Click;
            this.Controls.Add(nextMatchdayButton);

            // Matchday Selection
            Label matchdayLabel = new Label()
            {
                Text = "View Matchday:",
                Location = new Point(380, 70),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            this.Controls.Add(matchdayLabel);

            matchdayComboBox = new ComboBox()
            {
                Location = new Point(490, 68),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9, FontStyle.Regular)
            };
            matchdayComboBox.SelectedIndexChanged += MatchdayComboBox_SelectedIndexChanged;
            this.Controls.Add(matchdayComboBox);

            // Refresh Button
            refreshButton = new Button()
            {
                Text = "Refresh",
                Location = new Point(620, 68),
                Size = new Size(80, 25),
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.LightBlue
            };
            refreshButton.Click += RefreshButton_Click;
            this.Controls.Add(refreshButton);

            // League Table Button
            leagueTableButton = new Button()
            {
                Text = "View Full Table",
                Location = new Point(710, 68),
                Size = new Size(120, 25),
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.LightGreen
            };
            leagueTableButton.Click += LeagueTableButton_Click;
            this.Controls.Add(leagueTableButton);

            // Goalscorers Button
            goalscorersButton = new Button()
            {
                Text = "Top Goalscorers",
                Location = new Point(20, 110),
                Size = new Size(120, 25),
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.LightGoldenrodYellow
            };
            goalscorersButton.Click += GoalscorersButton_Click;
            this.Controls.Add(goalscorersButton);

            assistersButton = new Button()
            {
                Text = "Top Assisters",
                Location = new Point(150, 110),
                Size = new Size(120, 25),
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.LightGoldenrodYellow
            };
            assistersButton.Click += AssistersButton_Click;
            this.Controls.Add(assistersButton);

            // Simulate Week Button
            simulateWeekButton = new Button()
            {
                Text = "SIMULATE CURRENT MATCHWEEK",
                Location = new Point(280, 110),
                Size = new Size(250, 35),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.Gold,
                ForeColor = Color.DarkRed
            };
            simulateWeekButton.Click += SimulateWeekButton_Click;
            this.Controls.Add(simulateWeekButton);

            // Fixtures Label
            fixturesLabel = new Label()
            {
                Text = $"Matchday {currentMatchday} Fixtures",
                Location = new Point(20, 155),
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold)
            };
            this.Controls.Add(fixturesLabel);

            // Fixtures DataGridView
            fixturesGridView = new DataGridView()
            {
                Location = new Point(20, 185),
                Size = new Size(600, 300),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Arial", 9, FontStyle.Regular)
            };

            // Style the fixtures grid
            fixturesGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            fixturesGridView.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            fixturesGridView.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(fixturesGridView);

            // League Table Label
            leagueTableLabel = new Label()
            {
                Text = "League Table",
                Location = new Point(20, 500),
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold)
            };
            this.Controls.Add(leagueTableLabel);

            // League Table DataGridView
            leagueTableGridView = new DataGridView()
            {
                Location = new Point(20, 530),
                Size = new Size(950, 320),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Arial", 9, FontStyle.Regular)
            };

            // Style the league table grid
            leagueTableGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            leagueTableGridView.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            leagueTableGridView.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(leagueTableGridView);
        }

        private void LoadCurrentMatchday()
        {
            // This method now uses the saved currentMatchday value
            currentMatchdayLabel.Text = $"Current Matchday: {currentMatchday}";
            UpdateNavigationButtons();
        }

        private void LoadCurrentMatchdayFromDatabase()
        {
            // Load based on actual database state, but preserve the user's current matchday
            // unless they've completed matches beyond it
            int databaseMatchday = DetermineCurrentMatchdayFromDatabase();

            // If database suggests a later matchday (because matches were completed),
            // update our current matchday
            if (databaseMatchday > currentMatchday)
            {
                currentMatchday = databaseMatchday;
            }

            currentMatchdayLabel.Text = $"Current Matchday: {currentMatchday}";
            UpdateNavigationButtons();
            SaveGameState(); // Save the updated state
        }

        private void UpdateNavigationButtons()
        {
            prevMatchdayButton.Enabled = (currentMatchday > 1);
            nextMatchdayButton.Enabled = (currentMatchday < totalMatchdays) && IsCurrentMatchdayComplete();

            // Update Simulate Week button
            if (IsCurrentMatchdayComplete())
            {
                simulateWeekButton.Text = $"MATCHDAY {currentMatchday} COMPLETED";
                simulateWeekButton.BackColor = Color.LightGreen;
                simulateWeekButton.Enabled = false;
            }
            else
            {
                simulateWeekButton.Text = $"SIMULATE MATCHDAY {currentMatchday}";
                simulateWeekButton.BackColor = Color.Gold;
                simulateWeekButton.Enabled = true;
            }
        }

        private bool IsCurrentMatchdayComplete()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT COUNT(*) as TotalMatches,
                    SUM(CASE WHEN Result IS NOT NULL AND Result != 'TBD' THEN 1 ELSE 0 END) as PlayedMatches
                    FROM (
                        SELECT Result FROM Fixtures WHERE Matchday = @Matchday
                        UNION ALL
                        SELECT Result FROM ReverseFixtures WHERE Matchday = @Matchday
                    ) as MatchdayMatches";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Matchday", currentMatchday);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int totalMatches = Convert.ToInt32(reader["TotalMatches"]);
                            int playedMatches = Convert.ToInt32(reader["PlayedMatches"]);

                            // If all matches are played, matchday is complete
                            if (totalMatches > 0 && totalMatches == playedMatches)
                            {
                                // Also check if the user's team (Kingston FC) match is played
                                if (IsKingstonFCMatchPlayed(currentMatchday))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool IsKingstonFCMatchPlayed(int matchday)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT Result FROM Fixtures 
                    WHERE Matchday = @Matchday 
                    AND (HomeTeam = 'Kingston FC' OR AwayTeam = 'Kingston FC')
                    UNION ALL
                    SELECT Result FROM ReverseFixtures 
                    WHERE Matchday = @Matchday 
                    AND (HomeTeam = 'Kingston FC' OR AwayTeam = 'Kingston FC')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Matchday", matchday);

                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        string matchResult = result.ToString();
                        return !string.IsNullOrEmpty(matchResult) && matchResult != "TBD";
                    }
                }
            }
            return false;
        }

        private void AutoGenerateFixtures()
        {
            try
            {
                // First, clear game state to indicate new game
                ClearGameState();

                GenerateFixturesAutomatically();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating fixtures: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearGameState()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Clear any existing game state
                string clearQuery = "DELETE FROM GameSettings";
                using (SqlCommand cmd = new SqlCommand(clearQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Mark as new game
                SaveGameSetting(IS_NEW_GAME_KEY, "true", conn);
            }
        }

        private void GenerateFixturesAutomatically()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Clear existing fixtures
                new SqlCommand("DELETE FROM Fixtures", conn).ExecuteNonQuery();
                new SqlCommand("DELETE FROM ReverseFixtures", conn).ExecuteNonQuery();

                var teams = GetTeams(conn);

                if (teams.Count < 2)
                {
                    MessageBox.Show("Need at least 2 teams to generate fixtures.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // If odd number of teams, add a bye
                if (teams.Count % 2 != 0)
                    teams.Add("BYE");

                int teamCount = teams.Count;
                int firstHalfMatchdays = teamCount - 1;
                int matchesPerMatchday = teamCount / 2;

                var rotation = new System.Collections.Generic.List<string>(teams);

                // ---------------- FIRST HALF ----------------
                for (int matchday = 1; matchday <= firstHalfMatchdays; matchday++)
                {
                    for (int i = 0; i < matchesPerMatchday; i++)
                    {
                        string home = rotation[i];
                        string away = rotation[teamCount - 1 - i];

                        if (home == "BYE" || away == "BYE")
                            continue;

                        // Alternate home/away to look realistic
                        if (matchday % 2 == 0)
                        {
                            string temp = home;
                            home = away;
                            away = temp;
                        }

                        string insert = @"INSERT INTO Fixtures (HomeTeam, AwayTeam, Matchday, Result)
                                  VALUES (@HomeTeam, @AwayTeam, @Matchday, 'TBD')";

                        using (SqlCommand cmd = new SqlCommand(insert, conn))
                        {
                            cmd.Parameters.AddWithValue("@HomeTeam", home);
                            cmd.Parameters.AddWithValue("@AwayTeam", away);
                            cmd.Parameters.AddWithValue("@Matchday", matchday);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Rotate teams (keep first fixed)
                    string last = rotation[teamCount - 1];
                    rotation.RemoveAt(teamCount - 1);
                    rotation.Insert(1, last);
                }

                // ---------------- SECOND HALF (REVERSE FIXTURES) ----------------
                for (int matchday = 1; matchday <= firstHalfMatchdays; matchday++)
                {
                    string insertReverse = @"INSERT INTO ReverseFixtures (HomeTeam, AwayTeam, Matchday, Result)
                                     SELECT AwayTeam, HomeTeam, Matchday + @Offset, 'TBD'
                                     FROM Fixtures
                                     WHERE Matchday = @Matchday";

                    using (SqlCommand cmd = new SqlCommand(insertReverse, conn))
                    {
                        cmd.Parameters.AddWithValue("@Matchday", matchday);
                        cmd.Parameters.AddWithValue("@Offset", firstHalfMatchdays);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Initialize league table
                InitializeLeagueTable(GetTeams(conn), conn);
            }
        }

        private System.Collections.Generic.List<string> GetTeams(SqlConnection conn)
        {
            var teams = new System.Collections.Generic.List<string>();
            string teamQuery = "SELECT DISTINCT TeamName FROM Teams ORDER BY TeamName";
            using (SqlCommand cmd = new SqlCommand(teamQuery, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    teams.Add(reader["TeamName"].ToString());
                }
            }
            return teams;
        }

        private void InitializeLeagueTable(System.Collections.Generic.List<string> teams, SqlConnection conn)
        {
            foreach (string team in teams)
            {
                string checkQuery = "SELECT COUNT(*) FROM LeagueTable WHERE TeamName = @TeamName";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@TeamName", team);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        string insertQuery = @"INSERT INTO LeagueTable 
                            (TeamName, MatchesPlayed, Wins, Draws, Losses, GoalsFor, GoalsAgainst, Points)
                            VALUES (@TeamName, 0, 0, 0, 0, 0, 0, 0)";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@TeamName", team);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void LoadMatchdays()
        {
            matchdayComboBox.Items.Clear();
            for (int i = 1; i <= totalMatchdays; i++)
            {
                matchdayComboBox.Items.Add($"Matchday {i}");
            }
            matchdayComboBox.SelectedIndex = currentMatchday - 1;
        }

        private void LoadFixtures(int matchday)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT 
                                    CASE 
                                        WHEN Matchday <= 13 THEN 'First Half'
                                        ELSE 'Second Half'
                                    END as SeasonPhase,
                                    HomeTeam, 
                                    AwayTeam, 
                                    CASE 
                                        WHEN Result IS NULL OR Result = 'TBD' THEN 'Not Played'
                                        ELSE Result 
                                    END as Result,
                                    Matchday
                                 FROM Fixtures 
                                 WHERE Matchday = @Matchday
                                 
                                 UNION ALL
                                 
                                 SELECT 
                                    CASE 
                                        WHEN Matchday <= 13 THEN 'First Half'
                                        ELSE 'Second Half'
                                    END as SeasonPhase,
                                    HomeTeam, 
                                    AwayTeam, 
                                    CASE 
                                        WHEN Result IS NULL OR Result = 'TBD' THEN 'Not Played'
                                        ELSE Result 
                                    END as Result,
                                    Matchday
                                 FROM ReverseFixtures 
                                 WHERE Matchday = @Matchday
                                 
                                 ORDER BY SeasonPhase DESC, HomeTeam";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Matchday", matchday);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        fixturesGridView.DataSource = dt;
                        fixturesLabel.Text = $"Matchday {matchday} Fixtures";

                        // Format the grid
                        if (fixturesGridView.Columns.Count > 0)
                        {
                            fixturesGridView.Columns["SeasonPhase"].HeaderText = "Season Phase";
                            fixturesGridView.Columns["HomeTeam"].HeaderText = "Home Team";
                            fixturesGridView.Columns["AwayTeam"].HeaderText = "Away Team";
                            fixturesGridView.Columns["Result"].HeaderText = "Result";
                            fixturesGridView.Columns["Matchday"].Visible = false;

                            // Color code results and highlight Kingston FC matches
                            foreach (DataGridViewRow row in fixturesGridView.Rows)
                            {
                                string homeTeam = row.Cells["HomeTeam"].Value?.ToString();
                                string awayTeam = row.Cells["AwayTeam"].Value?.ToString();
                                string result = row.Cells["Result"].Value?.ToString();

                                // Highlight Kingston FC matches
                                if (homeTeam == "Kingston FC" || awayTeam == "Kingston FC")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                                    row.DefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);

                                    // If not played, make it more prominent
                                    if (result == "Not Played")
                                    {
                                        row.DefaultCellStyle.BackColor = Color.LightSkyBlue;
                                        row.DefaultCellStyle.ForeColor = Color.DarkBlue;
                                    }
                                }
                                // Color played matches
                                else if (result != "Not Played")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading fixtures: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLeagueTable()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                    TeamName,
                                    MatchesPlayed,
                                    Wins,
                                    Draws,
                                    Losses,
                                    GoalsFor,
                                    GoalsAgainst,
                                    (GoalsFor - GoalsAgainst) as GoalDifference,
                                    Points
                                 FROM LeagueTable 
                                 ORDER BY Points DESC, GoalDifference DESC, GoalsFor DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        leagueTableGridView.DataSource = dt;

                        // Format the grid
                        if (leagueTableGridView.Columns.Count > 0)
                        {
                            // Add position column
                            DataGridViewTextBoxColumn posColumn = new DataGridViewTextBoxColumn();
                            posColumn.HeaderText = "Pos";
                            posColumn.Name = "Position";
                            posColumn.ReadOnly = true;
                            posColumn.Width = 40;
                            leagueTableGridView.Columns.Insert(0, posColumn);

                            // Set column headers and widths
                            leagueTableGridView.Columns["TeamName"].HeaderText = "Team";
                            leagueTableGridView.Columns["TeamName"].Width = 120;
                            leagueTableGridView.Columns["MatchesPlayed"].HeaderText = "MP";
                            leagueTableGridView.Columns["MatchesPlayed"].Width = 40;
                            leagueTableGridView.Columns["Wins"].HeaderText = "W";
                            leagueTableGridView.Columns["Wins"].Width = 40;
                            leagueTableGridView.Columns["Draws"].HeaderText = "D";
                            leagueTableGridView.Columns["Draws"].Width = 40;
                            leagueTableGridView.Columns["Losses"].HeaderText = "L";
                            leagueTableGridView.Columns["Losses"].Width = 40;
                            leagueTableGridView.Columns["GoalsFor"].HeaderText = "GF";
                            leagueTableGridView.Columns["GoalsFor"].Width = 40;
                            leagueTableGridView.Columns["GoalsAgainst"].HeaderText = "GA";
                            leagueTableGridView.Columns["GoalsAgainst"].Width = 40;
                            leagueTableGridView.Columns["GoalDifference"].HeaderText = "GD";
                            leagueTableGridView.Columns["GoalDifference"].Width = 40;
                            leagueTableGridView.Columns["Points"].HeaderText = "Pts";
                            leagueTableGridView.Columns["Points"].Width = 50;

                            // Add position numbers and format
                            for (int i = 0; i < leagueTableGridView.Rows.Count; i++)
                            {
                                leagueTableGridView.Rows[i].Cells["Position"].Value = (i + 1).ToString();

                                // Color the row if it's Kingston FC
                                if (leagueTableGridView.Rows[i].Cells["TeamName"].Value?.ToString() == "Kingston FC")
                                {
                                    leagueTableGridView.Rows[i].DefaultCellStyle.BackColor = Color.LightBlue;
                                    leagueTableGridView.Rows[i].DefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
                                }

                                // Color top positions (Champions League, Europa League, etc.)
                                if (i < 4) // Top 4 - Champions League
                                {
                                    leagueTableGridView.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                                }
                                else if (i < 6) // 5-6 - Europa League
                                {
                                    leagueTableGridView.Rows[i].DefaultCellStyle.BackColor = Color.LightYellow;
                                }
                                else if (i >= leagueTableGridView.Rows.Count - 3) // Relegation zone
                                {
                                    leagueTableGridView.Rows[i].DefaultCellStyle.BackColor = Color.LightCoral;
                                }
                            }

                            // Center align numeric columns
                            foreach (DataGridViewColumn column in leagueTableGridView.Columns)
                            {
                                if (column.Name != "TeamName" && column.Name != "Position")
                                {
                                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading league table: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MatchdayComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (matchdayComboBox.SelectedIndex >= 0)
            {
                int matchday = matchdayComboBox.SelectedIndex + 1;
                LoadFixtures(matchday);
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadCurrentMatchdayFromDatabase();
            if (matchdayComboBox.SelectedIndex >= 0)
            {
                int matchday = matchdayComboBox.SelectedIndex + 1;
                LoadFixtures(matchday);
                LoadLeagueTable();
            }
        }

        private void LeagueTableButton_Click(object sender, EventArgs e)
        {
            // Open full league table form
            LeagueTableForm leagueForm = new LeagueTableForm(this);
            leagueForm.Show();
            this.Hide();
        }

        private void GoalscorersButton_Click(object sender, EventArgs e)
        {
            GoalscorerListForm goalscorersForm = new GoalscorerListForm(this);
            goalscorersForm.Show();
            this.Hide();
        }

        private void AssistersButton_Click(object sender, EventArgs e)
        {
            AssistersListForm assistersForm = new AssistersListForm(this);
            assistersForm.Show();
            this.Hide();
        }

        private void SimulateWeekButton_Click(object sender, EventArgs e)
        {
            if (IsCurrentMatchdayComplete())
            {
                MessageBox.Show($"Matchday {currentMatchday} is already complete!",
                    "Matchday Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Check if there's a Kingston FC match in this matchday
            if (!HasKingstonFCMatch(currentMatchday))
            {
                MessageBox.Show($"No Kingston FC match in Matchday {currentMatchday}. Simulating all matches automatically...",
                    "No User Match", MessageBoxButtons.OK, MessageBoxIcon.Information);

                SimulateAllNonUserMatches(currentMatchday);
                LoadFixtures(currentMatchday);
                LoadLeagueTable();
                UpdateNavigationButtons();
                SaveGameState(); // Save state after simulation
                return;
            }

            // Get Kingston FC match
            var kingstonMatch = GetKingstonFCMatch(currentMatchday);
            if (kingstonMatch != null)
            {
                string homeTeam = kingstonMatch["HomeTeam"].ToString();
                string awayTeam = kingstonMatch["AwayTeam"].ToString();
                string seasonHalf = currentMatchday <= 13 ? "FirstHalf" : "SecondHalf";
                int fixtureId = Convert.ToInt32(kingstonMatch["FixtureID"]);

                // Open match simulation form for Kingston FC match
                MatchSimulation matchSimForm = new MatchSimulation(homeTeam, awayTeam, currentMatchday, fixtureId, seasonHalf, this);
                matchSimForm.Show();
                this.Hide();
            }
        }

        private bool HasKingstonFCMatch(int matchday)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT COUNT(*) FROM Fixtures 
                    WHERE Matchday = @Matchday 
                    AND (HomeTeam = 'Kingston FC' OR AwayTeam = 'Kingston FC')
                    UNION ALL
                    SELECT COUNT(*) FROM ReverseFixtures 
                    WHERE Matchday = @Matchday 
                    AND (HomeTeam = 'Kingston FC' OR AwayTeam = 'Kingston FC')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Matchday", matchday);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        int totalCount = 0;
                        while (reader.Read())
                        {
                            totalCount += Convert.ToInt32(reader[0]);
                        }
                        return totalCount > 0;
                    }
                }
            }
        }

        private DataRow GetKingstonFCMatch(int matchday)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 'Fixtures' as TableName, FixtureID, HomeTeam, AwayTeam 
                    FROM Fixtures 
                    WHERE Matchday = @Matchday 
                    AND (HomeTeam = 'Kingston FC' OR AwayTeam = 'Kingston FC')
                    
                    UNION ALL
                    
                    SELECT 'ReverseFixtures' as TableName, FixtureID, HomeTeam, AwayTeam 
                    FROM ReverseFixtures 
                    WHERE Matchday = @Matchday 
                    AND (HomeTeam = 'Kingston FC' OR AwayTeam = 'Kingston FC')";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Matchday", matchday);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
            return null;
        }

        private void SimulateAllNonUserMatches(int matchday)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Simulate matches from Fixtures table
                SimulateMatchesFromTable("Fixtures", matchday, conn);

                // Simulate matches from ReverseFixtures table
                SimulateMatchesFromTable("ReverseFixtures", matchday, conn);
            }
        }

        private void SimulateMatchesFromTable(string tableName, int matchday, SqlConnection conn)
        {
            // Get all matches that are not played and don't involve Kingston FC
            string query = $@"
                SELECT FixtureID, HomeTeam, AwayTeam 
                FROM {tableName} 
                WHERE Matchday = @Matchday 
                AND (Result IS NULL OR Result = 'TBD')
                AND HomeTeam != 'Kingston FC' 
                AND AwayTeam != 'Kingston FC'";

            using (SqlCommand selectCmd = new SqlCommand(query, conn))
            {
                selectCmd.Parameters.AddWithValue("@Matchday", matchday);

                using (SqlDataReader reader = selectCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int fixtureId = Convert.ToInt32(reader["FixtureID"]);
                        string homeTeam = reader["HomeTeam"].ToString();
                        string awayTeam = reader["AwayTeam"].ToString();

                        // Simulate the match
                        SimulateMatchResult(tableName, fixtureId, homeTeam, awayTeam, conn);
                    }
                }
            }
        }

        private void SimulateMatchResult(string tableName, int fixtureId, string homeTeam, string awayTeam, SqlConnection conn)
        {
            Random random = new Random();

            // Generate realistic scores
            int homeGoals = random.Next(0, 5); // 0-4 goals
            int awayGoals = random.Next(0, 4); // 0-3 goals

            // Make home advantage count (slightly higher chance of home win)
            int homeAdvantage = random.Next(0, 3);
            if (homeAdvantage == 0) // 1 in 3 chance to adjust for home advantage
            {
                homeGoals += 1;
            }

            string result = $"{homeGoals} - {awayGoals}";

            // Update the match result
            string updateQuery = $"UPDATE {tableName} SET Result = @Result WHERE FixtureID = @FixtureID";
            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
            {
                updateCmd.Parameters.AddWithValue("@Result", result);
                updateCmd.Parameters.AddWithValue("@FixtureID", fixtureId);
                updateCmd.ExecuteNonQuery();
            }

            // Update league table
            UpdateLeagueTable(homeTeam, awayTeam, homeGoals, awayGoals, conn);
        }

        private void UpdateLeagueTable(string homeTeam, string awayTeam, int homeGoals, int awayGoals, SqlConnection conn)
        {
            // Update home team
            string updateHomeTeam = @"
                UPDATE LeagueTable 
                SET MatchesPlayed = MatchesPlayed + 1,
                    GoalsFor = GoalsFor + @HomeGoals,
                    GoalsAgainst = GoalsAgainst + @AwayGoals,
                    Wins = Wins + CASE WHEN @HomeGoals > @AwayGoals THEN 1 ELSE 0 END,
                    Draws = Draws + CASE WHEN @HomeGoals = @AwayGoals THEN 1 ELSE 0 END,
                    Losses = Losses + CASE WHEN @HomeGoals < @AwayGoals THEN 1 ELSE 0 END,
                    Points = Points + 
                        CASE 
                            WHEN @HomeGoals > @AwayGoals THEN 3
                            WHEN @HomeGoals = @AwayGoals THEN 1
                            ELSE 0
                        END
                WHERE TeamName = @HomeTeam";

            using (SqlCommand cmd = new SqlCommand(updateHomeTeam, conn))
            {
                cmd.Parameters.AddWithValue("@HomeGoals", homeGoals);
                cmd.Parameters.AddWithValue("@AwayGoals", awayGoals);
                cmd.Parameters.AddWithValue("@HomeTeam", homeTeam);
                cmd.ExecuteNonQuery();
            }

            // Update away team
            string updateAwayTeam = @"
                UPDATE LeagueTable 
                SET MatchesPlayed = MatchesPlayed + 1,
                    GoalsFor = GoalsFor + @AwayGoals,
                    GoalsAgainst = GoalsAgainst + @HomeGoals,
                    Wins = Wins + CASE WHEN @AwayGoals > @HomeGoals THEN 1 ELSE 0 END,
                    Draws = Draws + CASE WHEN @AwayGoals = @HomeGoals THEN 1 ELSE 0 END,
                    Losses = Losses + CASE WHEN @AwayGoals < @HomeGoals THEN 1 ELSE 0 END,
                    Points = Points + 
                        CASE 
                            WHEN @AwayGoals > @HomeGoals THEN 3
                            WHEN @AwayGoals = @HomeGoals THEN 1
                            ELSE 0
                        END
                WHERE TeamName = @AwayTeam";

            using (SqlCommand cmd = new SqlCommand(updateAwayTeam, conn))
            {
                cmd.Parameters.AddWithValue("@HomeGoals", homeGoals);
                cmd.Parameters.AddWithValue("@AwayGoals", awayGoals);
                cmd.Parameters.AddWithValue("@AwayTeam", awayTeam);
                cmd.ExecuteNonQuery();
            }
        }

        private void PrevMatchdayButton_Click(object sender, EventArgs e)
        {
            if (currentMatchday > 1)
            {
                currentMatchday--;
                currentMatchdayLabel.Text = $"Current Matchday: {currentMatchday}";
                matchdayComboBox.SelectedIndex = currentMatchday - 1;
                LoadFixtures(currentMatchday);
                UpdateNavigationButtons();
                SaveGameState(); // Save the navigation change
            }
        }

        private void NextMatchdayButton_Click(object sender, EventArgs e)
        {
            if (currentMatchday < totalMatchdays && IsCurrentMatchdayComplete())
            {
                currentMatchday++;
                currentMatchdayLabel.Text = $"Current Matchday: {currentMatchday}";
                matchdayComboBox.SelectedIndex = currentMatchday - 1;
                LoadFixtures(currentMatchday);
                UpdateNavigationButtons();
                SaveGameState(); // Save the navigation change
            }
            else if (!IsCurrentMatchdayComplete())
            {
                MessageBox.Show($"Please complete Matchday {currentMatchday} before moving to the next one.",
                    "Matchday Not Complete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MainMenuButton_Click(object sender, EventArgs e)
        {
            MainScreen mainscreen = new MainScreen();
            mainscreen.Show();
            this.Close();
        }

        // Method called by MatchSimulation to refresh data after simulation
        public void RefreshData()
        {
            LoadCurrentMatchdayFromDatabase();
            LoadFixtures(currentMatchday);
            LoadLeagueTable();
            UpdateNavigationButtons();
        }

        // Alternative method that might be called
        public void UpdateAfterMatch()
        {
            RefreshData();
        }
    }
}