using System.ComponentModel;
using System.Globalization;
using FontAwesome.Sharp;
using Guna.UI2.WinForms;

namespace VisualProgrammingProject.Presentation;

public static class AppTheme
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Control, object> styled = new();
    public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
    public static readonly Color Navy = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color Background = ColorTranslator.FromHtml("#F1F5F9");
    public static readonly Color Text = ColorTranslator.FromHtml("#1E293B");
    public static readonly Color Muted = ColorTranslator.FromHtml("#64748B");
    public static readonly Color Border = ColorTranslator.FromHtml("#E2E8F0");
    public static readonly Color Success = ColorTranslator.FromHtml("#16A34A");
    public static readonly Color Warning = ColorTranslator.FromHtml("#B45309");
    public static readonly Color Danger = ColorTranslator.FromHtml("#DC2626");
    public static Font Font(string family, float points, FontStyle style = FontStyle.Regular) => new(family, points * 96F / 72F, style, GraphicsUnit.Pixel);
    public static Font Body => Font("Segoe UI", 10F);
    public static Font Heading => Font("Segoe UI Semibold", 22F);
    public static string Money(decimal value) => value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";
    public static Bitmap Icon(IconChar icon, Color? color = null, int size = 22) => icon.ToBitmap(color ?? Primary, size);
    public static Label Label(string text, float size = 10, Color? color = null, bool bold = false)
        => new() { Text = text, AutoSize = false, ForeColor = color ?? Text, BackColor = Color.Transparent,
            Font = Font(bold ? "Segoe UI Semibold" : "Segoe UI", size), AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
    public static Guna2Panel Card() => new() { FillColor = Color.White, BackColor = Color.Transparent, BorderRadius = 26,
        BorderColor = Border, BorderThickness = 1, Padding = new Padding(20), Margin = new Padding(8) };

    public static void Grid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.None; grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Border; grid.EnableHeadersVisualStyles = false; grid.RowHeadersVisible = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; grid.ColumnHeadersHeight = 46;
        grid.ColumnHeadersDefaultCellStyle = new() { BackColor = Color.FromArgb(248,250,252), ForeColor = Muted, Font = Font("Segoe UI Semibold", 9.5F), Padding = new Padding(10,0,10,0), SelectionBackColor = Color.FromArgb(248,250,252), SelectionForeColor = Text };
        grid.DefaultCellStyle = new() { BackColor = Color.White, ForeColor = Text, Font = Body, Padding = new Padding(10,0,10,0), SelectionBackColor = Color.FromArgb(239,246,255), SelectionForeColor = Text };
        grid.AlternatingRowsDefaultCellStyle = new() { BackColor = Color.FromArgb(250,252,255), SelectionBackColor = Color.FromArgb(239,246,255), ForeColor = Text, SelectionForeColor = Text };
        grid.RowTemplate.Height = 46; grid.AllowUserToResizeRows = false;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        if (!styled.TryGetValue(grid, out _))
        {
            styled.Add(grid, new object());
            grid.DataBindingComplete += (_, _) =>
            {
                foreach (DataGridViewRow r in grid.Rows) r.Height = 46;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    int width=TextRenderer.MeasureText(column.HeaderText, grid.ColumnHeadersDefaultCellStyle.Font).Width+28;
                    foreach (DataGridViewRow row in grid.Rows.Cast<DataGridViewRow>().Take(60))
                        width=Math.Max(width,TextRenderer.MeasureText(row.Cells[column.Index].FormattedValue?.ToString() ?? "", grid.Font).Width+28);
                    column.MinimumWidth=Math.Clamp(width,70,300);
                }
                grid.Invalidate();
            };
            grid.Paint += (_, e) =>
            {
                if (grid.Rows.Count == 0)
                {
                    using var emptyFont = Body;
                    TextRenderer.DrawText(e.Graphics, "Chưa có dữ liệu phù hợp. Thử đổi bộ lọc hoặc thêm bản ghi.", emptyFont,
                        new Rectangle(20, grid.ColumnHeadersHeight + 30, Math.Max(1, grid.Width - 40), 70), Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
                }
            };
            grid.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value is not string value) return;
                string property = grid.Columns[e.ColumnIndex].DataPropertyName;
                if (property is not ("Status" or "Result" or "ReadState")) return;
                e.CellStyle!.ForeColor = value.Contains("quá hạn", StringComparison.OrdinalIgnoreCase) || value.Contains("thất bại", StringComparison.OrdinalIgnoreCase) || value.Contains("Từ chối") ? Danger
                    : value.Contains("Hoàn thành") || value.Contains("Đã thanh toán") || value.Contains("Thành công") || value.Contains("Hoạt động") ? Success : Primary;
            };
        }
        foreach (DataGridViewRow row in grid.Rows) row.Height = 46;
        foreach (DataGridViewColumn col in grid.Columns) col.MinimumWidth = Math.Min(140, Math.Max(65, TextRenderer.MeasureText(col.HeaderText, grid.ColumnHeadersDefaultCellStyle.Font).Width + 26));
    }
    public static void Apply(Control root)
    {
        if (root is Form f) { f.BackColor = Background; f.Font = Body; f.StartPosition = FormStartPosition.CenterParent; }
        foreach (Control child in root.Controls)
        {
            if (child is DataGridView grid) { Grid(grid); continue; }
            if (child is AppButton button) button.ApplyIntent();
            if (child is Label label && label.Font.Size < 14) label.ForeColor = label.ForeColor == Color.Firebrick ? Danger : Text;
            if (child is FlowLayoutPanel flow)
            {
                foreach (Control item in flow.Controls) { item.Margin = new Padding(4,4,8,4); if (item is AppButton or AppTextBox or AppComboBox) item.Height = 38; }
            }
            if (child is NumericUpDown number) { number.Font = Body; number.BorderStyle = BorderStyle.FixedSingle; }
            Apply(child);
            if (child is FlowLayoutPanel toolbar && toolbar.Parent is TableLayoutPanel table && toolbar.Dock == DockStyle.Fill)
                FitToolbar(toolbar, table);
        }
    }
    private static void FitToolbar(FlowLayoutPanel flow, TableLayoutPanel table)
    {
        if (styled.TryGetValue(flow, out _)) return;
        styled.Add(flow, new object());
        bool updating = false;
        void Fit()
        {
            int row = table.GetRow(flow);
            if (updating || row < 0 || row >= table.RowStyles.Count || table.RowStyles[row].SizeType != SizeType.Absolute) return;
            updating = true;
            int available = Math.Max(100, flow.ClientSize.Width-flow.Padding.Horizontal);
            int x=0, height=0, line=0;
            foreach(Control item in flow.Controls)
            {
                if (!item.Visible) continue;
                int w=item.Width+item.Margin.Horizontal, h=item.Height+item.Margin.Vertical;
                if(flow.WrapContents && x>0 && x+w>available) { height+=line; line=0; x=0; }
                x+=w; line=Math.Max(line,h);
            }
            table.RowStyles[row].Height=Math.Max(54,height+line+flow.Padding.Vertical+4);
            updating=false;
        }
        flow.SizeChanged += (_,_)=>Fit(); flow.Layout += (_,_)=>Fit(); Fit();
    }

}

