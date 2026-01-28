using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace FootballTransferApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // CRITICAL FIX: Get the ACTUAL executable location
            string exePath = Assembly.GetExecutingAssembly().Location;
            string exeDirectory = Path.GetDirectoryName(exePath);

            // Set DataDirectory to where the EXE actually is
            AppDomain.CurrentDomain.SetData("DataDirectory", exeDirectory);

            // Debug: Show actual paths
            string dbPath = Path.Combine(exeDirectory, "Database.mdf");
            MessageBox.Show($"EXE Location: {exePath}\n" +
                          $"DataDirectory: {exeDirectory}\n" +
                          $"Looking for DB at: {dbPath}\n" +
                          $"DB File Exists: {File.Exists(dbPath)}",
                          "Actual Path Debug");

            // Check if database exists
            if (!File.Exists(dbPath))
            {
                MessageBox.Show($"Database file not found!\n\n" +
                               $"Expected location: {dbPath}\n\n" +
                               $"Make sure Database.mdf is in the same folder as:\n{Path.GetFileName(exePath)}",
                               "Database Missing",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new StartForm());
        }
    }
}