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

public sealed class FrmNotifications : ModuleListForm
{
    private readonly Button btnTimKiem = Ui.CreateButton("Tìm / Làm mới");
    private readonly Button btnChiTiet = Ui.CreateButton("Xem chi tiết");
    private readonly Button btnThem = Ui.CreateButton("Thêm thông báo");
    private readonly Button btnSua = Ui.CreateButton("Sửa");
    private readonly Button btnXoa = Ui.CreateButton("Xóa");

    private readonly NotificationBUS bus;
    private readonly TextBox search = new() { Width = 230, PlaceholderText = "Tìm tiêu đề, nội dung...", AccessibleName = "Tìm thông báo" };
    private readonly ComboBox category = Ui.EnumBox<NotificationCategory>(true);
    public FrmNotifications(NotificationBUS bus, AuthorizationBUS auth) : base("Thông báo")
    {
        btnTimKiem.Click += btnTimKiem_Click;
        btnChiTiet.Click += btnChiTiet_Click;
        btnThem.Click += btnThem_Click;
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;

        this.bus = bus;
        Toolbar.Controls.Add(search); Toolbar.Controls.Add(category);
        Toolbar.Controls.Add(btnTimKiem);
        Toolbar.Controls.Add(btnChiTiet);
        if (auth.IsAdmin)
        {
            Toolbar.Controls.Add(btnThem);
            Toolbar.Controls.Add(btnSua);
            Toolbar.Controls.Add(btnXoa);
        }
        Column("Id", "Mã", 35); Column("Title", "Tiêu đề", 230); Column("Category", "Loại"); Column("UpdatedAt", "Cập nhật", 120);
        Shown += Form_Shown;
        category.SelectedIndexChanged += BoLoc_SelectedIndexChanged;
        Grid.CellDoubleClick += dgvDanhSach_CellDoubleClick;
    }
    private async Task RefreshAsync()
    {
        var danhSach = await bus.SearchAsync(search.Text, Ui.Selected<NotificationCategory>(category));
        DataTable dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("Title", typeof(string));
        dt.Columns.Add("Category", typeof(string));
        dt.Columns.Add("UpdatedAt", typeof(string));
        foreach (var x in danhSach)
        {
            dt.Rows.Add(x.Id, x.Title, DisplayText.Label(x.Category), DisplayText.Date(x.UpdatedAt));
        }
        Bind(dt);
    }
    private async Task EditAsync(int? id)
    {
        var item = id is null ? null : await bus.GetAsync(id.Value);
        using var edit = new EditorDialog(id is null ? "Thêm thông báo" : "Sửa thông báo");
        edit.TextField("title", "Tiêu đề", item?.Title ?? "");
        edit.EnumField("category", "Loại thông báo", item?.Category ?? NotificationCategory.General);
        edit.TextField("content", "Nội dung", item?.Content ?? "", true, 4000);
        edit.OnSave(() => bus.SaveAsync(LayDuLieuManHinh(edit, id)));
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task DeleteAsync()
    {
        var item = await bus.GetAsync(SelectedId());
        if (MessageBox.Show(this, $"Xóa thông báo “{item.Title}”?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        await bus.DeleteAsync(item.Id); await RefreshAsync();
    }
    private NotificationDTO LayDuLieuManHinh(EditorDialog edit, int? id)
    {
        return new NotificationDTO
        {
            Id = id ?? 0,
            Title = edit.Value("title"),
            Content = edit.Value("content"),
            Category = edit.EnumValue<NotificationCategory>("category")
        };
    }

    private async Task DetailAsync()
    {
        var x = await bus.GetAsync(SelectedId());
        Ui.Detail(this, "Chi tiết thông báo", $"{x.Title}\r\nLoại: {DisplayText.Label(x.Category)}\r\nTạo: {DisplayText.Date(x.CreatedAt)}\r\nCập nhật: {DisplayText.Date(x.UpdatedAt)}\r\n\r\n{x.Content}");
    }
    private async void btnTimKiem_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnTimKiem, RefreshAsync);
    }

    private async void btnChiTiet_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnChiTiet, DetailAsync);
    }

    private async void btnThem_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnThem, () => EditAsync(null));
    }

    private async void btnSua_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnSua, () => EditAsync(SelectedId()));
    }

    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnXoa, () => DeleteAsync());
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
