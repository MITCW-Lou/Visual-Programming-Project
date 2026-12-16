using System.Data;
using VisualProgrammingProject.Modules.Module4.Helpers;

namespace VisualProgrammingProject.Modules.Module4.GUI;

internal sealed class Choice
{
    public object? Value { get; }
    public string Text { get; }
    public Choice(object? value, string text)
    {
        Value = value;
        Text = text;
    }
    public override string ToString() => Text;
}

internal static class Ui
{
    public static ComboBox EnumBox<T>(bool all = false) where T : struct, Enum
    {
        var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        if (all) box.Items.Add(new Choice(null, "Tất cả"));
        foreach (var item in Enum.GetValues<T>()) box.Items.Add(new Choice(item, DisplayText.Label(item)));
        box.SelectedIndex = 0;
        return box;
    }
    public static T? Selected<T>(ComboBox box) where T : struct => (box.SelectedItem as Choice)?.Value is T value ? value : null;
    public static void Select(ComboBox box, object value)
    {
        foreach (Choice item in box.Items) if (Equals(item.Value, value)) { box.SelectedItem = item; break; }
    }
    public static Button CreateButton(string text)
    {
        return new Button { Text = text, AutoSize = true, Height = 34, Padding = new Padding(6, 2, 6, 2) };
    }
    public static async Task Run(Control owner, Func<Task> action)
    {
        var button = owner as Button;
        if (button != null) button.Enabled = false;
        try { await action(); }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine(ex);
            MessageBox.Show(owner, ex is ArgumentException or UnauthorizedAccessException or KeyNotFoundException
                ? ex.Message : "Không thể hoàn tất thao tác. Vui lòng thử lại.", "Module 4", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            if (button != null && !button.IsDisposed) button.Enabled = true;
        }
    }
    public static void Detail(IWin32Window owner, string title, string body)
    {
        using var dialog = new Form { Text = title, Size = new Size(650, 520), MinimumSize = new Size(450, 350), StartPosition = FormStartPosition.CenterParent };
        var text = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Text = body, Font = new Font("Segoe UI", 11), BackColor = Color.White };
        dialog.Controls.Add(text);
        dialog.ShowDialog(owner);
    }
}

public abstract class ModuleListForm : Form
{
    protected readonly DataGridView Grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowTemplate = { Height = 32 }
    };
    protected readonly FlowLayoutPanel Toolbar = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(4), WrapContents = true };
    private readonly Label count = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    protected ModuleListForm(string title)
    {
        Text = title; Size = new Size(1100, 700); MinimumSize = new Size(850, 560);
        StartPosition = FormStartPosition.CenterParent; Font = new Font("Segoe UI", 10);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(16) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 18, FontStyle.Bold) }, 0, 0);
        layout.Controls.Add(Toolbar, 0, 1); layout.Controls.Add(Grid, 0, 2); layout.Controls.Add(count, 0, 3);
        Controls.Add(layout);
    }
    protected void Column(string property, string title, float weight = 100)
        => Grid.Columns.Add(new DataGridViewTextBoxColumn { Name = property, DataPropertyName = property, HeaderText = title, FillWeight = weight });
    protected void Bind(DataTable table)
    {
        Grid.DataSource = table;
        count.Text = $"{table.Rows.Count} bản ghi • Dữ liệu mô phỏng trong bộ nhớ";
    }
    protected int SelectedId()
    {
        if (Grid.CurrentRow == null) throw new ArgumentException("Vui lòng chọn một bản ghi.");
        return Convert.ToInt32(Grid.CurrentRow.Cells["Id"].Value);
    }
}

internal sealed class EditorDialog : Form
{
    private readonly TableLayoutPanel fields = new() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(12) };
    private readonly Dictionary<string, Control> inputs = [];
    private readonly Label error = new() { AutoSize = true, ForeColor = Color.Firebrick, MaximumSize = new Size(550, 0), Padding = new Padding(12) };
    private Func<Task>? saveAction;
    private readonly Button cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
    private readonly Button submit = new Button { Text = "Lưu", AutoSize = true };
    public EditorDialog(string title)
    {
        Text = title; Size = new Size(650, 620); MinimumSize = new Size(550, 450); StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145)); fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        scroll.Controls.Add(fields); Controls.Add(scroll);
    }
    public void TextField(string key, string label, string value = "", bool multiline = false, int max = 200)
    {
        var input = new TextBox { Text = value, Multiline = multiline, Height = multiline ? 110 : 30, MaxLength = max, ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None };
        Add(key, label, input);
    }
    public void EnumField<T>(string key, string label, T value) where T : struct, Enum
    {
        var input = Ui.EnumBox<T>(); Ui.Select(input, value); Add(key, label, input);
    }
    private void Add(string key, string label, Control input)
    {
        inputs.Add(key, input); input.Dock = DockStyle.Fill; input.AccessibleName = label;
        int row = fields.RowCount++; fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fields.Controls.Add(new Label { Text = label, AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, 0, row);
        fields.Controls.Add(input, 1, row);
    }
    public string Value(string key) => inputs[key].Text;
    public T EnumValue<T>(string key) where T : struct => Ui.Selected<T>((ComboBox)inputs[key])!.Value;
    public void OnSave(Func<Task> save)
    {
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(12), FlowDirection = FlowDirection.RightToLeft };
        saveAction = save;
        submit.Click -= btnLuu_Click;
        submit.Click += btnLuu_Click;
        actions.Controls.Add(cancel); actions.Controls.Add(submit); Controls.Add(actions);
        int row = fields.RowCount++; fields.Controls.Add(error, 0, row); fields.SetColumnSpan(error, 2);
        CancelButton = cancel;
    }
    private async void btnLuu_Click(object? sender, EventArgs e)
    {
        if (saveAction == null) return;
        submit.Enabled = false;
        cancel.Enabled = false;
        error.Text = "";
        try
        {
            await saveAction();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine(ex);
            error.Text = ex is ArgumentException or UnauthorizedAccessException or KeyNotFoundException
                ? ex.Message : "Lưu thất bại. Vui lòng thử lại.";
        }
        finally
        {
            if (!IsDisposed)
            {
                submit.Enabled = true;
                cancel.Enabled = true;
            }
        }
    }
}
