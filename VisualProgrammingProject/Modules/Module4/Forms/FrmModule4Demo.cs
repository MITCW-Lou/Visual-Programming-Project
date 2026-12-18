using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;

namespace VisualProgrammingProject.Modules.Module4.Forms;

// Temporary role switcher only. Production navigation uses the four forms directly.
public sealed class FrmModule4Demo : ThemedForm
{
    public FrmModule4Demo(Module4Composition module, MockCurrentUserContext context)
    {
        Text = "Module 4 — Thông báo, Bảo trì & An ninh";
        Size = new Size(860, 610); MinimumSize = new Size(740, 520);
        StartPosition = FormStartPosition.CenterParent; Font = AppTheme.Font("Segoe UI", 11);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28), ColumnCount = 1, RowCount = 5 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        layout.Controls.Add(new Label { Text = "Quản lý nhà trọ • Module 4", Font = AppTheme.Font("Segoe UI", 22, FontStyle.Bold), Dock = DockStyle.Fill }, 0, 0);
        layout.Controls.Add(new Label { Text = "CHẾ ĐỘ DEMO — dữ liệu chỉ lưu trong bộ nhớ.\r\nXác thực vân tay và mở cửa chỉ là mô phỏng, không kết nối thiết bị thật.", Dock = DockStyle.Fill, ForeColor = Color.DarkOrange }, 0, 1);
        var roles = new FlowLayoutPanel { Dock = DockStyle.Fill };
        var users = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 350 };
        foreach (var user in MockCurrentUserContext.Accounts) users.Items.Add(new Choice(user.UserId, user.DisplayName));
        Ui.Select(users, context.Current.UserId);
        roles.Controls.Add(new Label { Text = "Tài khoản mô phỏng:", AutoSize = true, Padding = new Padding(0, 5, 8, 0) }); roles.Controls.Add(users);
        layout.Controls.Add(roles, 0, 2);
        var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        void Add(string label, Func<Form> factory, int col, int row)
        {
            var button = Ui.Button(label, () => { using var form = factory(); form.ShowDialog(this); return Task.CompletedTask; });
            button.Dock = DockStyle.Fill; button.Margin = new Padding(6); actions.Controls.Add(button, col, row);
        }
        Add("Thông báo", () => new FrmNotifications(module.Notifications, module.Authorization), 0, 0);
        Add("Yêu cầu bảo trì", () => new FrmMaintenance(module.Maintenance, module.Authorization), 1, 0);
        Add("Đồ thất lạc / nhặt được", () => new FrmLostFound(module.LostFound, module.Authorization), 0, 1);
        Add("An ninh / Ra vào (mô phỏng)", () => new FrmAccessHistory(module.Access, module.Authorization), 1, 1);
        layout.Controls.Add(actions, 0, 3);
        var hint = new Label { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        void UpdateHint() => hint.Text = context.Current.Role == UserRole.Admin
            ? "Admin: quản lý thông báo, xử lý yêu cầu và tin đăng, cấp quyền và xem lịch sử."
            : "Tenant: đọc tin, gửi yêu cầu của mình, đăng đồ thất lạc và thử xác thực ra vào.";
        users.SelectedIndexChanged += (_, _) => { context.SwitchTo(Ui.Selected<int>(users)!.Value); UpdateHint(); };
        UpdateHint(); layout.Controls.Add(hint, 0, 4); Controls.Add(layout);
    }
}
