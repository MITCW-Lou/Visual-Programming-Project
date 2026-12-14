#nullable disable
using VisualProgrammingProject.Presentation;
using Guna.UI2.WinForms;
namespace VisualProgrammingProject.Preview;
public sealed partial class PreviewLoginForm
{
    private TableLayoutPanel split;
    private Panel story;
    private Label brand;
    private PictureBox illustration;
    private Label caption;
    private TableLayoutPanel fields;
    private Label title;
    private Label hint;
    private Label userLabel;
    private Label passLabel;
    private AppTextBox username;
    private TableLayoutPanel passwordRow;
    private AppTextBox password;
    private AppButton reveal;
    private Guna2CheckBox remember;
    private Label error;
    private AppButton submit;
    private AppButton forgot;
    private Label demo;
    private void InitializeComponent()
    {
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
        split = new TableLayoutPanel();
        story = new Panel();
        caption = new Label();
        illustration = new PictureBox();
        brand = new Label();
        fields = new TableLayoutPanel();
        title = new Label();
        hint = new Label();
        userLabel = new Label();
        username = new AppTextBox();
        passLabel = new Label();
        passwordRow = new TableLayoutPanel();
        password = new AppTextBox();
        reveal = new AppButton();
        remember = new Guna2CheckBox();
        error = new Label();
        submit = new AppButton();
        forgot = new AppButton();
        demo = new Label();
        split.SuspendLayout();
        story.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)illustration).BeginInit();
        fields.SuspendLayout();
        passwordRow.SuspendLayout();
        SuspendLayout();
        // 
        // split
        // 
        split.ColumnCount = 2;
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        split.Controls.Add(story, 0, 0);
        split.Controls.Add(fields, 1, 0);
        split.Dock = DockStyle.Fill;
        split.Location = new Point(0, 0);
        split.Name = "split";
        split.RowCount = 1;
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        split.Size = new Size(960, 600);
        split.TabIndex = 0;
        // 
        // story
        // 
        story.BackColor = Color.FromArgb(15, 23, 42);
        story.Controls.Add(caption);
        story.Controls.Add(illustration);
        story.Controls.Add(brand);
        story.Dock = DockStyle.Fill;
        story.Location = new Point(3, 3);
        story.Name = "story";
        story.Padding = new Padding(35);
        story.Size = new Size(397, 594);
        story.TabIndex = 0;
        // 
        // caption
        // 
        caption.AutoEllipsis = true;
        caption.Dock = DockStyle.Fill;
        caption.Font = new Font("Segoe UI", 22.6667F, FontStyle.Regular, GraphicsUnit.Pixel);
        caption.ForeColor = Color.White;
        caption.Location = new Point(35, 325);
        caption.Name = "caption";
        caption.Size = new Size(327, 234);
        caption.TabIndex = 0;
        caption.Text = "Một nơi ở tốt.\r\nMột cách quản lý tốt hơn.\r\n\r\nPhòng trọ · Tài chính\r\nDịch vụ · Cộng đồng";
        caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // illustration
        // 
        illustration.Dock = DockStyle.Top;
        illustration.Location = new Point(35, 135);
        illustration.Name = "illustration";
        illustration.Size = new Size(327, 190);
        illustration.SizeMode = PictureBoxSizeMode.CenterImage;
        illustration.TabIndex = 1;
        illustration.TabStop = false;
        // 
        // brand
        // 
        brand.AutoEllipsis = true;
        brand.Dock = DockStyle.Top;
        brand.Font = new Font("Segoe UI", 40F, FontStyle.Regular, GraphicsUnit.Pixel);
        brand.ForeColor = Color.White;
        brand.Location = new Point(35, 35);
        brand.Name = "brand";
        brand.Size = new Size(327, 100);
        brand.TabIndex = 2;
        brand.Text = "SmartStay";
        brand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // fields
        // 
        fields.ColumnCount = 1;
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fields.Controls.Add(title, 0, 0);
        fields.Controls.Add(hint, 0, 1);
        fields.Controls.Add(userLabel, 0, 2);
        fields.Controls.Add(username, 0, 3);
        fields.Controls.Add(passLabel, 0, 4);
        fields.Controls.Add(passwordRow, 0, 5);
        fields.Controls.Add(remember, 0, 6);
        fields.Controls.Add(error, 0, 7);
        fields.Controls.Add(submit, 0, 8);
        fields.Controls.Add(forgot, 0, 9);
        fields.Controls.Add(demo, 0, 10);
        fields.Dock = DockStyle.Fill;
        fields.Location = new Point(406, 3);
        fields.Name = "fields";
        fields.Padding = new Padding(38, 28, 38, 24);
        fields.RowCount = 11;
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        fields.Size = new Size(551, 594);
        fields.TabIndex = 1;
        // 
        // title
        // 
        title.AutoEllipsis = true;
        title.Dock = DockStyle.Fill;
        title.Font = new Font("Segoe UI", 30.6667F, FontStyle.Regular, GraphicsUnit.Pixel);
        title.ForeColor = Color.FromArgb(30, 41, 59);
        title.Location = new Point(41, 28);
        title.Name = "title";
        title.Size = new Size(469, 50);
        title.TabIndex = 0;
        title.Text = "Chào mừng trở lại";
        title.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // hint
        // 
        hint.AutoEllipsis = true;
        hint.Dock = DockStyle.Fill;
        hint.Font = new Font("Segoe UI", 13.3333F, FontStyle.Regular, GraphicsUnit.Pixel);
        hint.ForeColor = Color.FromArgb(100, 116, 139);
        hint.Location = new Point(41, 78);
        hint.Name = "hint";
        hint.Size = new Size(469, 34);
        hint.TabIndex = 1;
        hint.Text = "Đăng nhập để tiếp tục quản lý nhà trọ.";
        hint.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // userLabel
        // 
        userLabel.AutoEllipsis = true;
        userLabel.Dock = DockStyle.Fill;
        userLabel.Font = new Font("Segoe UI", 13.3333F, FontStyle.Regular, GraphicsUnit.Pixel);
        userLabel.ForeColor = Color.FromArgb(30, 41, 59);
        userLabel.Location = new Point(41, 112);
        userLabel.Name = "userLabel";
        userLabel.Size = new Size(469, 26);
        userLabel.TabIndex = 2;
        userLabel.Text = "Tên đăng nhập";
        userLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // username
        // 
        username.AccessibleName = "Tên đăng nhập";
        username.BorderColor = Color.FromArgb(226, 232, 240);
        username.BorderRadius = 8;
        username.CustomizableEdges = customizableEdges1;
        username.DefaultText = "";
        username.Dock = DockStyle.Fill;
        username.Font = new Font("Segoe UI", 13.333333F, FontStyle.Regular, GraphicsUnit.Pixel);
        username.ForeColor = Color.FromArgb(30, 41, 59);
        username.Location = new Point(42, 143);
        username.Margin = new Padding(4, 5, 4, 5);
        username.Name = "username";
        username.PlaceholderForeColor = Color.FromArgb(100, 116, 139);
        username.PlaceholderText = "Nhập tên đăng nhập";
        username.SelectedText = "";
        username.ShadowDecoration.CustomizableEdges = customizableEdges2;
        username.Size = new Size(467, 36);
        username.TabIndex = 0;
        // 
        // passLabel
        // 
        passLabel.AutoEllipsis = true;
        passLabel.Dock = DockStyle.Fill;
        passLabel.Font = new Font("Segoe UI", 13.3333F, FontStyle.Regular, GraphicsUnit.Pixel);
        passLabel.ForeColor = Color.FromArgb(30, 41, 59);
        passLabel.Location = new Point(41, 184);
        passLabel.Name = "passLabel";
        passLabel.Size = new Size(469, 26);
        passLabel.TabIndex = 3;
        passLabel.Text = "Mật khẩu";
        passLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // passwordRow
        // 
        passwordRow.ColumnCount = 2;
        passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        passwordRow.Controls.Add(password, 0, 0);
        passwordRow.Controls.Add(reveal, 1, 0);
        passwordRow.Dock = DockStyle.Fill;
        passwordRow.Location = new Point(38, 210);
        passwordRow.Margin = new Padding(0);
        passwordRow.Name = "passwordRow";
        passwordRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        passwordRow.Size = new Size(475, 46);
        passwordRow.TabIndex = 4;
        // 
        // password
        // 
        password.AccessibleName = "Mật khẩu";
        password.BorderColor = Color.FromArgb(226, 232, 240);
        password.BorderRadius = 8;
        password.CustomizableEdges = customizableEdges3;
        password.DefaultText = "";
        password.Dock = DockStyle.Fill;
        password.Font = new Font("Segoe UI", 13.333333F, FontStyle.Regular, GraphicsUnit.Pixel);
        password.ForeColor = Color.FromArgb(30, 41, 59);
        password.Location = new Point(4, 5);
        password.Margin = new Padding(4, 5, 4, 5);
        password.Name = "password";
        password.PlaceholderForeColor = Color.FromArgb(100, 116, 139);
        password.PlaceholderText = "Nhập mật khẩu";
        password.SelectedText = "";
        password.ShadowDecoration.CustomizableEdges = customizableEdges4;
        password.Size = new Size(377, 36);
        password.TabIndex = 1;
        password.UseSystemPasswordChar = true;
        // 
        // reveal
        // 
        reveal.AccessibleName = "Hiện hoặc ẩn mật khẩu";
        reveal.Animated = true;
        reveal.BorderColor = Color.FromArgb(226, 232, 240);
        reveal.BorderRadius = 8;
        reveal.BorderThickness = 1;
        reveal.CustomizableEdges = customizableEdges5;
        reveal.Dock = DockStyle.Fill;
        reveal.FillColor = Color.White;
        reveal.Font = new Font("Segoe UI", 13.333333F, FontStyle.Regular, GraphicsUnit.Pixel);
        reveal.ForeColor = Color.FromArgb(30, 41, 59);
        reveal.Location = new Point(388, 3);
        reveal.MinimumSize = new Size(90, 38);
        reveal.Name = "reveal";
        reveal.PressedColor = Color.FromArgb(37, 99, 235);
        reveal.ShadowDecoration.CustomizableEdges = customizableEdges6;
        reveal.Size = new Size(90, 40);
        reveal.TabIndex = 2;
        reveal.Text = "Hiện";
        // 
        // remember
        // 
        remember.Checked = true;
        remember.CheckedState.BorderRadius = 0;
        remember.CheckedState.BorderThickness = 0;
        remember.CheckState = CheckState.Checked;
        remember.Dock = DockStyle.Fill;
        remember.Location = new Point(41, 259);
        remember.Name = "remember";
        remember.Size = new Size(469, 34);
        remember.TabIndex = 3;
        remember.Text = "Ghi nhớ tên đăng nhập trong phiên";
        remember.UncheckedState.BorderRadius = 0;
        remember.UncheckedState.BorderThickness = 0;
        // 
        // error
        // 
        error.AutoEllipsis = true;
        error.Dock = DockStyle.Fill;
        error.Font = new Font("Segoe UI", 13.3333F, FontStyle.Regular, GraphicsUnit.Pixel);
        error.ForeColor = Color.FromArgb(220, 38, 38);
        error.Location = new Point(41, 296);
        error.Name = "error";
        error.Size = new Size(469, 44);
        error.TabIndex = 5;
        error.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // submit
        // 
        submit.Animated = true;
        submit.BorderColor = Color.FromArgb(226, 232, 240);
        submit.BorderRadius = 8;
        submit.BorderThickness = 1;
        submit.CustomizableEdges = customizableEdges7;
        submit.Dock = DockStyle.Fill;
        submit.FillColor = Color.FromArgb(37, 99, 235);
        submit.Font = new Font("Segoe UI", 13.333333F, FontStyle.Regular, GraphicsUnit.Pixel);
        submit.ForeColor = Color.White;
        submit.Location = new Point(41, 343);
        submit.MinimumSize = new Size(90, 38);
        submit.Name = "submit";
        submit.PressedColor = Color.FromArgb(37, 99, 235);
        submit.ShadowDecoration.CustomizableEdges = customizableEdges8;
        submit.Size = new Size(469, 40);
        submit.TabIndex = 4;
        submit.Text = "Đăng nhập";
        // 
        // forgot
        // 
        forgot.Animated = true;
        forgot.BorderColor = Color.FromArgb(226, 232, 240);
        forgot.BorderRadius = 8;
        forgot.BorderThickness = 1;
        forgot.CustomizableEdges = customizableEdges9;
        forgot.Dock = DockStyle.Fill;
        forgot.FillColor = Color.White;
        forgot.Font = new Font("Segoe UI", 13.333333F, FontStyle.Regular, GraphicsUnit.Pixel);
        forgot.ForeColor = Color.FromArgb(37, 99, 235);
        forgot.Location = new Point(41, 389);
        forgot.MinimumSize = new Size(90, 38);
        forgot.Name = "forgot";
        forgot.PressedColor = Color.FromArgb(37, 99, 235);
        forgot.ShadowDecoration.CustomizableEdges = customizableEdges10;
        forgot.Size = new Size(469, 42);
        forgot.TabIndex = 5;
        forgot.Text = "Quên mật khẩu?";
        // 
        // demo
        // 
        demo.AutoEllipsis = true;
        demo.Dock = DockStyle.Fill;
        demo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
        demo.ForeColor = Color.FromArgb(100, 116, 139);
        demo.Location = new Point(41, 434);
        demo.Name = "demo";
        demo.Size = new Size(469, 136);
        demo.TabIndex = 6;
        demo.Text = "Tài khoản mẫu\r\nadmin / Admin@123\r\ntenant1, tenant2, tenant3 / Tenant@123";
        demo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // PreviewLoginForm
        // 
        AcceptButton = submit;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.White;
        ClientSize = new Size(960, 600);
        Controls.Add(split);
        Font = new Font("Segoe UI", 13.3333F, FontStyle.Regular, GraphicsUnit.Pixel);
        MinimumSize = new Size(900, 640);
        Name = "PreviewLoginForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đăng nhập • SmartStay";
        split.ResumeLayout(false);
        story.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)illustration).EndInit();
        fields.ResumeLayout(false);
        passwordRow.ResumeLayout(false);
        ResumeLayout(false);
    }
}
