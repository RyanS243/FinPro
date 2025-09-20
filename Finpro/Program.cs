using System;
using System.Windows.Forms;

namespace FootballTransferApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start with StartForm, not MainForm
            Application.Run(new StartForm());
        }
    }
}
