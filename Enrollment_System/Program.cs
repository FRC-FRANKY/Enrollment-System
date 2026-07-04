using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAST_NA_JUD
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (sender, e) => {
                try { System.IO.File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "LAST_NA_JUD_exceptions.txt"), "ThreadException: " + e.Exception.ToString() + Environment.NewLine); } catch { }
            };
            AppDomain.CurrentDomain.UnhandledException += (sender, e) => {
                try { System.IO.File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "LAST_NA_JUD_exceptions.txt"), "UnhandledException: " + e.ExceptionObject.ToString() + Environment.NewLine); } catch { }
            };
            Application.Run(new Form1());
        }
    }
}
