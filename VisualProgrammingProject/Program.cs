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
        var preview = Preview.PreviewApplication.CreateAsync().GetAwaiter().GetResult();
        if (args.Contains("--demo-admin")) preview.Store.Login("admin", "Admin@123");
        Application.Run(new Preview.PreviewShell(preview));
    }
}
