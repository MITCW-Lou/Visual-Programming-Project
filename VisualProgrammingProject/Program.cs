namespace VisualProgrammingProject;
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var preview = Preview.PreviewApplication.CreateAsync().GetAwaiter().GetResult();
        if (args.Contains("--demo-admin")) preview.Store.Login("admin", "Admin@123");
        Application.Run(new Preview.PreviewShell(preview));
    }
}
