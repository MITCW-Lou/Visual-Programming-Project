using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Models;

namespace VisualProgrammingProject.Modules.Module3.Forms;

public sealed class FrmModule3Demo : ThemedForm
{
    public FrmModule3Demo(Module3Composition module, MockCurrentUserContext? context = null)
    {
        Text = context is null ? "Quản lý tài chính" : "Module 3 - Quản lý Tài chính (Demo)";
        Size = new Size(880, 620);
        MinimumSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 11);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28), ColumnCount = 1, RowCount = 5 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

        layout.Controls.Add(new Label
        {
            Text = "Quản lý nhà trọ - Module 3 (Tài chính)",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            Dock = DockStyle.Fill
        }, 0, 0);

        layout.Controls.Add(new Label
        {
            Text = context is null ? $"Tài khoản: {module.Authorization.Current.DisplayName} · Dữ liệu SQL Server" : "CHẾ ĐỘ DEMO: Dữ liệu mẫu (hóa đơn, thanh toán, công nợ, nhắc đóng tiền) được tạo sẵn trong bộ nhớ.\r\nĐóng/mở lại các Form vẫn giữ các thay đổi trong suốt phiên chạy.",
            Dock = DockStyle.Fill,
            ForeColor = Color.DarkOrange
        }, 0, 1);

        ComboBox? usersBox = null;
        if (context is not null)
        {
            var roleBar = new FlowLayoutPanel { Dock = DockStyle.Fill };
            usersBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 360 };
            foreach (var acc in MockCurrentUserContext.Accounts)
                usersBox.Items.Add(new Choice(acc.UserId, acc.DisplayName));
            Ui.Select(usersBox, context.Current.UserId);
            roleBar.Controls.Add(new Label { Text = "Tài khoản mô phỏng:", AutoSize = true, Padding = new Padding(0, 5, 8, 0) });
            roleBar.Controls.Add(usersBox);
            layout.Controls.Add(roleBar, 0, 2);
        }
        else
        {
            layout.RowStyles[2].Height = 0;
        }

        var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        void AddFormButton(string title, Func<Form> factory, int col, int row)
        {
            var button = Ui.Button(title, () =>
            {
                using var form = factory();
                form.ShowDialog(this);
                return Task.CompletedTask;
            });
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(8);
            button.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            actions.Controls.Add(button, col, row);
        }

        AddFormButton("1. Hóa đơn & Điện nước (FrmInvoices)", () => new FrmInvoices(module.Invoices, module.Authorization), 0, 0);
        AddFormButton("2. Thanh toán & Lịch sử (FrmPayments)", () => new FrmPayments(module.Payments, module.Authorization), 1, 0);
        AddFormButton("3. Công nợ & Nhắc đóng tiền (FrmDebt)", () => new FrmDebt(module.Debt, module.Authorization), 0, 1);
        if (context is not null || module.Authorization.IsAdmin)
            AddFormButton("4. Thống kê Doanh thu (FrmRevenue)", () => new FrmRevenue(module.Revenue, module.Authorization), 1, 1);

        layout.Controls.Add(actions, 0, 3);

        var hintLabel = new Label { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0), ForeColor = Color.FromArgb(51, 65, 85) };
        void UpdateHint() => hintLabel.Text = module.Authorization.IsAdmin
            ? "Vai trò Admin: Tạo/sửa/xóa hóa đơn, thu tiền thanh toán, gửi nhắc nợ và xem thống kê doanh thu."
            : "Vai trò Người thuê (Tenant): Chỉ xem được hóa đơn, lịch sử thanh toán, công nợ và thông báo nhắc đóng tiền của chính mình.";

        if (usersBox is not null && context is not null)
            usersBox.SelectedIndexChanged += (_, _) =>
        {
            context.SwitchTo(Ui.Selected<int>(usersBox)!.Value);
            UpdateHint();
        };

        UpdateHint();
        layout.Controls.Add(hintLabel, 0, 4);
        Controls.Add(layout);
    }
}
