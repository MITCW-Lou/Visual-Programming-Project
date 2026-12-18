using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Services;

namespace VisualProgrammingProject.Modules.Module4.Forms;

public sealed class FrmAccessHistory : ModuleListForm
{
    private readonly AccessService service;
    private readonly AuthorizationService auth;
    private readonly ComboBox tenants = new() { Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label permission = new() { AutoSize = true, Padding = new Padding(6) };
    private readonly Label result = new() { Dock = DockStyle.Fill, Font = AppTheme.Font("Segoe UI", 17), Padding = new Padding(24), BackColor = Color.White };
    public FrmAccessHistory(AccessService service, AuthorizationService auth) : base("An ninh & ra vào — MÔ PHỎNG")
    {
        this.service = service; this.auth = auth;
        if (auth.IsAdmin)
        {
            foreach (var tenant in service.GetTenants()) tenants.Items.Add(new Choice(tenant.TenantId, tenant.DisplayName));
            if (tenants.Items.Count > 0) tenants.SelectedIndex = 0;
            Toolbar.Controls.Add(tenants);
            Toolbar.Controls.Add(Ui.Button("Cấp quyền", () => SetPermissionAsync(true)));
            Toolbar.Controls.Add(Ui.Button("Thu hồi quyền", () => SetPermissionAsync(false)));
            Toolbar.Controls.Add(Ui.Button("Làm mới", RefreshAsync));
            Toolbar.Controls.Add(Ui.Button("Chi tiết", DetailAsync));
            Column("Id", "Mã", 30); Column("TenantId", "TenantID", 50); Column("OccurredAt", "Thời gian", 100);
            Column("Result", "Xác thực", 110); Column("Door", "Cửa", 55); Column("Reason", "Diễn giải", 220);
            Grid.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || Grid.Rows[e.RowIndex].DataBoundItem is not AccessRow row) return;
                e.CellStyle!.ForeColor = row.Success ? Color.DarkGreen : Color.Firebrick;
            };
            tenants.SelectedIndexChanged += async (_, _) => await Ui.Run(this, RefreshAsync);
            Grid.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await Ui.Run(this, DetailAsync); };
        }
        else
        {
            Toolbar.Controls.Add(Ui.Button("Vân tay khớp → thử mở cửa", () => SimulateAsync(true)));
            Toolbar.Controls.Add(Ui.Button("Vân tay sai → thử mở cửa", () => SimulateAsync(false)));
            Toolbar.Controls.Add(Ui.Button("Kiểm tra quyền", RefreshAsync));
            Grid.Visible = false;
            ((TableLayoutPanel)Grid.Parent!).Controls.Add(result, 0, 2);
            result.Text = "Cửa mô phỏng đang khóa.\r\n\r\nChọn một tình huống xác thực phía trên.\r\nKhông kết nối thiết bị vân tay hoặc cửa thật.";
        }
        Toolbar.Controls.Add(permission);
        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
    }
    private int TenantId() => auth.IsAdmin ? Ui.Selected<int>(tenants) ?? throw new ArgumentException("Chọn cư dân.") : auth.RequireTenant();
    private async Task RefreshAsync()
    {
        var current = await service.GetPermissionAsync(TenantId());
        permission.Text = current?.IsGranted == true ? "Quyền hiện tại: ĐƯỢC PHÉP" : "Quyền hiện tại: KHÔNG ĐƯỢC PHÉP";
        if (auth.IsAdmin) Bind((await service.GetHistoryAsync()).Select(x => new AccessRow(x.Id, x.TenantId,
            DisplayText.Date(x.OccurredAt), DisplayText.Label(x.Result), x.DoorOpened ? "Mở (giả lập)" : "Khóa", x.Reason, x.DoorOpened)));
    }
    private async Task SetPermissionAsync(bool granted)
    {
        int id = TenantId();
        if (MessageBox.Show(this, $"{(granted ? "Cấp" : "Thu hồi")} quyền ra vào cho TenantID {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        await service.SetPermissionAsync(id, granted); await RefreshAsync();
    }
    private async Task SimulateAsync(bool matches)
    {
        // Reset first, so an unsuccessful operation cannot leave a stale success indicator.
        result.Text = "Đang kiểm tra — cửa mô phỏng khóa."; result.ForeColor = Color.Black;
        var log = await service.SimulateAsync(matches);
        result.ForeColor = log.DoorOpened ? Color.DarkGreen : Color.Firebrick;
        result.Text = $"{DisplayText.Label(log.Result)}\r\n\r\n{log.Reason}\r\n\r\n{DisplayText.Date(log.OccurredAt)}\r\nChỉ mô phỏng, không điều khiển thiết bị thật.";
        await RefreshAsync();
    }
    private async Task DetailAsync()
    {
        int id = SelectedId();
        var x = (await service.GetHistoryAsync()).Single(x => x.Id == id);
        Ui.Detail(this, "Chi tiết ra vào (mô phỏng)", $"#{x.Id} • UserID: {x.UserId} • TenantID: {x.TenantId}\r\n{DisplayText.Date(x.OccurredAt)}\r\n{DisplayText.Label(x.Result)}\r\n\r\n{x.Reason}");
    }
    private sealed record AccessRow(int Id, int TenantId, string OccurredAt, string Result, string Door, string Reason, bool Success);
}
