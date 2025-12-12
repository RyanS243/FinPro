using Finpro;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FootballTransferApp
{
    public partial class MainForm : Form
    {
        private string connectionString;
        private List<Player> randomPlayers = new List<Player>();
        private List<Player> kingstonFCPlayers = new List<Player>();
        private Player selectedPlayer;

        private const string buyingClub = "Kingston FC";
        private const decimal maxBudget = 200000000;
        private decimal remainingBudget = 200000000;

        private Random random = new Random();

        // Match Simulation Button
        private Button matchSimulationButton;

        public MainForm()
        {
            InitializeComponent();
            InitializeTransferForm();
        }

        private void InitializeTransferForm()
        {
            transferFeeNumericUpDown.Minimum = 0;
            transferFeeNumericUpDown.Maximum = maxBudget;
            transferFeeNumericUpDown.Increment = 1000000;

            remainingBudget = maxBudget;
            UpdateBudgetDisplay();

            this.OfferButton.Click += OfferButton_Click;
            InitializePlayerSelection();
            InitializeDatabaseConnection();
            GetRandomPlayers();
            GetKingstonFCPlayers();
            DisplayPlayers();
            InitializeMatchSimulationButton();
        }

        private void InitializeMatchSimulationButton()
        {
            matchSimulationButton = new Button();
            matchSimulationButton.Text = "Go to Match Simulation";
            matchSimulationButton.Size = new Size(200, 40);
            matchSimulationButton.Location = new Point(600, 20);

            matchSimulationButton.Click += (s, e) =>
            {
                FixtureListForm fixtureListform = new FixtureListForm();
                fixtureListform.Show();
                this.Hide();
            };

            this.Controls.Add(matchSimulationButton);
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
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\Ryan\Documents\Visual Studio 2022\My Projects\Finpro\Database.mdf"";Integrated Security=True;Connect Timeout=30;";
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
                            Player player = new Player();
                            player.Name = reader["PlayerName"].ToString();
                            player.Age = Convert.ToInt32(reader["PlayerAge"]);
                            player.Rating = Convert.ToInt32(reader["PlayerRating"]);
                            player.Team = reader["TeamName"].ToString();
                            player.MarketValue = Convert.ToInt32(reader["MarketValue"]);
                            player.AttemptsRemaining = 3;

                            randomPlayers.Add(player);
                        }
                    }
                }
            }
        }

        private void GetKingstonFCPlayers()
        {
            kingstonFCPlayers.Clear();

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
                            Player player = new Player();
                            player.Name = reader["PlayerName"].ToString();
                            player.Age = Convert.ToInt32(reader["PlayerAge"]);
                            player.Rating = Convert.ToInt32(reader["PlayerRating"]);
                            player.Team = reader["TeamName"].ToString();
                            player.MarketValue = Convert.ToInt32(reader["MarketValue"]);
                            player.AttemptsRemaining = 3;

                            kingstonFCPlayers.Add(player);
                        }
                    }
                }
            }
        }

        private Player GetRandomKingstonFCPlayer()
        {
            if (kingstonFCPlayers.Count == 0) return null;
            return kingstonFCPlayers[random.Next(kingstonFCPlayers.Count)];
        }

        private void DisplayPlayers()
        {
            if (randomPlayers.Count < 3)
            {
                MessageBox.Show("Not enough players in database", "Error");
                return;
            }

            // Player 1
            player1GroupBox.Text = randomPlayers[0].Name + $" ({randomPlayers[0].AttemptsRemaining})";
            player1AgeLabel.Text = $"Age: {randomPlayers[0].Age}";
            player1RatingLabel.Text = $"Rating: {randomPlayers[0].Rating}";
            player1TeamLabel.Text = $"Team: {randomPlayers[0].Team}";
            player1ValueLabel.Text = $"Value: €{randomPlayers[0].MarketValue:N0}";

            // Player 2
            player2GroupBox.Text = randomPlayers[1].Name + $" ({randomPlayers[1].AttemptsRemaining})";
            player2AgeLabel.Text = $"Age: {randomPlayers[1].Age}";
            player2RatingLabel.Text = $"Rating: {randomPlayers[1].Rating}";
            player2TeamLabel.Text = $"Team: {randomPlayers[1].Team}";
            player2ValueLabel.Text = $"Value: €{randomPlayers[1].MarketValue:N0}";

            // Player 3
            player3GroupBox.Text = randomPlayers[2].Name + $" ({randomPlayers[2].AttemptsRemaining})";
            player3AgeLabel.Text = $"Age: {randomPlayers[2].Age}";
            player3RatingLabel.Text = $"Rating: {randomPlayers[2].Rating}";
            player3TeamLabel.Text = $"Team: {randomPlayers[2].Team}";
            player3ValueLabel.Text = $"Value: €{randomPlayers[2].MarketValue:N0}";
        }

        private void SelectPlayer(int index)
        {
            if (index < 0 || index >= randomPlayers.Count) return;

            Player player = randomPlayers[index];

            if (player.AttemptsRemaining <= 0)
            {
                selectedPlayerLabel.Text = $"{player.Name} is unavailable!";
                selectedPlayerLabel.ForeColor = Color.Gray;
                OfferButton.Enabled = false;
                transferFeeNumericUpDown.Enabled = false;
                return;
            }

            ClearSelection();
            selectedPlayer = player;

            selectedPlayerLabel.Text = "Selected: " + selectedPlayer.Name;
            selectedPlayerLabel.ForeColor = Color.DarkGreen;

            GetSelectButton(index).BackColor = Color.LightGreen;

            transferFeeNumericUpDown.Enabled = true;
            OfferButton.Enabled = true;
            transferFeeNumericUpDown.Value = Math.Min(selectedPlayer.MarketValue, remainingBudget);
        }

        private void ClearSelection()
        {
            Player1SelectButton.BackColor = SystemColors.Control;
            Player2SelectButton.BackColor = SystemColors.Control;
            Player3SelectButton.BackColor = SystemColors.Control;

            selectedPlayer = null;
            selectedPlayerLabel.Text = "Selected: None";
            selectedPlayerLabel.ForeColor = Color.Black;

            OfferButton.Enabled = false;
            transferFeeNumericUpDown.Enabled = false;
        }

        private Button GetSelectButton(int index)
        {
            if (index == 0) return Player1SelectButton;
            if (index == 1) return Player2SelectButton;
            return Player3SelectButton;
        }

        private void OfferButton_Click(object sender, EventArgs e)
        {
            if (selectedPlayer == null) return;

            if (selectedPlayer.AttemptsRemaining <= 0)
            {
                selectedPlayerLabel.Text = selectedPlayer.Name + " is no longer available!";
                selectedPlayerLabel.ForeColor = Color.Gray;
                return;
            }

            decimal offeredFee = transferFeeNumericUpDown.Value;
            decimal minAccepted = CalculateMinimumAcceptedOffer(selectedPlayer);

            if (offeredFee < minAccepted || offeredFee > remainingBudget)
            {
                selectedPlayer.AttemptsRemaining--;

                if (selectedPlayer.AttemptsRemaining <= 0)
                {
                    selectedPlayerLabel.Text = selectedPlayer.Name + " is no longer available!";
                    selectedPlayerLabel.ForeColor = Color.Gray;
                    DisablePlayer(selectedPlayer);
                }
                else
                {
                    selectedPlayerLabel.Text = "Offer rejected! Attempts left: " + selectedPlayer.AttemptsRemaining;
                    selectedPlayerLabel.ForeColor = Color.Red;
                }

                DisplayPlayers();
                return;
            }

            // SUCCESSFUL TRANSFER
            remainingBudget -= offeredFee;
            UpdateBudgetDisplay();

            Player exchangedPlayer = GetRandomKingstonFCPlayer();
            ExecuteTransfer(selectedPlayer, exchangedPlayer);

            // SIMPLE SUCCESS MESSAGE (requested)
            selectedPlayerLabel.Text = "Transfer Successful: " + selectedPlayer.Name +
                                       " bought for €" + offeredFee.ToString("N0");
            selectedPlayerLabel.ForeColor = Color.Green;

            GetKingstonFCPlayers();
            GetRandomPlayers();
            DisplayPlayers();
            ClearSelection();
        }

        private decimal CalculateMinimumAcceptedOffer(Player player)
        {
            decimal minValue = player.MarketValue;
            decimal modifier = 0;

            if (player.Age < 22) modifier += 0.06m;
            if (player.Rating > 88) modifier += 0.06m;

            string[] topTeams = { "Manchester United", "Manchester City", "Chelsea", "Liverpool", "Arsenal" };
            foreach (string t in topTeams)
            {
                if (player.Team == t)
                {
                    modifier += 0.06m;
                    break;
                }
            }

            string[] bottomTeams = { "Millwall", "Burnley" };
            foreach (string t in bottomTeams)
            {
                if (player.Team == t)
                {
                    modifier -= 0.03m;
                    break;
                }
            }

            if (player.Age >= 31 || player.Rating < 80)
                modifier -= 0.15m;

            minValue = minValue * (1 + modifier);
            if (minValue < player.MarketValue * 0.5m)
                minValue = player.MarketValue * 0.5m;

            return Math.Round(minValue, 0);
        }

        private void DisablePlayer(Player player)
        {
            if (player == randomPlayers[0]) Player1SelectButton.Enabled = false;
            if (player == randomPlayers[1]) Player2SelectButton.Enabled = false;
            if (player == randomPlayers[2]) Player3SelectButton.Enabled = false;

            if (selectedPlayer == player)
            {
                OfferButton.Enabled = false;
                transferFeeNumericUpDown.Enabled = false;
            }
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
                        // Bought Player joins Kingston FC
                        string updateBought = @"UPDATE Teams SET TeamName=@BuyingClub WHERE PlayerName=@PlayerName";

                        using (SqlCommand cmd = new SqlCommand(updateBought, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BuyingClub", buyingClub);
                            cmd.Parameters.AddWithValue("@PlayerName", boughtPlayer.Name);
                            cmd.ExecuteNonQuery();
                        }

                        // Exchanged player goes to selling club
                        if (exchangedPlayer != null)
                        {
                            string updateExchanged = @"UPDATE Teams SET TeamName=@OldClub 
                                                       WHERE PlayerName=@ExchangedPlayer";

                            using (SqlCommand cmd2 = new SqlCommand(updateExchanged, connection, transaction))
                            {
                                cmd2.Parameters.AddWithValue("@OldClub", boughtPlayer.Team);
                                cmd2.Parameters.AddWithValue("@ExchangedPlayer", exchangedPlayer.Name);
                                cmd2.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Database error: " + ex.Message);
                    }
                }
            }
        }

        public class Player
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public int Rating { get; set; }
            public string Team { get; set; }
            public int MarketValue { get; set; }
            public int AttemptsRemaining { get; set; }
        }

        private void QuitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MainScreenButton_Click(object sender, EventArgs e)
        {
            MainScreen mainscreen = new MainScreen();
            mainscreen.Show();
            this.Hide();
        }
    }
}
