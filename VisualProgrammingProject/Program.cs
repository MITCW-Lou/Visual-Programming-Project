namespace VisualProgrammingProject;
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--module4"))
        {
            var context = new Modules.Module4.Helpers.MockCurrentUserContext();
            var module = Modules.Module4.Module4Composition.CreateMockAsync(context).GetAwaiter().GetResult();
            Application.Run(new Modules.Module4.GUI.FrmModule4Demo(module, context));
            return;
        }
        try
        {
            var app = Preview.PreviewApplication.CreateSql();
            Application.Run(new Preview.PreviewShell(app));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kiểm tra SMARTSTAY_SQL_CONNECTION và UpgradeSmartStay.sql.\n" + ex.Message,
                "SmartStay", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
