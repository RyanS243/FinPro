using System;
using System.Drawing;
using System.Windows.Forms;

namespace FootballTransferApp
{
    public partial class MainMenuForm : Form
    {
        // Reference to the transfer form
        private MainForm transferForm;

        // UI Controls
        private Button startButton;
        private Button exitButton;
        private Label titleLabel;
        private Label subtitleLabel;

        public MainMenuForm()
        {
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            // Form setup
            this.Text = "Premier Manager";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title Label - Premier Manager
            titleLabel = new Label();
            titleLabel.Text = "PREMIER MANAGER";
            titleLabel.Font = new Font("Arial", 28, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(280, 100);
            this.Controls.Add(titleLabel);

            // Subtitle Label
            subtitleLabel = new Label();
            subtitleLabel.Text = "Football Transfer Management";
            subtitleLabel.Font = new Font("Arial", 14, FontStyle.Italic);
            subtitleLabel.ForeColor = Color.DarkSlateGray;
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(300, 150);
            this.Controls.Add(subtitleLabel);

            // Start Button
            startButton = new Button();
            startButton.Text = "Start Transfer Market";
            startButton.Size = new Size(250, 60);
            startButton.Location = new Point(275, 220);
            startButton.Font = new Font("Arial", 14, FontStyle.Bold);
            startButton.BackColor = Color.LightGreen;
            startButton.ForeColor = Color.DarkGreen;
            startButton.FlatStyle = FlatStyle.Flat;
            startButton.FlatAppearance.BorderSize = 2;
            startButton.FlatAppearance.BorderColor = Color.DarkGreen;
            startButton.Click += StartButton_Click;
            this.Controls.Add(startButton);

            // Exit Button
            exitButton = new Button();
            exitButton.Text = "Exit Game";
            exitButton.Size = new Size(250, 60);
            exitButton.Location = new Point(275, 300);
            exitButton.Font = new Font("Arial", 14, FontStyle.Bold);
            exitButton.BackColor = Color.LightCoral;
            exitButton.ForeColor = Color.DarkRed;
            exitButton.FlatStyle = FlatStyle.Flat;
            exitButton.FlatAppearance.BorderSize = 2;
            exitButton.FlatAppearance.BorderColor = Color.DarkRed;
            exitButton.Click += ExitButton_Click;
            this.Controls.Add(exitButton);

            // Football decoration
            Label decorationLabel = new Label();
            decorationLabel.Text = "⚽";
            decorationLabel.Font = new Font("Arial", 48);
            decorationLabel.AutoSize = true;
            decorationLabel.Location = new Point(360, 30);
            this.Controls.Add(decorationLabel);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            // Create the transfer form if it doesn't exist
            if (transferForm == null || transferForm.IsDisposed)
            {
                transferForm = new MainForm(this);
            }

            // Hide main menu and show transfer form
            this.Hide();
            transferForm.Show();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit Premier Manager?",
                "Exit Premier Manager",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Public property to set transfer form reference
        public MainForm TransferForm
        {
            set { transferForm = value; }
        }

        // Keyboard shortcuts
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.S)
            {
                StartButton_Click(this, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.X)
            {
                ExitButton_Click(this, EventArgs.Empty);
            }
        }
    }
}