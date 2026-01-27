using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Finpro
{
    public partial class GoalscorerListForm : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["Database"].ConnectionString;
        private DataGridView goalscorersGridView;
        private Button backButton;
        private Button refreshButton;
        private ComboBox filterComboBox;
        private Label titleLabel;
        private Form parentForm;

        public GoalscorerListForm(Form parentForm = null)
        {
            InitializeComponent();
            this.parentForm = parentForm;

            Text = "Top Goalscorers";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            InitializeComponents();
            LoadTeamsIntoFilter();
            LoadGoalscorers();
        }

        private void InitializeComponents()
        {
            titleLabel = new Label()
            {
                Text = "Premier League - Top Goalscorers",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            Controls.Add(titleLabel);

            Label filterLabel = new Label()
            {
                Text = "Filter by:",
                Location = new Point(20, 60),
                AutoSize = true
            };
            Controls.Add(filterLabel);

            filterComboBox = new ComboBox()
            {
                Location = new Point(80, 58),
                Size = new Size(180, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            filterComboBox.SelectedIndexChanged += (s, e) => LoadGoalscorers();
            Controls.Add(filterComboBox);

            refreshButton = new Button()
            {
                Text = "Refresh",
                Location = new Point(270, 58),
                Size = new Size(80, 25),
                BackColor = Color.LightBlue
            };
            refreshButton.Click += (s, e) => LoadGoalscorers();
            Controls.Add(refreshButton);

            goalscorersGridView = new DataGridView()
            {
                Location = new Point(20, 100),
                Size = new Size(740, 400),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            goalscorersGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            goalscorersGridView.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            goalscorersGridView.DefaultCellStyle.SelectionForeColor = Color.White;

            Controls.Add(goalscorersGridView);

            backButton = new Button()
            {
                Text = "Back",
                Location = new Point(20, 520),
                Size = new Size(80, 30)
            };
            backButton.Click += (s, e) =>
            {
                parentForm?.Show();
                Close();
            };
            Controls.Add(backButton);
        }

        private void LoadTeamsIntoFilter()
        {
            filterComboBox.Items.Clear();
            filterComboBox.Items.Add("All Teams");
            filterComboBox.Items.Add("By Matchday");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT TeamName FROM Teams ORDER BY TeamName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        filterComboBox.Items.Add(reader.GetString(0));
                    }
                }
            }

            filterComboBox.SelectedIndex = 0;
        }

        private void LoadGoalscorers()
        {
            List<Goalscorer> goalscorers = new List<Goalscorer>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string filter = filterComboBox.SelectedItem?.ToString();

                string query = @"
                    SELECT 
                        G.PlayerName,
                        T.TeamName,
                        SUM(G.Goals) AS TotalGoals,
                        COUNT(DISTINCT G.Matchday) AS MatchdaysScored,
                        MAX(G.Matchday) AS LastMatchday
                    FROM Goalscorers G
                    INNER JOIN Teams T ON G.PlayerName = T.PlayerName
                    WHERE 1 = 1
                ";

                if (filter == "By Matchday")
                {
                    query = @"
                        SELECT 
                            G.PlayerName,
                            T.TeamName,
                            G.Goals AS TotalGoals,
                            G.Matchday AS MatchdaysScored,
                            G.Matchday AS LastMatchday
                        FROM Goalscorers G
                        INNER JOIN Teams T ON G.PlayerName = T.PlayerName
                        ORDER BY G.Matchday DESC, G.Goals DESC, G.PlayerName
                    ";
                }
                else
                {
                    if (filter != "All Teams")
                        query += " AND T.TeamName = @TeamName";

                    query += " GROUP BY G.PlayerName, T.TeamName ORDER BY TotalGoals DESC, G.PlayerName";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (filter != "All Teams" && filter != "By Matchday")
                        cmd.Parameters.AddWithValue("@TeamName", filter);

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    int position = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        goalscorers.Add(new Goalscorer()
                        {
                            Position = position++,
                            PlayerName = row["PlayerName"].ToString(),
                            TeamName = row["TeamName"].ToString(),
                            TotalGoals = Convert.ToInt32(row["TotalGoals"]),
                            MatchdaysScored = Convert.ToInt32(row["MatchdaysScored"]),
                            LastMatchday = Convert.ToInt32(row["LastMatchday"])
                        });
                    }
                }
            }

            goalscorersGridView.DataSource = goalscorers;
            Text = $"Top Goalscorers - {goalscorers.Count} Players";
        }

        private class Goalscorer
        {
            public int Position { get; set; }
            public string PlayerName { get; set; }
            public string TeamName { get; set; }
            public int TotalGoals { get; set; }
            public int MatchdaysScored { get; set; }
            public int LastMatchday { get; set; }
        }
    }
}
