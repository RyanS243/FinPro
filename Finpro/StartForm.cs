using System;
using System.Drawing;
using System.Windows.Forms;

namespace FootballTransferApp
{
    public partial class StartForm : Form
    {
        private Button startButton;
        private Button quitButton;

        public StartForm()
        {
            InitializeComponent();
            InitializeStartScreen();
        }

        private void InitializeStartScreen()
        {
            this.Text = "Football Transfer App";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;

            Label titleLabel = new Label();
            titleLabel.Text = "⚽ Football Transfer App ⚽";
            titleLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = false;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 120;
            this.Controls.Add(titleLabel);

            // Start Game Button
            startButton = new Button();
            startButton.Text = "Start Game";
            startButton.Font = new Font("Arial", 14, FontStyle.Bold);
            startButton.Size = new Size(200, 60);
            startButton.Location = new Point((this.ClientSize.Width - startButton.Width) / 2, 250);
            startButton.Anchor = AnchorStyles.None;
            startButton.Click += StartButton_Click;
            this.Controls.Add(startButton);

            // Quit Button
            quitButton = new Button();
            quitButton.Text = "Quit";
            quitButton.Font = new Font("Arial", 14, FontStyle.Bold);
            quitButton.Size = new Size(200, 60);
            quitButton.Location = new Point((this.ClientSize.Width - quitButton.Width) / 2, 330);
            quitButton.Anchor = AnchorStyles.None;
            quitButton.Click += (s, e) => Application.Exit();
            this.Controls.Add(quitButton);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            // Hide start form and open MainForm
            this.Hide();
            MainForm transferForm = new MainForm();
            transferForm.FormClosed += (s, args) => this.Close(); // closes app when MainForm is closed
            transferForm.Show();
        }
    }
}
