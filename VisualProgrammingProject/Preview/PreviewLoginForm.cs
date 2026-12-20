using VisualProgrammingProject.Presentation;
namespace VisualProgrammingProject.Preview;
public sealed partial class PreviewLoginForm : Form
{
    private PreviewStore? store;
    private static string rememberedUsername = "admin";
    public PreviewLoginForm() { InitializeComponent(); illustration.Image = AppTheme.Icon(FontAwesome.Sharp.IconChar.Building, AppTheme.Primary,150); }
    public PreviewLoginForm(PreviewStore store) : this()
    {
        if (store.UsesSql) demo.Text = "Đăng nhập bằng tài khoản SmartStay.";
        this.store = store; username.Text = rememberedUsername;
        submit.Click += (_, _) => Submit();
        reveal.Click += (_, _) => { password.UseSystemPasswordChar = !password.UseSystemPasswordChar; reveal.Text = password.UseSystemPasswordChar ? "Hiện" : "Ẩn"; };
        forgot.Click += (_, _) => MessageBox.Show(this,"Liên hệ quản trị viên để đặt lại mật khẩu trong mục Người thuê.","Quên mật khẩu");
    }
    private void Submit()
    {
        if (store == null) return;
        try { if (!store.Login(username.Text.Trim(), password.Text)) { error.Text = "Sai tài khoản/mật khẩu hoặc tài khoản đã bị khóa."; password.Focus(); return; } }
        catch (Exception) { error.Text = "Không thể đọc tài khoản từ SQL Server."; return; }
        rememberedUsername = remember.Checked ? username.Text.Trim() : "";
        DialogResult = DialogResult.OK; Close();
    }
}
