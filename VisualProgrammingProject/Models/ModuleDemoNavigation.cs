using System;
using System.Threading.Tasks;
using System.Windows.Forms;

using M3 = VisualProgrammingProject.Modules.Module3;
using M3Forms = VisualProgrammingProject.Modules.Module3.Forms;
using M3Helpers = VisualProgrammingProject.Modules.Module3.Helpers;

using M4 = VisualProgrammingProject.Modules.Module4;
using M4Forms = VisualProgrammingProject.Modules.Module4.Forms;
using M4Helpers = VisualProgrammingProject.Modules.Module4.Helpers;

namespace VisualProgrammingProject.Modules;

public static class ModuleDemoNavigation
{
    private static readonly M3Helpers.MockCurrentUserContext FinanceContext = new();
    private static M3.Module3Composition? _finance;

    private static readonly M4Helpers.MockCurrentUserContext CommunityContext = new();
    private static M4.Module4Composition? _community;

    public static async Task OpenFinanceAsync(IWin32Window owner)
    {
        try
        {
            _finance ??= await M3.Module3Composition.CreateMockAsync(FinanceContext);

            using var form =
                new M3Forms.FrmModule3Demo(_finance, FinanceContext);

            form.ShowDialog(owner);
        }
        catch (Exception ex)
        {
            MessageBox.Show(owner, ex.Message, "Tài chính (Demo)");
        }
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