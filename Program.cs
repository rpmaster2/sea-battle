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
            AppSettings.Load();
            Loc.SetLanguage(AppSettings.Language);
            Ux.Init();
            Ux.ApplyTheme(AppSettings.Theme == "light");
            Application.Run(new MainForm());
        }
    }
}
