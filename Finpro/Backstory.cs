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
                Text = "Welcome to Kingston FC!\n\n" +
                       "The club is looking to rebuild after last season.\n" +
                       "Your mission is to scout the best players and strengthen the squad.\n" +
                       "Use your budget wisely, and be strategic in your transfers.\n\n" +
                       "Good luck!",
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
