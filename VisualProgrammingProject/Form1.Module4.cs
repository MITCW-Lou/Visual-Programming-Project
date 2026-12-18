using VisualProgrammingProject.Modules.Module4;
using VisualProgrammingProject.Modules.Module4.Forms;
using VisualProgrammingProject.Modules.Module4.Helpers;

namespace VisualProgrammingProject;

public partial class Form1
{
    private readonly MockCurrentUserContext module4Context = new();
    private Module4Composition? module4;

    // Minimal demo entry point; do not replace Module 1's future login/navigation.
    private void InitializeModule4Launcher()
    {
        var open = new Button
        {
            Text = "Mở Module 4 — Thông báo, Bảo trì & An ninh (Demo)",
            AutoSize = true, Location = new Point(24, 24), Padding = new Padding(12),
            AccessibleName = "Mở Module 4"
        };
        open.Click += async (_, _) =>
        {
            open.Enabled = false;
            try
            {
                module4 ??= await Module4Composition.CreateMockAsync(module4Context);
                using var demo = new FrmModule4Demo(module4, module4Context);
                demo.ShowDialog(this);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex);
                MessageBox.Show(this, "Không thể mở Module 4. Vui lòng thử lại.", "Module 4", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { open.Enabled = true; }
        };
        Controls.Add(open);
    }
}
