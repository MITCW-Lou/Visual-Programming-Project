using VisualProgrammingProject.Modules.Module3;
using VisualProgrammingProject.Modules.Module3.Forms;
using VisualProgrammingProject.Modules.Module3.Helpers;

namespace VisualProgrammingProject;

public partial class Form1
{
    private readonly MockCurrentUserContext module3Context = new();
    private Module3Composition? module3;

    // Điểm khởi chạy demo Module 3; đặt vị trí tách biệt để tránh trùng khi gộp Module 4.
    private void InitializeModule3Launcher()
    {
        var open = new Button
        {
            Text = "Mở Module 3 - Quản lý Tài chính (Demo)",
            AutoSize = true,
            Location = new Point(24, 96),
            Padding = new Padding(12),
            AccessibleName = "Mở Module 3"
        };
        open.Click += async (_, _) =>
        {
            open.Enabled = false;
            try
            {
                module3 ??= await Module3Composition.CreateMockAsync(module3Context);
                using var demo = new FrmModule3Demo(module3, module3Context);
                demo.ShowDialog(this);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex);
                MessageBox.Show(this, "Không thể mở Module 3. Vui lòng thử lại.", "Module 3", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                open.Enabled = true;
            }
        };
        Controls.Add(open);
    }
}
