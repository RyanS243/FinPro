using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Finpro
{
    public partial class AssistersListForm : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["Database"].ConnectionString;

        private DataGridView assistersGridView;
        private Button backButton;
        private Button refreshButton;
        private ComboBox filterComboBox;
        private Label titleLabel;
        private Form parentForm;

        public AssistersListForm(Form parentForm = null)
        {
            InitializeComponent();
            this.Text = "Top Assisters";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.parentForm = parentForm;

            InitializeComponents();
            EnsureAssistersTable();
            LoadAssisters();
        }

        private void InitializeComponents()
        {
            titleLabel = new Label
            {
                Text = "Premier League - Top Assisters",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            Controls.Add(titleLabel);

            Controls.Add(new Label
            {
                Text = "Filter by:",
                Location = new Point(20, 60),
                AutoSize = true
            });

            filterComboBox = new ComboBox
            {
                Location = new Point(80, 58),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            filterComboBox.Items.AddRange(new string[]
            {
                "All Players",
                "Kingston FC Only",
                "By Matchday"
            });
            filterComboBox.SelectedIndex = 0;
            filterComboBox.SelectedIndexChanged += new EventHandler(FilterChanged);
            Controls.Add(filterComboBox);

            refreshButton = new Button
            {
                Text = "Refresh",
                Location = new Point(240, 58),
                Size = new Size(80, 25)
            };
            refreshButton.Click += new EventHandler(FilterChanged);
            Controls.Add(refreshButton);

            assistersGridView = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(740, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            Controls.Add(assistersGridView);

            backButton = new Button
            {
                Text = "Back",
                Location = new Point(20, 520),
                Size = new Size(80, 30)
            };
            backButton.Click += delegate
            {
                if (parentForm != null)
                    parentForm.Show();
                Close();
            };
            Controls.Add(backButton);
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadAssisters();
        }

        /// <summary>
        /// Creates Assisters table OR upgrades schema safely (C# 7.3)
        /// </summary>
        private void EnsureAssistersTable()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Assisters' AND xtype='U')
BEGIN
    CREATE TABLE Assisters (
        AssistID INT IDENTITY(1,1) PRIMARY KEY,
        FixtureID INT,
        TeamName NVARCHAR(100),
        PlayerName NVARCHAR(100),
        Assists INT,
        Matchday INT
    )
END
ELSE
BEGIN
    IF COL_LENGTH('Assisters', 'TeamName') IS NULL
        ALTER TABLE Assisters ADD TeamName NVARCHAR(100);
END";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database setup error:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAssisters()
        {
            try
            {
                List<Assister> assisters = new List<Assister>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string filter = filterComboBox.SelectedItem.ToString();
                    string query;

                    if (filter == "By Matchday")
                    {
                        query = @"
SELECT PlayerName, TeamName,
       Assists AS TotalAssists,
       Matchday AS MatchdaysAssisted,
       Matchday AS LastMatchday
FROM Assisters
ORDER BY Matchday DESC, Assists DESC, PlayerName";
                    }
                    else
                    {
                        query = @"
SELECT PlayerName, TeamName,
       SUM(Assists) AS TotalAssists,
       COUNT(DISTINCT Matchday) AS MatchdaysAssisted,
       MAX(Matchday) AS LastMatchday
FROM Assisters
WHERE (@TeamOnly = 0 OR TeamName = 'Kingston FC')
GROUP BY PlayerName, TeamName
ORDER BY TotalAssists DESC, PlayerName";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TeamOnly",
                            filter == "Kingston FC Only" ? 1 : 0);

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        int position = 1;
                        foreach (DataRow row in dt.Rows)
                        {
                            assisters.Add(new Assister
                            {
                                Position = position++,
                                PlayerName = row["PlayerName"].ToString(),
                                TeamName = row["TeamName"].ToString(),
                                TotalAssists = Convert.ToInt32(row["TotalAssists"]),
                                MatchdaysAssisted = Convert.ToInt32(row["MatchdaysAssisted"]),
                                LastMatchday = Convert.ToInt32(row["LastMatchday"])
                            });
                        }
                    }
                }

                assistersGridView.DataSource = null;
                assistersGridView.DataSource = assisters;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class Assister
        {
            public int Position { get; set; }
            public string PlayerName { get; set; }
            public string TeamName { get; set; }
            public int TotalAssists { get; set; }
            public int MatchdaysAssisted { get; set; }
            public int LastMatchday { get; set; }
        }
    }
}
