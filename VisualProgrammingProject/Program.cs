using System;
using System.Windows.Forms;
using VisualProgrammingProject.Forms;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            try
            {
                if (!Database.TestConnection())
                {
                    MessageBox.Show(
                        "Không thể kết nối SQL Server. Vui lòng kiểm tra Database.cs."
                    );
                    return;
                }

                Database.EnsureAdmin();

                Application.Run(new FrmLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khởi động chương trình: " + ex.Message
                );
            }
        }
    }
}