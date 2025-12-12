using System;
using System.Drawing;
using System.Windows.Forms;

namespace FootballTransferApp
{
    public partial class BackstoryForm : Form
    {
        public BackstoryForm()
        {

            InitializeBackstoryScreen();
        }

        private void InitializeBackstoryScreen()
        {
            this.Text = "Backstory";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightYellow;

            Label backstoryLabel = new Label
            {
                Text = "Welcome to Kingston FC.\n\n" +
                       "You are inheriting a team about to start a dynasty of football.\n" +
                       "However, despite the recent signings of Pogba and De Ligt, the loss of Andre Viera Almeida is a huge loss.\n" +
                       "Can you be the one to start the dynasty, or will you stop it from becoming reality.\n\n" +
                       "Make the right Transfers. Sign the right players. Make history.",
                Font = new Font("Arial", 14, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 400
            };
            this.Controls.Add(backstoryLabel);

            Button continueButton = new Button
            {
                Text = "Proceed to Transfers",
                Size = new Size(250, 60),
                Location = new Point((this.ClientSize.Width - 250) / 2, 450)
            };
            continueButton.Click += ContinueButton_Click;
            this.Controls.Add(continueButton);
        }

        private void ContinueButton_Click(object sender, EventArgs e)
        {
            // Open MainForm (transfer system)
            MainForm mainForm = new MainForm();
            mainForm.Show();
            this.Hide();
        }
    }
}
