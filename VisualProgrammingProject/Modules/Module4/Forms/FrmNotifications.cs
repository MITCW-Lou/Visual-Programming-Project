using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Services;

namespace VisualProgrammingProject.Modules.Module4.Forms;

public sealed class FrmNotifications : ModuleListForm
{
    private readonly NotificationService service;
    private readonly TextBox search = new() { Width = 230, PlaceholderText = "Tìm tiêu đề, nội dung...", AccessibleName = "Tìm thông báo" };
    private readonly ComboBox category = Ui.EnumBox<NotificationCategory>(true);
    public FrmNotifications(NotificationService service, AuthorizationService auth) : base("Thông báo")
    {
        this.service = service;
        Toolbar.Controls.Add(search); Toolbar.Controls.Add(category);
        Toolbar.Controls.Add(Ui.Button("Tìm / Làm mới", RefreshAsync));
        Toolbar.Controls.Add(Ui.Button("Xem chi tiết", DetailAsync));
        if (auth.IsAdmin)
        {
            Toolbar.Controls.Add(Ui.Button("Thêm thông báo", () => EditAsync(null)));
            Toolbar.Controls.Add(Ui.Button("Sửa", () => EditAsync(SelectedId())));
            Toolbar.Controls.Add(Ui.Button("Xóa", DeleteAsync));
        }
        Column("Id", "Mã", 35); Column("Title", "Tiêu đề", 230); Column("Category", "Loại"); Column("UpdatedAt", "Cập nhật", 120);
        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
        category.SelectedIndexChanged += async (_, _) => await Ui.Run(this, RefreshAsync);
        Grid.CellDoubleClick += async (_, e) => { if (e.RowIndex >= 0) await Ui.Run(this, DetailAsync); };
    }
    private async Task RefreshAsync() => Bind((await service.SearchAsync(search.Text, Ui.Selected<NotificationCategory>(category)))
        .Select(x => new { x.Id, x.Title, Category = DisplayText.Label(x.Category), UpdatedAt = DisplayText.Date(x.UpdatedAt) }));
    private async Task EditAsync(int? id)
    {
        var item = id is null ? null : await service.GetAsync(id.Value);
        using var edit = new EditorDialog(id is null ? "Thêm thông báo" : "Sửa thông báo");
        edit.TextField("title", "Tiêu đề", item?.Title ?? "");
        edit.EnumField("category", "Loại thông báo", item?.Category ?? NotificationCategory.General);
        edit.TextField("content", "Nội dung", item?.Content ?? "", true, 4000);
        edit.OnSave(() => service.SaveAsync(id, edit.Value("title"), edit.Value("content"), edit.EnumValue<NotificationCategory>("category")));
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task DeleteAsync()
    {
        var item = await service.GetAsync(SelectedId());
        if (MessageBox.Show(this, $"Xóa thông báo “{item.Title}”?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        await service.DeleteAsync(item.Id); await RefreshAsync();
    }
    private async Task DetailAsync()
    {
        var x = await service.GetAsync(SelectedId());
        Ui.Detail(this, "Chi tiết thông báo", $"{x.Title}\r\nLoại: {DisplayText.Label(x.Category)}\r\nTạo: {DisplayText.Date(x.CreatedAt)}\r\nCập nhật: {DisplayText.Date(x.UpdatedAt)}\r\n\r\n{x.Content}");
    }
}
