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

public sealed class FrmLostFound : ModuleListForm
{
    private readonly Button btnTimKiem = Ui.CreateButton("Tìm / Làm mới");
    private readonly Button btnDangTin = Ui.CreateButton("Đăng tin");
    private readonly Button btnChiTiet = Ui.CreateButton("Xem chi tiết");
    private readonly Button btnCapNhat = Ui.CreateButton("Cập nhật trạng thái");

    private readonly LostFoundBUS bus;
    private readonly TextBox search = new() { Width = 240, PlaceholderText = "Tìm đồ vật, mô tả, địa điểm...", AccessibleName = "Tìm đồ thất lạc" };
    private readonly ComboBox type = Ui.EnumBox<LostFoundType>(true);
    public FrmLostFound(LostFoundBUS bus, AuthorizationBUS auth) : base("Đồ thất lạc / nhặt được")
    {
        btnTimKiem.Click += btnTimKiem_Click;
        btnDangTin.Click += btnDangTin_Click;
        btnChiTiet.Click += btnChiTiet_Click;
        btnCapNhat.Click += btnCapNhat_Click;

        this.bus = bus;
        Toolbar.Controls.Add(search); Toolbar.Controls.Add(type);
        Toolbar.Controls.Add(btnTimKiem);
        Toolbar.Controls.Add(btnDangTin); Toolbar.Controls.Add(btnChiTiet);
        if (auth.IsAdmin) Toolbar.Controls.Add(btnCapNhat);
        Column("Id", "Mã", 30); Column("Title", "Tiêu đề", 150); Column("Type", "Loại", 90);
        Column("Location", "Địa điểm", 100); Column("Status", "Trạng thái", 130);
        Shown += Form_Shown;
        type.SelectedIndexChanged += BoLoc_SelectedIndexChanged;
        Grid.CellDoubleClick += dgvDanhSach_CellDoubleClick;
    }
    private async Task RefreshAsync()
    {
        var danhSach = await bus.SearchAsync(search.Text, Ui.Selected<LostFoundType>(type));
        DataTable dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("Title", typeof(string));
        dt.Columns.Add("Type", typeof(string));
        dt.Columns.Add("Location", typeof(string));
        dt.Columns.Add("Status", typeof(string));
        foreach (var x in danhSach)
        {
            dt.Rows.Add(x.Id, x.Title, DisplayText.Label(x.Type), x.Location, DisplayText.Label(x.Status));
        }
        Bind(dt);
    }
    private async Task CreateAsync()
    {
        using var edit = new EditorDialog("Đăng tin đồ thất lạc / nhặt được");
        edit.TextField("title", "Tiêu đề"); edit.EnumField("type", "Loại tin", LostFoundType.Lost);
        edit.TextField("description", "Mô tả", multiline: true, max: 4000);
        edit.TextField("location", "Địa điểm"); edit.TextField("contact", "Thông tin liên hệ");
        edit.OnSave(async () => { await bus.CreateAsync(LayDuLieuManHinh(edit)); });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private async Task UpdateStatusAsync()
    {
        var item = await bus.GetAsync(SelectedId());
        using var edit = new EditorDialog($"Cập nhật tin #{item.Id}");
        edit.EnumField("status", "Trạng thái", item.Status);
        edit.OnSave(() => bus.UpdateStatusAsync(item.Id, edit.EnumValue<LostFoundStatus>("status")));
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }
    private LostFoundItemDTO LayDuLieuManHinh(EditorDialog edit)
    {
        return new LostFoundItemDTO
        {
            Title = edit.Value("title"),
            Description = edit.Value("description"),
            Location = edit.Value("location"),
            Contact = edit.Value("contact"),
            Type = edit.EnumValue<LostFoundType>("type")
        };
    }

    private async Task DetailAsync()
    {
        var x = await bus.GetAsync(SelectedId());
        Ui.Detail(this, "Chi tiết tin đăng", $"#{x.Id} — {x.Title}\r\nLoại: {DisplayText.Label(x.Type)}\r\nTrạng thái: {DisplayText.Label(x.Status)}\r\nĐịa điểm: {x.Location}\r\nLiên hệ: {x.Contact}\r\nNgày đăng: {DisplayText.Date(x.CreatedAt)}\r\nCập nhật: {DisplayText.Date(x.UpdatedAt)}\r\n\r\n{x.Description}");
    }
    private async void btnTimKiem_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnTimKiem, RefreshAsync);
    }

    private async void btnDangTin_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnDangTin, CreateAsync);
    }

    private async void btnChiTiet_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnChiTiet, DetailAsync);
    }

    private async void btnCapNhat_Click(object? sender, EventArgs e)
    {
        await Ui.Run(btnCapNhat, UpdateStatusAsync);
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
