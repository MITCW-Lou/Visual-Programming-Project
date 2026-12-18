using System;
using System.Threading.Tasks;
using System.Windows.Forms;

using M3 = VisualProgrammingProject.Modules.Module3;
using M3Forms = VisualProgrammingProject.Modules.Module3.Forms;
using VisualProgrammingProject.Models;
using VisualProgrammingProject.Modules.Module3.Models;
using M3Helpers = VisualProgrammingProject.Modules.Module3.Helpers;

using M4 = VisualProgrammingProject.Modules.Module4;
using M4Forms = VisualProgrammingProject.Modules.Module4.Forms;
using M4Helpers = VisualProgrammingProject.Modules.Module4.Helpers;

namespace VisualProgrammingProject.Modules;

public static class ModuleDemoNavigation
{
    private static readonly M4Helpers.MockCurrentUserContext CommunityContext = new();
    private static M4.Module4Composition? _community;

    public static Task OpenFinanceAsync(IWin32Window owner)
    {
        try
        {
            var role = Session.Role switch
            {
                "Admin" when Session.UserID > 0 => UserRole.Admin,
                "Tenant" when Session.UserID > 0 && Session.TenantID is > 0 => UserRole.Tenant,
                _ => throw new UnauthorizedAccessException("Vui lòng đăng nhập để mở Tài chính.")
            };
            var context = new M3Helpers.SignedInUserContext(
                new UserIdentity(Session.UserID, Session.TenantID, Session.Username, role));
            var finance = M3.Module3Composition.CreateSql(context);
            using var form = new M3Forms.FrmModule3Demo(finance);
            form.ShowDialog(owner);
        }
        catch (Exception ex)
        {
            MessageBox.Show(owner, ex.Message, "Tài chính");
        }

        return Task.CompletedTask;
    }

    public static async Task OpenCommunityAsync(IWin32Window owner)
    {
        try
        {
            _community ??= await M4.Module4Composition.CreateMockAsync(CommunityContext);

            using var form =
                new M4Forms.FrmModule4Demo(_community, CommunityContext);

            form.ShowDialog(owner);
        }
        catch (Exception ex)
        {
            MessageBox.Show(owner, ex.Message, "Thông báo và An ninh (Demo)");
        }
    }
}