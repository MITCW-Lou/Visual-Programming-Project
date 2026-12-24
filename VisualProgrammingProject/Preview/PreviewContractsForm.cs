using System.Data;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Modules.Module4.GUI;
using VisualProgrammingProject.Services;

namespace VisualProgrammingProject.Preview;

public sealed class PreviewContractsForm : ModuleListForm
{
    private const string SignText = "Ký hợp đồng";
    private const string ViewText = "Xem chi tiết";

    private readonly PreviewStore store;
    private Dictionary<int, string> signStatus = new();

    public PreviewContractsForm(PreviewStore store) : base("Hợp đồng thuê phòng")
    {
        this.store = store;
        store.RequireUser();

        Toolbar.Controls.Add(Ui.Button("Làm mới", RefreshAsync));
        if (store.IsAdmin)
        {
            Toolbar.Controls.Add(Ui.Button("Tạo hợp đồng", CreateAsync));
            Toolbar.Controls.Add(Ui.Button("Gia hạn", ExtendAsync));
            Toolbar.Controls.Add(Ui.Button("Kết thúc hợp đồng", EndAsync));
        }

        Column("Id", "Mã", 45);
        Column("Tenant", "Người thuê", 120);
        Column("Room", "Phòng", 50);
        Column("Start", "Từ ngày", 80);
        Column("End", "Đến ngày", 80);
        Column("Price", "Giá thuê", 90);
        Column("Status", "Trạng thái", 80);
        Column("Sign", "Chữ ký", 70);

        // Cột nút giống cột "Thanh toán QR" của Module 3:
        // "Ký hợp đồng" (chưa ký) -> "Xem chi tiết" (đã ký)
        Grid.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "Action",
            DataPropertyName = "Action",
            HeaderText = "Thao tác",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = 115,
            MinimumWidth = 120,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

        Grid.CellContentClick += OnCellContentClick;

        Shown += async (_, _) => await Ui.Run(this, RefreshAsync);
    }

    // ---------- Hiển thị ----------

    private Task RefreshAsync()
    {
        signStatus = LoadSignStatus();

        Bind(store.Contracts
            .Where(x => store.IsAdmin || x.TenantId == store.RequireTenant())
            .Select(x => new
            {
                x.Id,
                Tenant = store.TenantName(x.TenantId),
                Room = store.RoomName(x.RoomId),
                Start = x.Start.ToString("dd/MM/yyyy"),
                End = x.End.ToString("dd/MM/yyyy"),
                Price = x.Price.ToString("N0") + " đ",
                Status = !x.Active ? "Đã kết thúc"
                       : x.End < DateTime.Today ? "Hết hạn"
                       : x.Start > DateTime.Today ? "Chưa bắt đầu" : "Hiệu lực",
                Sign = IsSigned(x.Id) ? "Đã ký" : "Chờ ký",
                Action = ActionText(x.Id, x.Active)
            }));

        ShowPlainTextWhereNoAction();
        return Task.CompletedTask;
    }

    // Dòng không có thao tác (đã kết thúc / admin chờ ký) hiện chữ xám thay vì nút
    private void ShowPlainTextWhereNoAction()
    {
        int col = Grid.Columns["Action"]!.Index;
        foreach (DataGridViewRow row in Grid.Rows)
        {
            string text = Convert.ToString(row.Cells[col].Value) ?? "";
            if (text == SignText || text == ViewText) continue;

            var plain = new DataGridViewTextBoxCell { Value = text };
            plain.Style.ForeColor = Color.FromArgb(100, 116, 139);
            plain.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            row.Cells[col] = plain;
        }
    }

    private static Dictionary<int, string> LoadSignStatus()
    {
        var map = new Dictionary<int, string>();
        foreach (DataRow r in Database.GetData("SELECT ContractID, SignatureStatus FROM Contracts").Rows)
            map[Convert.ToInt32(r["ContractID"])] = Convert.ToString(r["SignatureStatus"]) ?? "";
        return map;
    }

    private bool IsSigned(int id) =>
        signStatus.TryGetValue(id, out var s) && s.Equals("Signed", StringComparison.OrdinalIgnoreCase);

    private string ActionText(int id, bool active)
    {
        if (IsSigned(id)) return ViewText;
        if (!active) return "—";
        return store.IsAdmin ? "Chờ người thuê ký" : SignText;
    }

    // ---------- Bấm nút trên từng dòng ----------

    private async void OnCellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || Grid.Columns[e.ColumnIndex].Name != "Action") return;

        int id = Convert.ToInt32(Grid.Rows[e.RowIndex].Cells["Id"].Value);
        string text = Convert.ToString(Grid.Rows[e.RowIndex].Cells["Action"].Value) ?? "";

        try
        {
            if (text == SignText)
            {
                using var form = new VisualProgrammingProject.Forms.FrmContractSigning(id);
                if (form.ShowDialog(this) == DialogResult.OK)
                    await RefreshAsync();   // nút tự đổi thành "Xem chi tiết"
            }
            else if (text == ViewText)
            {
                int? tenantId = store.IsAdmin ? null : store.RequireTenant();
                string? warning = await ContractViewService.OpenAsync(id, tenantId);
                if (warning != null)
                    MessageBox.Show(this, warning, "Google Drive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (ObjectDisposedException)
        {
            // Form ký tự đóng khi không tải được hợp đồng (đã báo lỗi bên trong form)
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ---------- Chức năng Admin (giữ nguyên như cũ) ----------

    private async Task CreateAsync()
    {
        using var edit = new EditorDialog("Tạo hợp đồng thuê");
        edit.ChoiceField("tenant", "Người thuê", store.Accounts.Where(x => x.TenantId != null && x.Active).Select(x => new Choice(x.TenantId, x.Name)));
        edit.ChoiceField("room", "Phòng", store.Rooms.Where(x => !x.Maintenance).Select(x => new Choice(x.Id, x.Name)));
        edit.DateField("start", "Ngày bắt đầu", DateTime.Today);
        edit.DateField("end", "Ngày kết thúc", DateTime.Today.AddYears(1));
        edit.NumberField("price", "Giá thuê thỏa thuận", 3000000);
        edit.OnSave(() =>
        {
            store.AddContract(edit.IdValue("tenant"), edit.IdValue("room"), edit.DateValue("start"), edit.DateValue("end"), edit.NumberValue("price"));
            return Task.CompletedTask;
        });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }

    private async Task ExtendAsync()
    {
        var old = store.Contracts.Single(x => x.Id == SelectedId());
        using var edit = new EditorDialog("Gia hạn hợp đồng");
        edit.DateField("end", "Ngày kết thúc mới", old.End.AddMonths(6));
        edit.OnSave(() =>
        {
            store.ExtendContract(old.Id, edit.DateValue("end"));
            return Task.CompletedTask;
        });
        if (edit.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }

    private async Task EndAsync()
    {
        int id = SelectedId();
        if (MessageBox.Show(this, "Kết thúc hợp đồng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        store.EndContract(id);
        await RefreshAsync();
    }
}