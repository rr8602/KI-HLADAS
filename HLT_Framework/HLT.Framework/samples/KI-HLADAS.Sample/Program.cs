using System;
using System.Windows.Forms;

namespace KI_HLADAS.Sample
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.Frm_MainFrame());
        }
    }
}
