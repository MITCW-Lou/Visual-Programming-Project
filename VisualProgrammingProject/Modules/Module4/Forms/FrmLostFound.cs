using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Services;

namespace VisualProgrammingProject.Modules.Module4.Forms;

public sealed class FrmLostFound : ModuleListForm
{
    private readonly LostFoundService service;
    private readonly TextBox search = new() { Width = 240, PlaceholderText = "Tìm đồ vật, mô tả, địa điểm...", AccessibleName = "Tìm đồ thất lạc" };
    private readonly ComboBox type = Ui.EnumBox<LostFoundType>(true);
    public FrmLostFound(LostFoundService service, AuthorizationService auth) : base("Đồ thất lạc / nhặt được")
    {
        this.service = service;
        Toolbar.Controls.Add(search); Toolbar.Controls.Add(type);
        Toolbar.Controls.Add(Ui.Button("Tìm / Làm mới", RefreshAsync));
        Toolbar.Controls.Add(Ui.Button("Đăng tin", CreateAsync)); Toolbar.Controls.Add(Ui.Button("Xem chi tiết", DetailAsync));
        if (auth.IsAdmin) Toolbar.Controls.Add(Ui.Button("Cập nhật trạng thái", UpdateStatusAsync));
        Column("Id", "Mã", 30); Column("Title", "Tiêu đề", 150); Column("Type", "Loại", 90);
        Column("Location", "Địa điểm", 100); Column("Status", "Trạng thái", 130);
        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
        type.SelectedIndexChanged += async (_, _) => await Ui.Run(this, RefreshAsync);
        Grid.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await Ui.Run(this, DetailAsync); };
    }
    private async Task RefreshAsync() => Bind((await service.SearchAsync(search.Text, Ui.Selected<LostFoundType>(type)))
        .Select(x => new { x.Id, x.Title, Type = DisplayText.Label(x.Type), x.Location, Status = DisplayText.Label(x.Status) }));
    private async Task CreateAsync()
    {
        using var edit = new EditorDialog("Đăng tin đồ thất lạc / nhặt được");
        edit.TextField("title", "Tiêu đề"); edit.EnumField("type", "Loại tin", LostFoundType.Lost);
        edit.TextField("description", "Mô tả", multiline: true, max: 4000);
        edit.TextField("location", "Địa điểm"); edit.TextField("contact", "Thông tin liên hệ");
        edit.OnSave(async () => { await service.CreateAsync(edit.Value("title"), edit.Value("description"), edit.Value("location"), edit.Value("contact"), edit.EnumValue<LostFoundType>("type")); });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task UpdateStatusAsync()
    {
        var item = await service.GetAsync(SelectedId());
        using var edit = new EditorDialog($"Cập nhật tin #{item.Id}");
        edit.EnumField("status", "Trạng thái", item.Status);
        edit.OnSave(() => service.UpdateStatusAsync(item.Id, edit.EnumValue<LostFoundStatus>("status")));
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task DetailAsync()
    {
        var x = await service.GetAsync(SelectedId());
        Ui.Detail(this, "Chi tiết tin đăng", $"#{x.Id} — {x.Title}\r\nLoại: {DisplayText.Label(x.Type)}\r\nTrạng thái: {DisplayText.Label(x.Status)}\r\nĐịa điểm: {x.Location}\r\nLiên hệ: {x.Contact}\r\nNgày đăng: {DisplayText.Date(x.CreatedAt)}\r\nCập nhật: {DisplayText.Date(x.UpdatedAt)}\r\n\r\n{x.Description}");
    }
}
