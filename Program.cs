using System;
using System.Windows.Forms;

namespace SeaBattle
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Ux.Init();
            Application.Run(new MainForm());
        }
    }
}
