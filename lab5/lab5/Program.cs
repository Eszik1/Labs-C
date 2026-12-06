using System;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace lab5
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            System.Windows.Forms.Application.Run(new MainForm(new RationService()));
        }
    }
}