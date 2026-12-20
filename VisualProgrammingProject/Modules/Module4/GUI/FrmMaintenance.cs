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

public sealed class FrmMaintenance : ModuleListForm
{
    private readonly Button btnLamMoi = Ui.CreateButton("Làm mới");
    private readonly Button btnChiTiet = Ui.CreateButton("Xem chi tiết");
    private readonly Button btnXuLy = Ui.CreateButton("Xử lý yêu cầu");
    private readonly Button btnGuiYeuCau = Ui.CreateButton("Gửi yêu cầu");

    private readonly MaintenanceBUS bus;
    private readonly ComboBox status = Ui.EnumBox<MaintenanceStatus>(true);
    public FrmMaintenance(MaintenanceBUS bus, AuthorizationBUS auth) : base("Yêu cầu bảo trì")
    {
        btnLamMoi.Click += btnLamMoi_Click;
        btnChiTiet.Click += btnChiTiet_Click;
        btnXuLy.Click += btnXuLy_Click;
        btnGuiYeuCau.Click += btnGuiYeuCau_Click;

        this.bus = bus;
        Toolbar.Controls.Add(status); Toolbar.Controls.Add(btnLamMoi);
        Toolbar.Controls.Add(btnChiTiet);
        Toolbar.Controls.Add(auth.IsAdmin ? btnXuLy : btnGuiYeuCau);
        Toolbar.Controls.Add(new Label { Text = auth.IsAdmin ? "Admin: xem và xử lý mọi yêu cầu" : "Tenant: chỉ hiển thị yêu cầu của bạn", AutoSize = true, Padding = new Padding(6) });
        Column("Id", "Mã", 30); Column("Room", "Phòng", 50); Column("Title", "Tiêu đề", 170);
        Column("Status", "Trạng thái", 100); Column("CreatedAt", "Ngày gửi", 100);
        Shown += Form_Shown;
        status.SelectedIndexChanged += BoLoc_SelectedIndexChanged;
        Grid.CellDoubleClick += dgvDanhSach_CellDoubleClick;
    }
    private async Task RefreshAsync()
    {
        var danhSach = await bus.SearchAsync(Ui.Selected<MaintenanceStatus>(status));
        DataTable dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("Room", typeof(string));
        dt.Columns.Add("Title", typeof(string));
        dt.Columns.Add("Status", typeof(string));
        dt.Columns.Add("CreatedAt", typeof(string));
        foreach (var x in danhSach)
        {
            dt.Rows.Add(x.Id, x.Room, x.Title, DisplayText.Label(x.Status), DisplayText.Date(x.CreatedAt));
        }
        Bind(dt);
    }
    private async Task CreateAsync()
    {
        using var edit = new EditorDialog("Gửi yêu cầu bảo trì");
        edit.TextField("room", "Phòng", max: 50); edit.TextField("title", "Tiêu đề");
        edit.TextField("description", "Mô tả sự cố", multiline: true, max: 4000);
        edit.OnSave(async () => { await bus.CreateAsync(LayDuLieuManHinh(edit)); });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task ProcessAsync()
    {
        var item = await bus.GetAsync(SelectedId());
        using var edit = new EditorDialog($"Xử lý #{item.Id} — {item.Title}");
        edit.EnumField("status", "Trạng thái", item.Status);
        edit.TextField("notes", "Ghi chú xử lý", item.ProcessingNotes, true, 4000);
        edit.OnSave(() => bus.ProcessAsync(item.Id, edit.EnumValue<MaintenanceStatus>("status"), edit.Value("notes")));
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private MaintenanceRequestDTO LayDuLieuManHinh(EditorDialog edit)
    {
        return new MaintenanceRequestDTO
        {
            Room = edit.Value("room"),
            Title = edit.Value("title"),
            Description = edit.Value("description")
        };
    }

    private async Task DetailAsync()
    {
        var x = await bus.GetAsync(SelectedId());
        Ui.Detail(this, "Chi tiết yêu cầu", $"#{x.Id} — {x.Title}\r\nPhòng: {x.Room} • TenantID: {x.TenantId}\r\nTrạng thái: {DisplayText.Label(x.Status)}\r\nGửi: {DisplayText.Date(x.CreatedAt)}\r\nCập nhật: {DisplayText.Date(x.UpdatedAt)}\r\n\r\n{x.Description}\r\n\r\nGhi chú xử lý:\r\n{x.ProcessingNotes}");
    }
    private async void btnLamMoi_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnLamMoi, RefreshAsync);
    }

    private async void btnChiTiet_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnChiTiet, DetailAsync);
    }

    private async void btnXuLy_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnXuLy, ProcessAsync);
    }

    private async void btnGuiYeuCau_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnGuiYeuCau, CreateAsync);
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