// Thin Guna controls keep existing form event handlers intact. No business rules here.
[ToolboxItem(true)]
public class AppButton : Guna2Button
{
    public AppButton()
    {
        Font = AppTheme.Body; BorderRadius = 14; Height = 38; MinimumSize = new Size(90,38);
        FillColor = Color.White; ForeColor = AppTheme.Text; BorderColor = AppTheme.Border; BorderThickness = 1;
        HoverState.FillColor = Color.FromArgb(239,246,255); HoverState.ForeColor = AppTheme.Primary;
        PressedColor = AppTheme.Primary; Cursor = Cursors.Hand; Animated = true;
    }
    // Legacy form initializers set these WinForms-only hints; rendering is provided by Guna.
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public FlatStyle FlatStyle { get; set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public bool UseVisualStyleBackColor { get; set; }
    public void ApplyIntent()
    {
        bool primary = Text.StartsWith("Thêm") || Text.StartsWith("Tạo") || Text.StartsWith("Lưu") || Text.StartsWith("Gửi") || Text.StartsWith("Đăng tin") || Text.StartsWith("Ghi nhận") || Text.StartsWith("Xác nhận thu");
        bool destructive = Text.StartsWith("Xóa") || Text.StartsWith("Thu hồi");
        BackColor = Color.Transparent; FillColor = primary ? AppTheme.Primary : Color.White;
        ForeColor = primary ? Color.White : destructive ? AppTheme.Danger : AppTheme.Text;
        BorderColor = primary ? AppTheme.Primary : AppTheme.Border;
        HoverState.FillColor = primary ? Color.FromArgb(29,78,216) : Color.FromArgb(239,246,255);
        HoverState.ForeColor = primary ? Color.White : ForeColor;
        Padding = Padding.Empty;
        AutoSize = false; Width = Math.Max(96, TextRenderer.MeasureText(Text, Font).Width + 32); Height = 38;
    }
}
[ToolboxItem(true)]
public class AppTextBox : Guna2TextBox
{
    public AppTextBox() { BorderRadius = 14; BorderColor = AppTheme.Border; Font = AppTheme.Body; ForeColor = AppTheme.Text; PlaceholderForeColor = AppTheme.Muted; Height = 38; FocusedState.BorderColor = AppTheme.Primary; HoverState.BorderColor = AppTheme.Primary; }
}
[ToolboxItem(true)]
public class AppComboBox : Guna2ComboBox
{
    public AppComboBox() { BorderRadius = 14; BorderColor = AppTheme.Border; Font = AppTheme.Body; ForeColor = AppTheme.Text; ItemHeight = 32; DropDownStyle = ComboBoxStyle.DropDownList; }
}

// Applying theme when a legacy editor opens preserves all existing save/validation handlers.
public class ThemedForm : Form
{
    public ThemedForm() { AutoScaleMode = AutoScaleMode.None; Font = AppTheme.Body; }
    protected override void OnLoad(EventArgs e) { AppTheme.Apply(this); base.OnLoad(e); }
}
