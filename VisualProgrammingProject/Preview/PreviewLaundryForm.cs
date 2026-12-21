using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.GUI;

namespace VisualProgrammingProject.Preview;

public sealed class PreviewLaundryForm : ModuleListForm
{
    private readonly PreviewStore store;
    private readonly ComboBox view = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly ComboBox mode = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    public PreviewLaundryForm(PreviewStore store) : base("Máy giặt • Đặt máy • Hàng chờ • Lịch sử")
    {
        this.store = store; store.RequireUser();
        view.Items.AddRange(["Danh sách máy", "Lượt đặt / Lịch sử", "Hàng chờ"]); view.SelectedIndex = 0;
        mode.Items.AddRange(["Nhanh", "Thường", "Kỹ"]); mode.SelectedIndex = 1;
        Toolbar.Controls.Add(view); Toolbar.Controls.Add(Ui.Button("Làm mới", RefreshAsync));
        if (store.IsAdmin)
        {
            Toolbar.Controls.Add(Ui.Button("Thêm máy", () => EditMachineAsync(null)));
            Toolbar.Controls.Add(Ui.Button("Sửa / Bảo trì", () => { RequireView(0); return EditMachineAsync(SelectedId()); }));
            Toolbar.Controls.Add(Ui.Button("Xóa máy", DeleteMachineAsync));
        }
        else
        {
            Toolbar.Controls.Add(Ui.Button("Giữ máy (15 phút)", ReserveAsync));
            Toolbar.Controls.Add(mode); Toolbar.Controls.Add(Ui.Button("Bắt đầu giặt", StartAsync));
            Toolbar.Controls.Add(Ui.Button("Trả máy / Hoàn tất", () => FinishAsync(false)));
            Toolbar.Controls.Add(Ui.Button("Giặt tiếp", ContinueAsync));
            Toolbar.Controls.Add(Ui.Button("Hủy giữ chỗ", () => FinishAsync(true)));
            Toolbar.Controls.Add(Ui.Button("Vào hàng chờ", JoinAsync));
            Toolbar.Controls.Add(Ui.Button("Rời hàng chờ", LeaveAsync));
        }
        Toolbar.Controls.Add(Ui.Button("Thông báo giặt", MessagesAsync));
        // More commands than the other module lists: reserve enough height at high DPI.
        ((TableLayoutPanel)Toolbar.Parent!).RowStyles[1].Height = 160;
        view.SelectedIndexChanged += async (_, _) => await Ui.Run(this, RefreshAsync);
        Shown += async (_, _) => { await Ui.Run(this, RefreshAsync); timer.Start(); };
        timer.Tick += async (_, _) => await Ui.Run(this, () => { store.Tick(); return Task.CompletedTask; });
        Disposed += (_, _) => timer.Dispose();
    }
    private void RequireView(int index)
    {
        if (view.SelectedIndex != index) throw new ArgumentException("Chọn mục “" + view.Items[index] + "” trước khi thao tác.");
    }
    private Task RefreshAsync()
    {
        store.Reload(); store.RequireUser(); store.Tick(); Grid.Columns.Clear();
        if (view.SelectedIndex == 0)
        {
            Column("Id", "Mã", 35); Column("Name", "Tên máy"); Column("Status", "Trạng thái"); Column("Until", "Hạn giữ / Kết thúc dự kiến");
            Bind(store.Machines.Select(x => new { x.Id, x.Name, Status = store.MachineStatus(x.Id), Until = store.Washes.Find(w => w.MachineId == x.Id && PreviewStore.IsLive(w))?.Due.ToString("HH:mm:ss dd/MM/yyyy") ?? "—" }));
        }
        else if (view.SelectedIndex == 1)
        {
            Column("Id", "Mã", 35); Column("Tenant", "Người thuê"); Column("Machine", "Máy"); Column("Mode", "Chế độ", 65); Column("Status", "Trạng thái"); Column("Due", "Thời gian");
            Bind(store.Washes.Where(x => store.IsAdmin || x.TenantId == store.RequireTenant()).OrderByDescending(x => x.Id).Select(x => new
            {
                x.Id, Tenant = store.TenantName(x.TenantId), Machine = store.Machines.Single(m => m.Id == x.MachineId).Name,
                x.Mode, x.Status, Due = x.Due.ToString("HH:mm:ss dd/MM/yyyy"), Fee = x.Fee.ToString("N0") + " đ"
            }));
        }
        else
        {
            Column("Id", "Mã", 35); Column("Position", "Vị trí", 40); Column("Tenant", "Người thuê"); Column("Created", "Thời điểm vào hàng");
            Bind(store.Queue.OrderBy(x => x.Id).Select((x, i) => new { x.Id, x.TenantId, Position = i + 1, Tenant = store.TenantName(x.TenantId), Created = x.Created.ToString("HH:mm:ss dd/MM/yyyy") })
                .Where(x => store.IsAdmin || x.TenantId == store.RequireTenant()));
        }
        return Task.CompletedTask;
    }
    private async Task EditMachineAsync(int? id)
    {
        var old = store.Machines.Find(x => x.Id == id); using var edit = new EditorDialog("Thông tin máy giặt");
        edit.TextField("name", "Tên máy", old?.Name ?? ""); edit.ChoiceField("state", "Trạng thái", [new(0, "Hoạt động"), new(1, "Bảo trì")], old?.Maintenance == true ? 1 : 0);
        edit.OnSave(() => { store.SaveMachine(id, edit.Value("name"), edit.IdValue("state") == 1); return Task.CompletedTask; });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task DeleteMachineAsync()
    {
        RequireView(0); int id = SelectedId();
        if (MessageBox.Show(this, "Xóa máy đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        store.DeleteMachine(id); await RefreshAsync();
    }
    private async Task ReserveAsync()
    {
        RequireView(0); store.Reserve(SelectedId()); view.SelectedIndex = 1; await RefreshAsync();
    }
    private async Task StartAsync() { RequireView(1); store.StartWash(SelectedId(), mode.Text); await RefreshAsync(); }
    private async Task ContinueAsync() { RequireView(1); store.ContinueWash(SelectedId(), mode.Text); await RefreshAsync(); }
    private async Task FinishAsync(bool cancel)
    {
        RequireView(1); int id = SelectedId();
        if (MessageBox.Show(this, cancel ? "Hủy lượt giữ chỗ?" : "Hoàn tất và trả máy ngay (mô phỏng)?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        store.FinishWash(id, cancel); await RefreshAsync();
    }
    private async Task JoinAsync() { store.JoinQueue(); view.SelectedIndex = 2; await RefreshAsync(); }
    private async Task LeaveAsync() { store.LeaveQueue(); await RefreshAsync(); }
    private Task MessagesAsync()
    {
        var messages = store.Messages.Where(x => store.IsAdmin || x.TenantId == store.RequireTenant()).OrderByDescending(x => x.Created)
            .Select(x => $"{x.Created:HH:mm:ss dd/MM/yyyy} • {store.TenantName(x.TenantId)}\r\n{x.Text}");
        Ui.Detail(this, "Thông báo giặt", string.Join("\r\n\r\n", messages.DefaultIfEmpty("Chưa có thông báo giặt."))); return Task.CompletedTask;
    }
}
