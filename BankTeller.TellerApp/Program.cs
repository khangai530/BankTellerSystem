using BankTeller.TellerApp;
using System;
using System.Windows.Forms;

namespace BankTeller.Terminal
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}