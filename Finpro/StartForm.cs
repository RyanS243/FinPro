using System;
using System.Drawing;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace FootballTransferApp
{
    public partial class StartForm : Form
    {
        private const string saveFile = "savegame.xml";
        string connectionString = ConfigurationManager.ConnectionStrings["Database"].ConnectionString;

        public StartForm()
        {
            InitializeComponent();
            InitializeStartScreen();
        }

        private void InitializeStartScreen()
        {
            // Window setup
            this.Text = "Football Transfer App";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "⚽ Football Transfer App ⚽";
            titleLabel.Font = new Font("Arial", 28, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = false;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 140;
            this.Controls.Add(titleLabel);

            // New Game Button
            Button newGameButton = new Button();
            newGameButton.Text = "New Game";
            newGameButton.Font = new Font("Arial", 14, FontStyle.Bold);
            newGameButton.Size = new Size(220, 60);
            newGameButton.Location = new Point((this.ClientSize.Width - newGameButton.Width) / 2, 220);
            newGameButton.Click += NewGameButton_Click;
            this.Controls.Add(newGameButton);

            // Load Game Button
            Button loadGameButton = new Button();
            loadGameButton.Text = "Load Game";
            loadGameButton.Font = new Font("Arial", 14, FontStyle.Bold);
            loadGameButton.Size = new Size(220, 60);
            loadGameButton.Location = new Point((this.ClientSize.Width - loadGameButton.Width) / 2, 310);
            loadGameButton.Click += LoadGameButton_Click;
            this.Controls.Add(loadGameButton);

            // Quit Button
            Button quitButton = new Button();
            quitButton.Text = "Quit";
            quitButton.Font = new Font("Arial", 14, FontStyle.Bold);
            quitButton.Size = new Size(220, 60);
            quitButton.Location = new Point((this.ClientSize.Width - quitButton.Width) / 2, 400);
            quitButton.Click += QuitGameButton_Click ;
            this.Controls.Add(quitButton);
        }

        //  Start a brand new game
        private void NewGameButton_Click(object sender, EventArgs e)
        {
            TeamOverviewForm overviewForm = new TeamOverviewForm(isNewGame: true);
            overviewForm.Show();
            this.Hide();
        }

        //  Load existing saved game
        private void LoadGameButton_Click(object sender, EventArgs e)
        {
            if (!File.Exists(saveFile))
            {
                MessageBox.Show("No saved game found!", "Load Game", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TeamOverviewForm overviewForm = new TeamOverviewForm(isNewGame: false);
            overviewForm.Show();
            this.Hide();
        }

        // Quit game
        private void QuitGameButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
