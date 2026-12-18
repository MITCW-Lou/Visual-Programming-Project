using VisualProgrammingProject.Modules.Module3.Services;
using VisualProgrammingProject.Presentation;

namespace VisualProgrammingProject.Modules.Module3.Forms;

internal sealed class PaymentAccountDialog : ThemedForm
{
    private sealed record BankOption(string Name, string? Bin)
    {
        public override string ToString() => Name;
    }

    private static readonly BankOption[] Banks =
    [
        new("MBBank", "970422"),
        new("Vietcombank", "970436"),
        new("BIDV", "970418"),
        new("VietinBank", "970415"),
        new("Agribank", "970405"),
        new("Techcombank", "970407"),
        new("VPBank", "970432"),
        new("TPBank", "970423"),
        new("Sacombank", "970403"),
        new("Ngân hàng khác", null)
    ];

    public PaymentAccountDialog(PaymentQrAccount? account)
    {
        Text = "Tài khoản nhận tiền";
        ClientSize = new Size(460, 232);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(16)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var bank = new AppComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        bank.Items.AddRange(Banks);
        AddLabel("Ngân hàng", 0);
        layout.Controls.Add(bank, 1, 0);

        var binLabel = AddLabel("Mã BIN ngân hàng", 1);
        var bin = AddInput(account?.BankBin, 1, 6);
        AddLabel("Số tài khoản", 2);
        var number = AddInput(account?.AccountNumber, 2, 25);
        AddLabel("Tên chủ tài khoản", 3);
        var name = AddInput(account?.AccountName, 3, 100);

        if (account is not null)
        {
            var savedBank = Array.FindIndex(Banks, option => option.Bin == account.BankBin);
            bank.SelectedIndex = savedBank >= 0 ? savedBank : Banks.Length - 1;
        }

        bank.SelectedIndexChanged += (_, _) => UpdateBinField();
        UpdateBinField();

        var cancel = new AppButton { Text = "Hủy", DialogResult = DialogResult.Cancel, Width = 90 };
        var save = Ui.Button("Lưu", () =>
        {
            if (bank.SelectedItem is not BankOption selectedBank)
                throw new ArgumentException("Vui lòng chọn ngân hàng.");

            new PaymentQrAccount(selectedBank.Bin ?? bin.Text.Trim(), number.Text.Trim(), name.Text.Trim()).Save();
            DialogResult = DialogResult.OK;
            return Task.CompletedTask;
        });
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        actions.Controls.Add(save);
        actions.Controls.Add(cancel);
        layout.Controls.Add(actions, 0, 4);
        layout.SetColumnSpan(actions, 2);
        AcceptButton = save;
        CancelButton = cancel;
        Controls.Add(layout);

        void UpdateBinField()
        {
            var customBank = bank.SelectedItem is BankOption { Bin: null };
            layout.RowStyles[1].Height = customBank ? 38 : 0;
            binLabel.Visible = customBank;
            bin.Visible = customBank;
        }

        Label AddLabel(string title, int row)
        {
            var label = new Label { Text = title, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            layout.Controls.Add(label, 0, row);
            return label;
        }

        AppTextBox AddInput(string? value, int row, int maxLength)
        {
            var input = new AppTextBox { Text = value ?? "", Dock = DockStyle.Fill, MaxLength = maxLength };
            layout.Controls.Add(input, 1, row);
            return input;
        }
    }
}
