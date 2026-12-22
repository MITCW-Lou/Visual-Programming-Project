using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.GUI;

namespace VisualProgrammingProject.Preview;

public sealed class PreviewRoomsForm : ModuleListForm
{
    private readonly PreviewStore store;
    private readonly TextBox search = new() { Width = 200, PlaceholderText = "Tên phòng..." };
    public PreviewRoomsForm(PreviewStore store) : base("Phòng trọ")
    {
        this.store = store; store.RequireUser();
        Toolbar.Controls.Add(search); Toolbar.Controls.Add(Ui.Button("Tìm / Làm mới", RefreshAsync));
        if (store.IsAdmin)
        {
            Toolbar.Controls.Add(Ui.Button("Thêm phòng", () => EditAsync(null)));
            Toolbar.Controls.Add(Ui.Button("Sửa phòng", () => EditAsync(SelectedId())));
            Toolbar.Controls.Add(Ui.Button("Xóa phòng", DeleteAsync));
        }
        Column("Id", "Mã", 40); Column("Name", "Phòng"); Column("Floor", "Tầng", 45); Column("Area", "m²", 45); Column("Price", "Giá / tháng"); Column("Capacity", "Sức chứa", 60); Column("Occupancy", "Đang thuê", 70); Column("Status", "Trạng thái");
        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
    }
    private Task RefreshAsync()
    {
        Bind(store.Rooms.Where(x => x.Name.Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase)).Select(x => new { x.Id, x.Name, x.Floor, x.Area, Price = x.Price.ToString("N0") + " đ", x.Capacity,
            Occupancy = store.Contracts.Count(c => c.RoomId == x.Id && c.Active && c.Start <= DateTime.Today && c.End >= DateTime.Today), Status = x.Maintenance ? "Bảo trì" : "Hoạt động" }));
        return Task.CompletedTask;
    }
    private Task EditAsync(int? id) => EditRoomAsync(id, this);
    internal async Task EditRoomAsync(int? id, IWin32Window owner)
    {
        var old = store.Rooms.Find(x => x.Id == id); using var edit = new EditorDialog("Thông tin phòng");
        edit.TextField("name", "Tên phòng", old?.Name ?? ""); edit.NumberField("price", "Giá / tháng", old?.Price ?? 3000000);
        edit.NumberField("capacity", "Sức chứa", old?.Capacity ?? 2, 20);
        edit.NumberField("floor", "Tầng", old?.Floor ?? 1, 100); edit.NumberField("area", "Diện tích (m²)", old?.Area ?? 20, 10000);
        edit.ChoiceField("state", "Trạng thái", [new(0, "Hoạt động"), new(1, "Bảo trì")], old?.Maintenance == true ? 1 : 0);
        edit.OnSave(() => { store.SaveRoom(id, edit.Value("name"), edit.NumberValue("price"), (int)edit.NumberValue("capacity"), edit.IdValue("state") == 1, (int)edit.NumberValue("floor"), edit.NumberValue("area")); return Task.CompletedTask; });
        if (edit.ShowDialog(owner) == DialogResult.OK) await RefreshAsync();
    }
    private async Task DeleteAsync()
    {
        int id = SelectedId();
        if (MessageBox.Show(this, "Xóa phòng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        store.DeleteRoom(id); await RefreshAsync();
    }
}

public sealed class PreviewTenantsForm : ModuleListForm
{
    private readonly PreviewStore store;
    private readonly TextBox search = new() { Width = 220, PlaceholderText = "Tên hoặc tài khoản..." };
    public PreviewTenantsForm(PreviewStore store) : base("Tài khoản & người thuê")
    {
        this.store = store; store.RequireAdmin();
        Toolbar.Controls.Add(search); Toolbar.Controls.Add(Ui.Button("Tìm / Làm mới", RefreshAsync));
        Toolbar.Controls.Add(Ui.Button("Tạo người thuê", () => EditAsync(null))); Toolbar.Controls.Add(Ui.Button("Sửa / Đổi mật khẩu", () => EditAsync(SelectedId())));
        Toolbar.Controls.Add(Ui.Button("Khóa / Mở khóa", ToggleAsync));
        Column("Id", "UserID", 45); Column("TenantId", "TenantID", 45); Column("Username", "Tài khoản"); Column("Name", "Họ tên", 130); Column("Phone", "Điện thoại"); Column("Email", "Email"); Column("Status", "Trạng thái");
        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
    }
    private Task RefreshAsync()
    {
        Bind(store.Accounts.Where(x => x.Role == "Tenant" && (x.Name.Contains(search.Text, StringComparison.OrdinalIgnoreCase) || x.Username.Contains(search.Text, StringComparison.OrdinalIgnoreCase)))
            .Select(x => new { Id = x.UserId, x.TenantId, x.Username, x.Name, x.Phone, x.Email, Status = x.Active ? "Hoạt động" : "Đã khóa" })); return Task.CompletedTask;
    }
    private async Task EditAsync(int? id)
    {
        var old = store.Accounts.Find(x => x.UserId == id); using var edit = new EditorDialog("Người thuê / tài khoản");
        edit.TextField("username", "Tên đăng nhập", old?.Username ?? ""); edit.TextField("name", "Họ tên", old?.Name ?? "");
        edit.PasswordField("password", old == null ? "Mật khẩu (>=6 ký tự)" : "Mật khẩu mới (trống: giữ)");
        edit.TextField("phone", "Điện thoại", old?.Phone ?? ""); edit.TextField("email", "Email", old?.Email ?? ""); edit.TextField("citizen", "CCCD", old?.CitizenId ?? "");
        edit.OnSave(() => { store.SaveTenant(id, edit.Value("username"), edit.Value("name"), edit.Value("password"), edit.Value("phone"), edit.Value("email"), edit.Value("citizen")); return Task.CompletedTask; });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task ToggleAsync()
    {
        int id = SelectedId();
        if (MessageBox.Show(this, "Đổi trạng thái hoạt động tài khoản đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        store.ToggleTenant(id); await RefreshAsync();
    }
}

public sealed class PreviewContractsForm : ModuleListForm
{
    private readonly PreviewStore store;
    public PreviewContractsForm(PreviewStore store) : base("Hợp đồng thuê phòng")
    {
        this.store = store; store.RequireUser(); Toolbar.Controls.Add(Ui.Button("Làm mới", RefreshAsync));
        if (store.UsesSql)
        {
            Toolbar.Controls.Add(Ui.Button("Chi tiết", DetailAsync));
            Toolbar.Controls.Add(Ui.Button("Xuất PDF", ExportAsync));
            if (!store.IsAdmin) Toolbar.Controls.Add(Ui.Button("Ký hợp đồng", SignAsync));
            ((TableLayoutPanel)Toolbar.Parent!).RowStyles[1].Height = 100;
        }
        if (store.IsAdmin)
        {
            Toolbar.Controls.Add(Ui.Button("Tạo hợp đồng", CreateAsync)); Toolbar.Controls.Add(Ui.Button("Gia hạn", ExtendAsync)); Toolbar.Controls.Add(Ui.Button("Kết thúc hợp đồng", EndAsync));
        }
        Column("Id", "Mã", 45); Column("Tenant", "Người thuê", 120); Column("Room", "Phòng", 50); Column("Start", "Từ ngày", 80); Column("End", "Đến ngày", 80); Column("Price", "Giá thuê", 90); Column("Status", "Trạng thái", 80);
        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
    }
    private Task RefreshAsync()
    {
        Bind(store.Contracts.Where(x => store.IsAdmin || x.TenantId == store.RequireTenant()).Select(x => new { x.Id, Tenant = store.TenantName(x.TenantId), Room = store.RoomName(x.RoomId),
            Start = x.Start.ToString("dd/MM/yyyy"), End = x.End.ToString("dd/MM/yyyy"), Price = x.Price.ToString("N0") + " đ", Status = !x.Active ? "Đã kết thúc" : x.End < DateTime.Today ? "Hết hạn" : x.Start > DateTime.Today ? "Chưa bắt đầu" : "Hiệu lực" }));
        return Task.CompletedTask;
    }
    private DTO.ContractDetailDTO SelectedContract()
    {
        int id = SelectedId();
        store.Reload();
        store.RequireUser();
        int? tenant = store.IsAdmin ? null : store.RequireTenant();
        return DAL.ContractDAL.GetDetail(id, tenant)
            ?? throw new InvalidOperationException("Không tìm thấy hợp đồng thuộc quyền truy cập của bạn.");
    }

    private Task DetailAsync()
    {
        using var dialog = new Forms.FrmContractDetail(SelectedContract());
        dialog.ShowDialog(this);
        return Task.CompletedTask;
    }

    private async Task SignAsync()
    {
        var contract = SelectedContract();
        store.RequireTenant();
        if (contract.SignatureStatus != "Pending" || contract.Status != "Active" || contract.EndDate < DateTime.Today)
            throw new InvalidOperationException("Chỉ có thể ký hợp đồng đang chờ ký, chưa kết thúc và chưa hết hạn.");
        using var dialog = new Forms.FrmContractSigning(contract.ContractID);
        if (dialog.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }

    private Task ExportAsync()
    {
        var contract = SelectedContract();
        using var save = new SaveFileDialog
        {
            Filter = "PDF (*.pdf)|*.pdf", DefaultExt = "pdf", OverwritePrompt = true,
            FileName = $"HopDong_{contract.ContractID}_{(contract.SignatureStatus == "Signed" ? "DaKy" : "ChuaKy")}.pdf"
        };
        if (save.ShowDialog(this) == DialogResult.OK)
        {
            new Services.ContractPdfService().Export(contract, save.FileName);
            if (MessageBox.Show(this, "Đã xuất PDF. Mở tệp ngay?", "Hợp đồng", MessageBoxButtons.YesNo) == DialogResult.Yes)
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(save.FileName) { UseShellExecute = true });
        }
        return Task.CompletedTask;
    }

    private async Task CreateAsync()
    {
        using var edit = new EditorDialog("Tạo hợp đồng thuê");
        edit.ChoiceField("tenant", "Người thuê", store.Accounts.Where(x => x.TenantId != null && x.Active).Select(x => new Choice(x.TenantId, x.Name)));
        edit.ChoiceField("room", "Phòng", store.Rooms.Where(x => !x.Maintenance).Select(x => new Choice(x.Id, x.Name)));
        edit.DateField("start", "Ngày bắt đầu", DateTime.Today); edit.DateField("end", "Ngày kết thúc", DateTime.Today.AddYears(1)); edit.NumberField("price", "Giá thuê thỏa thuận", 3000000);
        edit.OnSave(() => { store.AddContract(edit.IdValue("tenant"), edit.IdValue("room"), edit.DateValue("start"), edit.DateValue("end"), edit.NumberValue("price")); return Task.CompletedTask; });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task ExtendAsync()
    {
        var old = store.Contracts.Single(x => x.Id == SelectedId()); using var edit = new EditorDialog("Gia hạn hợp đồng");
        edit.DateField("end", "Ngày kết thúc mới", old.End.AddMonths(6));
        edit.OnSave(() => { store.ExtendContract(old.Id, edit.DateValue("end")); return Task.CompletedTask; });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task EndAsync()
    {
        int id = SelectedId(); if (MessageBox.Show(this, "Kết thúc hợp đồng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        store.EndContract(id); await RefreshAsync();
    }
}
