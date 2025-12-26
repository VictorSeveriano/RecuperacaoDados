using System;
using System.Windows.Forms;
using RecuperacaoDados1; // Namespace do MainForm

namespace RecuperacaoDados1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}