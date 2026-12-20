using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;

namespace VisualProgrammingProject.Modules.Module4.GUI;

// Temporary role switcher only. Production navigation uses the four forms directly.
public sealed class FrmModule4Demo : ThemedForm
{
    private readonly Module4Composition module;
    private readonly MockCurrentUserContext context;
    private readonly ComboBox users = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 350 };
    private readonly Label hint = new Label { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };

    public FrmModule4Demo(Module4Composition module, MockCurrentUserContext context)
    {
        this.module = module;
        this.context = context;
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
        foreach (var user in MockCurrentUserContext.Accounts) users.Items.Add(new Choice(user.UserId, user.DisplayName));
        Ui.Select(users, context.Current.UserId);
        roles.Controls.Add(new Label { Text = "Tài khoản mô phỏng:", AutoSize = true, Padding = new Padding(0, 5, 8, 0) }); roles.Controls.Add(users);
        layout.Controls.Add(roles, 0, 2);
        var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        Button btnThongBao = Ui.CreateButton("Thông báo");
        Button btnBaoTri = Ui.CreateButton("Yêu cầu bảo trì");
        Button btnThatLac = Ui.CreateButton("Đồ thất lạc / nhặt được");
        Button btnRaVao = Ui.CreateButton("An ninh / Ra vào (mô phỏng)");
        btnThongBao.Click += btnThongBao_Click;
        btnBaoTri.Click += btnBaoTri_Click;
        btnThatLac.Click += btnThatLac_Click;
        btnRaVao.Click += btnRaVao_Click;
        actions.Controls.Add(btnThongBao, 0, 0);
        actions.Controls.Add(btnBaoTri, 1, 0);
        actions.Controls.Add(btnThatLac, 0, 1);
        actions.Controls.Add(btnRaVao, 1, 1);
        foreach (Control button in actions.Controls)
        {
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(6);
        }
        layout.Controls.Add(actions, 0, 3);
        users.SelectedIndexChanged += users_SelectedIndexChanged;
        UpdateHint(); layout.Controls.Add(hint, 0, 4); Controls.Add(layout);
    }
    private void UpdateHint()
    {
        if (context.Current.Role == UserRole.Admin)
            hint.Text = "Admin: quản lý thông báo, xử lý yêu cầu và tin đăng, cấp quyền và xem lịch sử.";
        else
            hint.Text = "Tenant: đọc tin, gửi yêu cầu của mình, đăng đồ thất lạc và thử xác thực ra vào.";
    }
    private void users_SelectedIndexChanged(object? sender, EventArgs e)
    {
        int? userId = Ui.Selected<int>(users);
        if (userId == null) return;
        context.SwitchTo(userId.Value);
        UpdateHint();
    }
    private async void btnThongBao_Click(object? sender, EventArgs e)
    {
        await Ui.Run((Button)sender!, () =>
        {
            using var form = new FrmNotifications(module.Notifications, module.Authorization);
            form.ShowDialog(this);
            return Task.CompletedTask;
        });
    }
    private async void btnBaoTri_Click(object? sender, EventArgs e)
    {
        await Ui.Run((Button)sender!, () =>
        {
            using var form = new FrmMaintenance(module.Maintenance, module.Authorization);
            form.ShowDialog(this);
            return Task.CompletedTask;
        });
    }
    private async void btnThatLac_Click(object? sender, EventArgs e)
    {
        await Ui.Run((Button)sender!, () =>
        {
            using var form = new FrmLostFound(module.LostFound, module.Authorization);
            form.ShowDialog(this);
            return Task.CompletedTask;
        });
    }
    private async void btnRaVao_Click(object? sender, EventArgs e)
    {
        await Ui.Run((Button)sender!, () =>
        {
            using var form = new FrmAccessHistory(module.Access, module.Authorization);
            form.ShowDialog(this);
            return Task.CompletedTask;
        });
    }
}
