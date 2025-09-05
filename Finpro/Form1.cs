using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FootballTransferApp
{
    public partial class MainForm : Form
    {
        private string connectionString;
        protected List<Player> randomPlayers = new List<Player>();
        private List<Player> manUtdPlayers = new List<Player>();
        private Player selectedPlayer;
        private const string buyingClub = "Manchester United";
        private const decimal maxBudget = 200000000;
        private decimal remainingBudget = 200000000;
        private Random random = new Random();

        // Reference to the main menu form
        private MainMenuForm mainMenuForm;

        // Default constructor for designer
        public MainForm()
        {
            InitializeComponent();
        }

        // Constructor with main menu reference
    public MainForm(MainMenuForm mainMenu) : this()
{
    mainMenuForm = mainMenu;
    InitializeTransferForm();
}

        private void InitializeTransferForm()
        {
            transferFeeNumericUpDown.Minimum = 0;
            transferFeeNumericUpDown.Maximum = maxBudget;
            transferFeeNumericUpDown.Increment = 1000000;
            remainingBudget = maxBudget;
            UpdateBudgetDisplay();
            this.OfferButton.Click += new System.EventHandler(this.OfferButton_Click);
            InitializePlayerSelection();
            InitializeDatabaseConnection();
            GetRandomPlayers();
            GetManchesterUnitedPlayers();
            DisplayPlayers();

            // Hook up the existing QuitButton click event
            this.QuitButton.Click += QuitButton_Click;
        }

        private void QuitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to return to the main menu? Your current progress will be saved.",
                "Return to Main Menu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes && mainMenuForm != null)
            {
                // Return to the main menu form
                this.Hide();
                mainMenuForm.Show();
            }
        }

        private void UpdateBudgetDisplay()
        {
            budgetLabel.Text = $"Remaining Budget: €{remainingBudget:N0}";
            budgetLabel.ForeColor = remainingBudget < maxBudget * 0.2m ? Color.Red : Color.Black;
        }

        private void InitializePlayerSelection()
        {
            Player1SelectButton.Click += (s, e) => SelectPlayer(0);
            Player2SelectButton.Click += (s, e) => SelectPlayer(1);
            Player3SelectButton.Click += (s, e) => SelectPlayer(2);

            player1GroupBox.DoubleClick += (s, e) => SelectPlayer(0);
            player2GroupBox.DoubleClick += (s, e) => SelectPlayer(1);
            player3GroupBox.DoubleClick += (s, e) => SelectPlayer(2);

            ClearSelection();
        }

        private void InitializeDatabaseConnection()
        {
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
                              AttachDbFilename=C:\Users\Ryan\Documents\Visual Studio 2022\My Projects\Finpro\MeDb.mdf;
                              Integrated Security=True;
                              Connect Timeout=30";
        }

        private void GetRandomPlayers()
        {
            randomPlayers.Clear();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT TOP 3 p.PlayerName, p.PlayerAge, p.PlayerRating, 
                                  t.TeamName, pv.MarketValue
                    FROM Player p
                    JOIN Teams t ON p.PlayerName = t.PlayerName
                    JOIN PlayerValue pv ON p.PlayerName = pv.PlayerName
                    WHERE t.TeamName != @BuyingClub
                    ORDER BY NEWID()";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BuyingClub", buyingClub);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            randomPlayers.Add(new Player
                            {
                                Name = reader["PlayerName"].ToString(),
                                Age = Convert.ToInt32(reader["PlayerAge"]),
                                Rating = Convert.ToInt32(reader["PlayerRating"]),
                                Team = reader["TeamName"].ToString(),
                                MarketValue = Convert.ToInt32(reader["MarketValue"])
                            });
                        }
                    }
                }
            }
        }

        private void GetManchesterUnitedPlayers()
        {
            manUtdPlayers.Clear();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT p.PlayerName, p.PlayerAge, p.PlayerRating, 
                           t.TeamName, pv.MarketValue
                    FROM Player p
                    JOIN Teams t ON p.PlayerName = t.PlayerName
                    JOIN PlayerValue pv ON p.PlayerName = pv.PlayerName
                    WHERE t.TeamName = @BuyingClub
                    ORDER BY p.PlayerRating DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BuyingClub", buyingClub);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            manUtdPlayers.Add(new Player
                            {
                                Name = reader["PlayerName"].ToString(),
                                Age = Convert.ToInt32(reader["PlayerAge"]),
                                Rating = Convert.ToInt32(reader["PlayerRating"]),
                                Team = reader["TeamName"].ToString(),
                                MarketValue = Convert.ToInt32(reader["MarketValue"])
                            });
                        }
                    }
                }
            }
        }

        private Player GetRandomManchesterUnitedPlayer()
        {
            if (manUtdPlayers.Count == 0)
                return null;

            int randomIndex = random.Next(manUtdPlayers.Count);
            return manUtdPlayers[randomIndex];
        }

        private void DisplayPlayers()
        {
            if (randomPlayers.Count < 3)
            {
                MessageBox.Show("Not enough players in database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            player1GroupBox.Text = randomPlayers[0].Name;
            player1AgeLabel.Text = $"Age: {randomPlayers[0].Age}";
            player1RatingLabel.Text = $"Rating: {randomPlayers[0].Rating}";
            player1TeamLabel.Text = $"Team: {randomPlayers[0].Team}";
            player1ValueLabel.Text = $"Value: €{randomPlayers[0].MarketValue:N0}";

            player2GroupBox.Text = randomPlayers[1].Name;
            player2AgeLabel.Text = $"Age: {randomPlayers[1].Age}";
            player2RatingLabel.Text = $"Rating: {randomPlayers[1].Rating}";
            player2TeamLabel.Text = $"Team: {randomPlayers[1].Team}";
            player2ValueLabel.Text = $"Value: €{randomPlayers[1].MarketValue:N0}";

            player3GroupBox.Text = randomPlayers[2].Name;
            player3AgeLabel.Text = $"Age: {randomPlayers[2].Age}";
            player3RatingLabel.Text = $"Rating: {randomPlayers[2].Rating}";
            player3TeamLabel.Text = $"Team: {randomPlayers[2].Team}";
            player3ValueLabel.Text = $"Value: €{randomPlayers[2].MarketValue:N0}";
        }

        private void SelectPlayer(int playerIndex)
        {
            if (playerIndex < 0 || playerIndex >= randomPlayers.Count)
            {
                MessageBox.Show("Invalid player selection", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearSelection();
            selectedPlayer = randomPlayers[playerIndex];
            UpdateSelectedPlayerDisplay(playerIndex);
        }

        private void UpdateSelectedPlayerDisplay(int selectedIndex)
        {
            selectedPlayerLabel.Text = $"Selected: {selectedPlayer.Name}";
            selectedPlayerLabel.ForeColor = Color.DarkGreen;

            Button selectedButton = GetSelectButton(selectedIndex);
            selectedButton.BackColor = Color.LightGreen;
            selectedButton.FlatStyle = FlatStyle.Flat;

            OfferButton.Enabled = remainingBudget > 0;
            transferFeeNumericUpDown.Enabled = remainingBudget > 0;
            transferFeeNumericUpDown.Value = Math.Min(selectedPlayer.MarketValue, remainingBudget);
            transferFeeNumericUpDown.Maximum = remainingBudget;
        }

        private void ClearSelection()
        {
            Player1SelectButton.BackColor = SystemColors.Control;
            Player1SelectButton.FlatStyle = FlatStyle.Standard;
            Player2SelectButton.BackColor = SystemColors.Control;
            Player2SelectButton.FlatStyle = FlatStyle.Standard;
            Player3SelectButton.BackColor = SystemColors.Control;
            Player3SelectButton.FlatStyle = FlatStyle.Standard;

            selectedPlayer = null;
            selectedPlayerLabel.Text = "Selected: None";
            selectedPlayerLabel.ForeColor = Color.Black;
            OfferButton.Enabled = false;
            transferFeeNumericUpDown.Enabled = false;
        }

        private Button GetSelectButton(int index)
        {
            switch (index)
            {
                case 0:
                    return Player1SelectButton;
                case 1:
                    return Player2SelectButton;
                case 2:
                    return Player3SelectButton;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D3)
            {
                SelectPlayer(e.KeyCode - Keys.D1);
            }
            else if (e.KeyCode == Keys.Q && e.Control)
            {
                QuitButton_Click(this, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                QuitButton_Click(this, EventArgs.Empty);
            }
        }

        private void OfferButton_Click(object sender, EventArgs e)
        {
            if (selectedPlayer == null)
            {
                MessageBox.Show("Please select a player first.");
                return;
            }

            decimal offeredFee = transferFeeNumericUpDown.Value;

            if (offeredFee > remainingBudget)
            {
                selectedPlayerLabel.Text = $"Offer rejected! You only have €{remainingBudget:N0} remaining (offered €{offeredFee:N0})";
                selectedPlayerLabel.ForeColor = Color.Red;
                transferFeeNumericUpDown.Value = Math.Min(selectedPlayer.MarketValue, remainingBudget);
                return;
            }

            if (offeredFee < selectedPlayer.MarketValue)
            {
                selectedPlayerLabel.Text = $"Offer rejected! Needs at least €{selectedPlayer.MarketValue:N0}";
                selectedPlayerLabel.ForeColor = Color.Red;
                transferFeeNumericUpDown.Value = selectedPlayer.MarketValue;
                return;
            }

            remainingBudget -= offeredFee;
            UpdateBudgetDisplay();

            Player exchangedPlayer = GetRandomManchesterUnitedPlayer();
            ExecuteTransfer(selectedPlayer, exchangedPlayer);

            string successMessage = $"Transfer Successful!\n{selectedPlayer.Name} joins {buyingClub} for €{offeredFee:N0}";

            if (exchangedPlayer != null)
            {
                successMessage += $"\n{exchangedPlayer.Name} moves to {selectedPlayer.Team} as part of the deal";
            }

            successMessage += $"\n\nRemaining Budget: €{remainingBudget:N0}";

            Panel successPanel = new Panel();
            successPanel.Dock = DockStyle.Fill;
            successPanel.BackColor = Color.White;

            Label successLabel = new Label();
            successLabel.Text = successMessage;
            successLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            successLabel.ForeColor = Color.Green;
            successLabel.TextAlign = ContentAlignment.MiddleCenter;
            successLabel.Dock = DockStyle.Fill;

            Button continueButton = new Button();
            continueButton.Text = "Continue";
            continueButton.Size = new Size(100, 40);
            continueButton.Location = new Point(300, 400);
            continueButton.Click += (s, args) =>
            {
                this.Controls.Remove(successPanel);
                foreach (Control c in this.Controls) c.Visible = true;
                GetRandomPlayers();
                GetManchesterUnitedPlayers();
                DisplayPlayers();
                ClearSelection();
            };

            Button mainMenuButton = new Button();
            mainMenuButton.Text = "Main Menu";
            mainMenuButton.Size = new Size(100, 40);
            mainMenuButton.Location = new Point(420, 400);
            mainMenuButton.Click += (s, args) =>
            {
                if (mainMenuForm != null)
                {
                    this.Hide();
                    mainMenuForm.Show();
                }
            };

            successPanel.Controls.Add(successLabel);
            successPanel.Controls.Add(continueButton);
            successPanel.Controls.Add(mainMenuButton);

            foreach (Control c in this.Controls)
                c.Visible = false;

            this.Controls.Add(successPanel);
        }

        private void ExecuteTransfer(Player boughtPlayer, Player exchangedPlayer)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string updateBoughtPlayerQuery = @"
                            UPDATE Teams 
                            SET TeamName = @BuyingClub 
                            WHERE PlayerName = @PlayerName";

                        using (SqlCommand command = new SqlCommand(updateBoughtPlayerQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@BuyingClub", buyingClub);
                            command.Parameters.AddWithValue("@PlayerName", boughtPlayer.Name);
                            command.ExecuteNonQuery();
                        }

                        if (exchangedPlayer != null)
                        {
                            string updateExchangedPlayerQuery = @"
                                UPDATE Teams 
                                SET TeamName = @SellingTeam 
                            WHERE PlayerName = @PlayerName";

                            using (SqlCommand command = new SqlCommand(updateExchangedPlayerQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@SellingTeam", boughtPlayer.Team);
                                command.Parameters.AddWithValue("@PlayerName", exchangedPlayer.Name);
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Error executing transfer: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void transferFeeNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (transferFeeNumericUpDown.Value > remainingBudget)
            {
                transferFeeNumericUpDown.Value = remainingBudget;
                selectedPlayerLabel.Text = $"Maximum offer: €{remainingBudget:N0}";
                selectedPlayerLabel.ForeColor = Color.Red;
            }
        }

        public class Player
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public int Rating { get; set; }
            public string Team { get; set; }
            public int MarketValue { get; set; }
        }
    }
}