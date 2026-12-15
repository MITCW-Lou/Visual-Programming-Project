using System;
using System.Windows.Forms;
using VisualProgrammingProject.Forms;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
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

                Application.Run(new VisualProgrammingProject.Forms.FrmLogin());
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
