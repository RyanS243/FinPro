using FootballTransferApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using static FootballTransferApp.TeamOverviewForm;

namespace Finpro
{
    public partial class MainScreen : Form
    {
        private List<Player> myPlayers = new List<Player>();
        private const string userClub = "Kingston FC";
        private const string saveFile = "savegame.xml";
        public MainScreen()
        {
            InitializeComponent();
        }

        private void GoToTransferButton_Click(object sender, EventArgs e)
        {
            MainForm transferForm = new MainForm();
            transferForm.Show();
            this.Hide();
        }

        private void Matchsimbutton_Click(object sender, EventArgs e)
        {
            FixtureListForm fixtureListform = new FixtureListForm();    
            fixtureListform.Show();
            this.Hide();
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MainSaveGameButton_Click(object sender, EventArgs e)
        {
            SaveGame();
            MessageBox.Show("Game saved successfully!", "Save Game", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveGame()
        {
            var gameData = new GameData
            {
                TeamName = userClub,
                Players = myPlayers
            };

            XmlSerializer serializer = new XmlSerializer(typeof(GameData));
            using (FileStream fs = new FileStream(saveFile, FileMode.Create))
            {
                serializer.Serialize(fs, gameData);
            }
        }
    }
}
