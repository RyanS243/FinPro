using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FootballTransferApp
{
    //delete after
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
        private Panel successPanel;
        private Panel completionPanel;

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

            this.QuitButton.Click += QuitButton_Click;
            InitializePanels();
        }

        private void InitializePanels()
        {
            successPanel = new Panel();
            successPanel.Dock = DockStyle.Fill;
            successPanel.BackColor = Color.White;
            successPanel.Visible = false;
            this.Controls.Add(successPanel);

            completionPanel = new Panel();
            completionPanel.Dock = DockStyle.Fill;
            completionPanel.BackColor = Color.LightBlue;
            completionPanel.Visible = false;
            this.Controls.Add(completionPanel);
        }

        private void QuitButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to quit? Your progress will be saved?",
                "Quit Game", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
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
            int randomIndex = random.Next(kingstonFCPlayers.Count);
            return kingstonFCPlayers[randomIndex];
        }

        private void DisplayPlayers()
        {
            if (randomPlayers.Count < 3)
            {
                MessageBox.Show("Not enough players in database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            player1GroupBox.Text = randomPlayers[0].Name + $" ({randomPlayers[0].AttemptsRemaining})";
            player1AgeLabel.Text = $"Age: {randomPlayers[0].Age}";
            player1RatingLabel.Text = $"Rating: {randomPlayers[0].Rating}";
            player1TeamLabel.Text = $"Team: {randomPlayers[0].Team}";
            player1ValueLabel.Text = $"Value: €{randomPlayers[0].MarketValue:N0}";

            player2GroupBox.Text = randomPlayers[1].Name + $" ({randomPlayers[1].AttemptsRemaining})";
            player2AgeLabel.Text = $"Age: {randomPlayers[1].Age}";
            player2RatingLabel.Text = $"Rating: {randomPlayers[1].Rating}";
            player2TeamLabel.Text = $"Team: {randomPlayers[1].Team}";
            player2ValueLabel.Text = $"Value: €{randomPlayers[1].MarketValue:N0}";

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
            UpdateSelectedPlayerDisplay(index);
        }

        private void UpdateSelectedPlayerDisplay(int index)
        {
            selectedPlayerLabel.Text = $"Selected: {selectedPlayer.Name}";
            selectedPlayerLabel.ForeColor = Color.DarkGreen;

            Button selectedButton = GetSelectButton(index);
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
                case 0: return Player1SelectButton;
                case 1: return Player2SelectButton;
                case 2: return Player3SelectButton;
                default: throw new ArgumentOutOfRangeException();
            }
        }

        private void OfferButton_Click(object sender, EventArgs e)
        {
            if (selectedPlayer == null) return;

            if (selectedPlayer.AttemptsRemaining <= 0)
            {
                selectedPlayerLabel.Text = $"{selectedPlayer.Name} is no longer available!";
                selectedPlayerLabel.ForeColor = Color.Gray;
                OfferButton.Enabled = false;
                transferFeeNumericUpDown.Enabled = false;
                return;
            }

            decimal offeredFee = transferFeeNumericUpDown.Value;

            if (offeredFee < selectedPlayer.MarketValue || offeredFee > remainingBudget)
            {
                selectedPlayer.AttemptsRemaining--;
                if (selectedPlayer.AttemptsRemaining <= 0)
                {
                    selectedPlayerLabel.Text = $"{selectedPlayer.Name} is no longer available!";
                    selectedPlayerLabel.ForeColor = Color.Gray;
                    DisablePlayer(selectedPlayer);
                }
                else
                {
                    selectedPlayerLabel.Text = $"Offer rejected! Attempts left: {selectedPlayer.AttemptsRemaining}";
                    selectedPlayerLabel.ForeColor = Color.Red;
                }
                DisplayPlayers();
                return;
            }

            // Successful transfer
            remainingBudget -= offeredFee;
            UpdateBudgetDisplay();
            Player exchangedPlayer = GetRandomKingstonFCPlayer();
            ExecuteTransfer(selectedPlayer, exchangedPlayer);
            ShowTransferSuccessScreen(selectedPlayer, exchangedPlayer, offeredFee);
        }

        private void DisablePlayer(Player player)
        {
            if (player == randomPlayers[0]) Player1SelectButton.Enabled = false;
            else if (player == randomPlayers[1]) Player2SelectButton.Enabled = false;
            else if (player == randomPlayers[2]) Player3SelectButton.Enabled = false;

            if (selectedPlayer == player)
            {
                OfferButton.Enabled = false;
                transferFeeNumericUpDown.Enabled = false;
            }
        }

        private void ShowTransferSuccessScreen(Player boughtPlayer, Player exchangedPlayer, decimal offeredFee)
        {
            SetTransferScreenVisibility(false);

            successPanel.Controls.Clear();
            successPanel.Visible = true;
            successPanel.BringToFront();

            Label successLabel = new Label();
            successLabel.Text = $"Transfer Successful!\n{boughtPlayer.Name} joins {buyingClub} for €{offeredFee:N0}" +
                                (exchangedPlayer != null ? $"\n{exchangedPlayer.Name} moves to {boughtPlayer.Team}" : "");
            successLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            successLabel.ForeColor = Color.Green;
            successLabel.TextAlign = ContentAlignment.MiddleCenter;
            successLabel.Dock = DockStyle.Fill;
            successPanel.Controls.Add(successLabel);

            Panel buttonPanel = new Panel();
            buttonPanel.Size = new Size(450, 50);
            buttonPanel.Location = new Point(175, 400);
            buttonPanel.BackColor = Color.Transparent;
            successPanel.Controls.Add(buttonPanel);

            Button continueButton = new Button();
            continueButton.Text = "Continue Transferring";
            continueButton.Size = new Size(150, 40);
            continueButton.Location = new Point(0, 0);
            continueButton.Click += (s, e) => ReturnToTransferScreen();
            buttonPanel.Controls.Add(continueButton);

            Button newPlayersButton = new Button();
            newPlayersButton.Text = "Get New Players";
            newPlayersButton.Size = new Size(150, 40);
            newPlayersButton.Location = new Point(160, 0);
            newPlayersButton.Click += (s, e) =>
            {
                GetRandomPlayers();
                GetKingstonFCPlayers();
                DisplayPlayers();
                ReturnToTransferScreen();
            };
            buttonPanel.Controls.Add(newPlayersButton);

            Button mainMenuButton = new Button();
            mainMenuButton.Text = "Main Menu";
            mainMenuButton.Size = new Size(100, 40);
            mainMenuButton.Location = new Point(320, 0);
            mainMenuButton.Click += (s, e) => Application.Exit();
            buttonPanel.Controls.Add(mainMenuButton);
        }

        private void SetTransferScreenVisibility(bool visible)
        {
            player1GroupBox.Visible = visible;
            player2GroupBox.Visible = visible;
            player3GroupBox.Visible = visible;

            Player1SelectButton.Visible = visible;
            Player2SelectButton.Visible = visible;
            Player3SelectButton.Visible = visible;

            selectedPlayerLabel.Visible = visible;
            budgetLabel.Visible = visible;
            OfferButton.Visible = visible;
            transferFeeNumericUpDown.Visible = visible;
            QuitButton.Visible = visible;
        }

        private void ReturnToTransferScreen()
        {
            successPanel.Visible = false;
            completionPanel.Visible = false;
            SetTransferScreenVisibility(true);
            ClearSelection();
            DisplayPlayers();
            UpdateBudgetDisplay();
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
                        string updateBought = @"UPDATE Teams SET TeamName=@BuyingClub WHERE PlayerName=@PlayerName";
                        using (SqlCommand cmd = new SqlCommand(updateBought, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BuyingClub", buyingClub);
                            cmd.Parameters.AddWithValue("@PlayerName", boughtPlayer.Name);
                            cmd.ExecuteNonQuery();
                        }

                        if (exchangedPlayer != null)
                        {
                            string updateExchanged = @"UPDATE Teams SET TeamName=@SellingTeam WHERE PlayerName=@PlayerName";
                            using (SqlCommand cmd2 = new SqlCommand(updateExchanged, connection, transaction))
                            {
                                cmd2.Parameters.AddWithValue("@SellingTeam", boughtPlayer.Team);
                                cmd2.Parameters.AddWithValue("@PlayerName", exchangedPlayer.Name);
                                cmd2.ExecuteNonQuery();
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

        public class Player
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public int Rating { get; set; }
            public string Team { get; set; }
            public int MarketValue { get; set; }
            public int AttemptsRemaining { get; set; } = 3;
        }
    }
}
