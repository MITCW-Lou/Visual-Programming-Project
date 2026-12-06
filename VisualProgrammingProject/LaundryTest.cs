
using System;
using System.Windows.Forms;
using VisualProgrammingProject.Forms;

namespace VisualProgrammingProject
{
    internal static class LaundryTest
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new FrmLaundry());
        }
    }
}
