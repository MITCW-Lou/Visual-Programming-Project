using System;
using System.Windows.Forms;
using VisualProgrammingProject.Forms;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            try
            {
                // Chạy riêng Module 4 để học/test GUI -> BUS -> DAO, không cần SQL.
                if (args.Contains("--module4"))
                {
                    var context = new Modules.Module4.Helpers.MockCurrentUserContext();
                    var module = Modules.Module4.Module4Composition.CreateMockAsync(context).GetAwaiter().GetResult();
                    Application.Run(new Modules.Module4.GUI.FrmModule4Demo(module, context));
                    return;
                }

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
