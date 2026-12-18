using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Services;

namespace VisualProgrammingProject.Modules.Module4.Forms;

public sealed class FrmMaintenance : ModuleListForm
{
    private readonly MaintenanceService service;
    private readonly ComboBox status = Ui.EnumBox<MaintenanceStatus>(true);
    public FrmMaintenance(MaintenanceService service, AuthorizationService auth) : base("Yêu cầu bảo trì")
    {
        this.service = service;
        Toolbar.Controls.Add(status); Toolbar.Controls.Add(Ui.Button("Làm mới", RefreshAsync));
        Toolbar.Controls.Add(Ui.Button("Xem chi tiết", DetailAsync));
        Toolbar.Controls.Add(auth.IsAdmin ? Ui.Button("Xử lý yêu cầu", ProcessAsync) : Ui.Button("Gửi yêu cầu", CreateAsync));
        Toolbar.Controls.Add(new Label { Text = auth.IsAdmin ? "Admin: xem và xử lý mọi yêu cầu" : "Tenant: chỉ hiển thị yêu cầu của bạn", AutoSize = true, Padding = new Padding(6) });
        Column("Id", "Mã", 30); Column("Room", "Phòng", 50); Column("Title", "Tiêu đề", 170);
        Column("Status", "Trạng thái", 100); Column("CreatedAt", "Ngày gửi", 100);
        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
        status.SelectedIndexChanged += async (_, _) => await Ui.Run(this, RefreshAsync);
        Grid.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await Ui.Run(this, DetailAsync); };
    }
    private async Task RefreshAsync() => Bind((await service.SearchAsync(Ui.Selected<MaintenanceStatus>(status)))
        .Select(x => new { x.Id, x.Room, x.Title, Status = DisplayText.Label(x.Status), CreatedAt = DisplayText.Date(x.CreatedAt) }));
    private async Task CreateAsync()
    {
        using var edit = new EditorDialog("Gửi yêu cầu bảo trì");
        edit.TextField("room", "Phòng", max: 50); edit.TextField("title", "Tiêu đề");
        edit.TextField("description", "Mô tả sự cố", multiline: true, max: 4000);
        edit.OnSave(async () => { await service.CreateAsync(edit.Value("room"), edit.Value("title"), edit.Value("description")); });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task ProcessAsync()
    {
        var item = await service.GetAsync(SelectedId());
        using var edit = new EditorDialog($"Xử lý #{item.Id} — {item.Title}");
        edit.EnumField("status", "Trạng thái", item.Status);
        edit.TextField("notes", "Ghi chú xử lý", item.ProcessingNotes, true, 4000);
        edit.OnSave(() => service.ProcessAsync(item.Id, edit.EnumValue<MaintenanceStatus>("status"), edit.Value("notes")));
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task DetailAsync()
    {
        var x = await service.GetAsync(SelectedId());
        Ui.Detail(this, "Chi tiết yêu cầu", $"#{x.Id} — {x.Title}\r\nPhòng: {x.Room} • TenantID: {x.TenantId}\r\nTrạng thái: {DisplayText.Label(x.Status)}\r\nGửi: {DisplayText.Date(x.CreatedAt)}\r\nCập nhật: {DisplayText.Date(x.UpdatedAt)}\r\n\r\n{x.Description}\r\n\r\nGhi chú xử lý:\r\n{x.ProcessingNotes}");
    }
}
