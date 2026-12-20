using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using System.Data;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.BUS;

namespace VisualProgrammingProject.Modules.Module4.GUI;

public sealed class FrmAccessHistory : ModuleListForm
{
    private readonly Button btnCapQuyen = Ui.CreateButton("Cấp quyền");
    private readonly Button btnThuHoi = Ui.CreateButton("Thu hồi quyền");
    private readonly Button btnLamMoi = Ui.CreateButton("Làm mới");
    private readonly Button btnChiTiet = Ui.CreateButton("Chi tiết");
    private readonly Button btnVanTayKhop = Ui.CreateButton("Vân tay khớp → thử mở cửa");
    private readonly Button btnVanTaySai = Ui.CreateButton("Vân tay sai → thử mở cửa");
    private readonly Button btnKiemTraQuyen = Ui.CreateButton("Kiểm tra quyền");

    private readonly AccessBUS bus;
    private readonly AuthorizationBUS auth;
    private readonly ComboBox tenants = new() { Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label permission = new() { AutoSize = true, Padding = new Padding(6) };
    private readonly Label result = new() { Dock = DockStyle.Fill, Font = AppTheme.Font("Segoe UI", 17), Padding = new Padding(24), BackColor = Color.White };
    public FrmAccessHistory(AccessBUS bus, AuthorizationBUS auth) : base("An ninh & ra vào — MÔ PHỎNG")
    {
        btnCapQuyen.Click += btnCapQuyen_Click;
        btnThuHoi.Click += btnThuHoi_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        btnChiTiet.Click += btnChiTiet_Click;
        btnVanTayKhop.Click += btnVanTayKhop_Click;
        btnVanTaySai.Click += btnVanTaySai_Click;
        btnKiemTraQuyen.Click += btnKiemTraQuyen_Click;

        this.bus = bus; this.auth = auth;
        if (auth.IsAdmin)
        {
            foreach (var tenant in bus.GetTenants()) tenants.Items.Add(new Choice(tenant.TenantId, tenant.DisplayName));
            if (tenants.Items.Count > 0) tenants.SelectedIndex = 0;
            Toolbar.Controls.Add(tenants);
            Toolbar.Controls.Add(btnCapQuyen);
            Toolbar.Controls.Add(btnThuHoi);
            Toolbar.Controls.Add(btnLamMoi);
            Toolbar.Controls.Add(btnChiTiet);
            Column("Id", "Mã", 30); Column("TenantId", "TenantID", 50); Column("OccurredAt", "Thời gian", 100);
            Column("Result", "Xác thực", 110); Column("Door", "Cửa", 55); Column("Reason", "Diễn giải", 220);
            Grid.CellFormatting += dgvDanhSach_CellFormatting;
            tenants.SelectedIndexChanged += BoLoc_SelectedIndexChanged;
            Grid.CellDoubleClick += dgvDanhSach_CellDoubleClick;
        }
        else
        {
            Toolbar.Controls.Add(btnVanTayKhop);
            Toolbar.Controls.Add(btnVanTaySai);
            Toolbar.Controls.Add(btnKiemTraQuyen);
            Grid.Visible = false;
            ((TableLayoutPanel)Grid.Parent!).Controls.Add(result, 0, 2);
            result.Text = "Cửa mô phỏng đang khóa.\r\n\r\nChọn một tình huống xác thực phía trên.\r\nKhông kết nối thiết bị vân tay hoặc cửa thật.";
        }
        Toolbar.Controls.Add(permission);
        Shown += Form_Shown;
    }
    private int TenantId() => auth.IsAdmin ? Ui.Selected<int>(tenants) ?? throw new ArgumentException("Chọn cư dân.") : auth.RequireTenant();
    private async Task RefreshAsync()
    {
        var current = await bus.GetPermissionAsync(TenantId());
        permission.Text = current?.IsGranted == true ? "Quyền hiện tại: ĐƯỢC PHÉP" : "Quyền hiện tại: KHÔNG ĐƯỢC PHÉP";
        if (!auth.IsAdmin) return;
        DataTable dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("TenantId", typeof(int));
        dt.Columns.Add("OccurredAt", typeof(string));
        dt.Columns.Add("Result", typeof(string));
        dt.Columns.Add("Door", typeof(string));
        dt.Columns.Add("Reason", typeof(string));
        dt.Columns.Add("Success", typeof(bool));
        foreach (var x in await bus.GetHistoryAsync())
        {
            dt.Rows.Add(x.Id, x.TenantId, DisplayText.Date(x.OccurredAt),
                DisplayText.Label(x.Result), x.DoorOpened ? "Mở (giả lập)" : "Khóa", x.Reason, x.DoorOpened);
        }
        Bind(dt);
    }
    private async Task SetPermissionAsync(bool granted)
    {
        int id = TenantId();
        if (MessageBox.Show(this, $"{(granted ? "Cấp" : "Thu hồi")} quyền ra vào cho TenantID {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        await bus.SetPermissionAsync(id, granted); await RefreshAsync();
    }
    private async Task SimulateAsync(bool matches)
    {
        // Reset first, so an unsuccessful operation cannot leave a stale success indicator.
        result.Text = "Đang kiểm tra — cửa mô phỏng khóa."; result.ForeColor = Color.Black;
        var log = await bus.SimulateAsync(matches);
        result.ForeColor = log.DoorOpened ? Color.DarkGreen : Color.Firebrick;
        result.Text = $"{DisplayText.Label(log.Result)}\r\n\r\n{log.Reason}\r\n\r\n{DisplayText.Date(log.OccurredAt)}\r\nChỉ mô phỏng, không điều khiển thiết bị thật.";
        await RefreshAsync();
    }
    private async Task DetailAsync()
    {
        int id = SelectedId();
        var x = (await bus.GetHistoryAsync()).Single(x => x.Id == id);
        Ui.Detail(this, "Chi tiết ra vào (mô phỏng)", $"#{x.Id} • UserID: {x.UserId} • TenantID: {x.TenantId}\r\n{DisplayText.Date(x.OccurredAt)}\r\n{DisplayText.Label(x.Result)}\r\n\r\n{x.Reason}");
    }
    private void dgvDanhSach_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = Grid.Rows[e.RowIndex].DataBoundItem as DataRowView;
        if (row == null) return;
        bool success = Convert.ToBoolean(row["Success"]);
        e.CellStyle!.ForeColor = success ? Color.DarkGreen : Color.Firebrick;
    }
    private async void btnCapQuyen_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnCapQuyen, () => SetPermissionAsync(true));
    }

    private async void btnThuHoi_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnThuHoi, () => SetPermissionAsync(false));
    }

    private async void btnLamMoi_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnLamMoi, RefreshAsync);
    }

    private async void btnChiTiet_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnChiTiet, DetailAsync);
    }

    private async void btnVanTayKhop_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnVanTayKhop, () => SimulateAsync(true));
    }

    private async void btnVanTaySai_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnVanTaySai, () => SimulateAsync(false));
    }

    private async void btnKiemTraQuyen_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnKiemTraQuyen, RefreshAsync);
    }

    private async void Form_Shown(object? sender, EventArgs e)
    {
        await Ui.Run(this, RefreshAsync);
    }

    private async void BoLoc_SelectedIndexChanged(object? sender, EventArgs e)
    {
        await Ui.Run(this, RefreshAsync);
    }

    private async void dgvDanhSach_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await Ui.Run(this, DetailAsync);
    }

}
