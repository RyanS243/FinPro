using FootballTransferApp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Finpro
{
    public partial class LeagueTableForm : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["Database"].ConnectionString;

        private DataGridView dgvLeagueTable;
        private Button backButton;
        private Button mainScreenButton;
        private Button refreshButton;
        private FixtureListForm parentForm;

        public LeagueTableForm(FixtureListForm parent)
        {
            InitializeComponent();
            this.Text = "League Table";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.parentForm = parent;

            InitializeComponents();
            LoadLeagueTable();
        }

        private void InitializeComponents()
        {
            // Data Grid View
            dgvLeagueTable = new DataGridView()
            {
                Location = new Point(20, 20),
                Size = new Size(840, 450),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvLeagueTable);

            // Buttons
            refreshButton = new Button()
            {
                Text = "Refresh",
                Location = new Point(20, 490),
                Size = new Size(80, 30)
            };
            refreshButton.Click += (s, e) => LoadLeagueTable();
            this.Controls.Add(refreshButton);

            backButton = new Button()
            {
                Text = "Back to Fixtures",
                Location = new Point(110, 490),
                Size = new Size(120, 30)
            };
            backButton.Click += BackButton_Click;
            this.Controls.Add(backButton);

            mainScreenButton = new Button()
            {
                Text = "Main Screen",
                Location = new Point(240, 490),
                Size = new Size(100, 30)
            };
            mainScreenButton.Click += MainScreenButton_Click;
            this.Controls.Add(mainScreenButton);
        }

        private void LoadLeagueTable()
        {
            try
            {
                List<TeamStats> teams = new List<TeamStats>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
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
                        ORDER BY Points DESC, GoalDifference DESC, GoalsFor DESC, TeamName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int position = 1;
                            while (reader.Read())
                            {
                                teams.Add(new TeamStats()
                                {
                                    Position = position++,
                                    TeamName = reader["TeamName"].ToString(),
                                    MatchesPlayed = Convert.ToInt32(reader["MatchesPlayed"]),
                                    Wins = Convert.ToInt32(reader["Wins"]),
                                    Draws = Convert.ToInt32(reader["Draws"]),
                                    Losses = Convert.ToInt32(reader["Losses"]),
                                    GoalsFor = Convert.ToInt32(reader["GoalsFor"]),
                                    GoalsAgainst = Convert.ToInt32(reader["GoalsAgainst"]),
                                    GoalDifference = Convert.ToInt32(reader["GoalDifference"]),
                                    Points = Convert.ToInt32(reader["Points"])
                                });
                            }
                        }
                    }
                }

                // Bind to DataGridView
                dgvLeagueTable.DataSource = null;
                dgvLeagueTable.DataSource = teams;

                // Configure columns
                if (dgvLeagueTable.Columns.Count > 0)
                {
                    dgvLeagueTable.Columns["Position"].HeaderText = "Pos";
                    dgvLeagueTable.Columns["TeamName"].HeaderText = "Team";
                    dgvLeagueTable.Columns["MatchesPlayed"].HeaderText = "MP";
                    dgvLeagueTable.Columns["Wins"].HeaderText = "W";
                    dgvLeagueTable.Columns["Draws"].HeaderText = "D";
                    dgvLeagueTable.Columns["Losses"].HeaderText = "L";
                    dgvLeagueTable.Columns["GoalsFor"].HeaderText = "GF";
                    dgvLeagueTable.Columns["GoalsAgainst"].HeaderText = "GA";
                    dgvLeagueTable.Columns["GoalDifference"].HeaderText = "GD";
                    dgvLeagueTable.Columns["Points"].HeaderText = "Pts";

                    // Make position column smaller
                    dgvLeagueTable.Columns["Position"].Width = 50;
                    dgvLeagueTable.Columns["MatchesPlayed"].Width = 40;
                    dgvLeagueTable.Columns["Wins"].Width = 40;
                    dgvLeagueTable.Columns["Draws"].Width = 40;
                    dgvLeagueTable.Columns["Losses"].Width = 40;
                    dgvLeagueTable.Columns["GoalsFor"].Width = 40;
                    dgvLeagueTable.Columns["GoalsAgainst"].Width = 40;
                    dgvLeagueTable.Columns["GoalDifference"].Width = 40;
                    dgvLeagueTable.Columns["Points"].Width = 50;
                }

                this.Text = $"League Table - {teams.Count} Teams";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading league table: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            if (parentForm != null)
            {
                parentForm.Show();
            }
            this.Close();
        }

        private void MainScreenButton_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Close();
        }

        private class TeamStats
        {
            public int Position { get; set; }
            public string TeamName { get; set; }
            public int MatchesPlayed { get; set; }
            public int Wins { get; set; }
            public int Draws { get; set; }
            public int Losses { get; set; }
            public int GoalsFor { get; set; }
            public int GoalsAgainst { get; set; }
            public int GoalDifference { get; set; }
            public int Points { get; set; }
        }
    }
}