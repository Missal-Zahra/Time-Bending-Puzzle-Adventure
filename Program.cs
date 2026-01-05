using System;
using System.Windows.Forms;

namespace GameFrameWork
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MenuForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CRITICAL ERROR: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}", "Game Crash", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


