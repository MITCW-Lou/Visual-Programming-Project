using VisualProgrammingProject.Presentation;
using Button = VisualProgrammingProject.Presentation.AppButton;
using TextBox = VisualProgrammingProject.Presentation.AppTextBox;
using ComboBox = VisualProgrammingProject.Presentation.AppComboBox;
using DataGridView = Guna.UI2.WinForms.Guna2DataGridView;
using VisualProgrammingProject.Modules.Module3.Helpers;

namespace VisualProgrammingProject.Modules.Module3.Forms;

internal sealed record Choice(object? Value, string Text)
{
    public override string ToString() => Text;
}

internal static class Ui
{
    public static ComboBox EnumBox<T>(bool all = false) where T : struct, Enum
    {
        var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        if (all) box.Items.Add(new Choice(null, "Tất cả"));
        foreach (var item in Enum.GetValues<T>())
            box.Items.Add(new Choice(item, DisplayText.Label(item)));
        box.SelectedIndex = 0;
        return box;
    }

    public static T? Selected<T>(ComboBox box) where T : struct
        => (box.SelectedItem as Choice)?.Value is T value ? value : null;

    public static void Select(ComboBox box, object value)
    {
        foreach (Choice item in box.Items)
        {
            if (Equals(item.Value, value))
            {
                box.SelectedItem = item;
                return;
            }
        }
    }

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window,
            BorderStyle = BorderStyle.FixedSingle
        };
        grid.ColumnHeadersHeight = 36;
        grid.RowTemplate.Height = 32;
        return grid;
    }

    public static void AddColumn(DataGridView grid, string property, string title, float weight = 100, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
    {
        var col = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property,
            HeaderText = title,
            FillWeight = weight
        };
        col.DefaultCellStyle.Alignment = align;
        grid.Columns.Add(col);
    }

    public static Button Button(string text, Func<Task> action, Color? backColor = null, Color? foreColor = null)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(96, 34),
            Padding = new Padding(8, 4, 8, 4),
            FlatStyle = FlatStyle.Standard
        };
        if (backColor is not null)
        {
            button.BackColor = backColor.Value;
            button.ForeColor = foreColor ?? Color.White;
            button.UseVisualStyleBackColor = false;
        }
        button.Click += async (_, _) => await SafeRunAsync(button, action);
        return button;
    }

    public static async Task SafeRunAsync(Control owner, Func<Task> action)
    {
        owner.Enabled = false;
        try
        {
            await action();
        }
        catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {
            MessageBox.Show(owner.FindForm(), ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine(ex);
            MessageBox.Show(owner.FindForm(), "Thao tác thất bại. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!owner.IsDisposed) owner.Enabled = true;
        }
    }

    public static void Info(IWin32Window owner, string message)
        => MessageBox.Show(owner, message, "Module 3 - Tài chính", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(IWin32Window owner, string message)
        => MessageBox.Show(owner, message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static Guna.UI2.WinForms.Guna2Panel KpiCard(string title, out Label valueLabel, out Label subtitleLabel, Color accentColor)
    {
        var card = new Guna.UI2.WinForms.Guna2Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            Padding = new Padding(14, 10, 14, 10),
            BackColor = Color.Transparent, FillColor = Color.White, BorderRadius = 10,
            BorderColor = AppTheme.Border, BorderThickness = 1
        };

        var strip = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accentColor
        };

        var stack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10, 0, 0, 0)
        };
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));

        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = AppTheme.Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105)
        };
        valueLabel = new Label
        {
            Text = "0 đ",
            Dock = DockStyle.Fill,
            Font = AppTheme.Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = AppTheme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        };
        subtitleLabel = new Label
        {
            Text = "",
            Dock = DockStyle.Fill,
            Font = AppTheme.Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139)
        };

        stack.Controls.Add(lblTitle, 0, 0);
        stack.Controls.Add(valueLabel, 0, 1);
        stack.Controls.Add(subtitleLabel, 0, 2);
        card.Controls.Add(stack);
        strip.Dispose();
        return card;
    }
}

public abstract class ModuleListForm : ThemedForm
{
    protected readonly DataGridView Grid = Ui.Grid();
    protected readonly FlowLayoutPanel Toolbar = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        Padding = new Padding(4),
        WrapContents = true
    };
    private readonly Label countLabel = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = Color.FromArgb(71, 85, 105)
    };

    protected ModuleListForm(string title)
    {
        Text = title;
        Size = new Size(1160, 720);
        MinimumSize = new Size(900, 580);
        StartPosition = FormStartPosition.CenterParent;
        Font = AppTheme.Font("Segoe UI", 10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 4,
            ColumnCount = 1,
            Padding = new Padding(16)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

        layout.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = AppTheme.Font("Segoe UI", 18, FontStyle.Bold)
        }, 0, 0);
        layout.Controls.Add(Toolbar, 0, 1);
        layout.Controls.Add(Grid, 0, 2);
        layout.Controls.Add(countLabel, 0, 3);
        Controls.Add(layout);
    }

    protected void Column(string property, string title, float weight = 100, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        => Ui.AddColumn(Grid, property, title, weight, align);

    protected void Bind<T>(IEnumerable<T> items, string? extraSummary = null)
    {
        var rows = items.ToList();
        Grid.DataSource = rows;
        countLabel.Text = string.IsNullOrWhiteSpace(extraSummary)
            ? $"{rows.Count} bản ghi | Dữ liệu mô phỏng trong bộ nhớ"
            : $"{rows.Count} bản ghi | {extraSummary}";
    }

    protected int SelectedId()
    {
        if (Grid.CurrentRow?.DataBoundItem is not { } item)
            throw new ArgumentException("Vui lòng chọn một bản ghi trong danh sách.");
        return (int)item.GetType().GetProperty("Id")!.GetValue(item)!;
    }
}
