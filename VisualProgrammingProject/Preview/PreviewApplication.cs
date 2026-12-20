using VisualProgrammingProject.Modules.Module3;
using VisualProgrammingProject.Modules.Module4;
using VisualProgrammingProject.Modules.Module4.DAO;
using M3Mock = VisualProgrammingProject.Modules.Module3.Repositories.Mock;
using M4Mock = VisualProgrammingProject.Modules.Module4.DAO.Mock;

namespace VisualProgrammingProject.Preview;

public sealed class PreviewApplication
{
    public PreviewStore Store { get; }
    public Module3Composition Finance { get; }
    public Module4Composition Community { get; }
    private PreviewApplication(PreviewStore store, Module3Composition finance, Module4Composition community)
    { Store = store; Finance = finance; Community = community; }
    public static PreviewApplication CreateSql()
    {
        var store = new PreviewStore(usesSql: true);
        var access = new SqlAccessDAO();
        var community = new Module4Composition(store, new SqlNotificationDAO(), new SqlMaintenanceDAO(),
            new SqlLostFoundDAO(), access, access, store.AccessTenants);
        return new(store, Module3Composition.CreateSql(store), community);
    }

    public static async Task<PreviewApplication> CreateAsync()
    {
        var store = new PreviewStore();
        var invoices = new M3Mock.MockInvoiceRepository(); var payments = new M3Mock.MockPaymentRepository(); var reminders = new M3Mock.MockPaymentReminderRepository();
        await M3Mock.MockSeedData.PopulateAsync(invoices, payments, reminders);
        var finance = new Module3Composition(store, store, invoices, payments, reminders);
        var notifications = new M4Mock.MockNotificationRepository(); var maintenance = new M4Mock.MockMaintenanceRepository(); var lostFound = new M4Mock.MockLostFoundRepository(); var permissions = new M4Mock.MockAccessPermissionRepository();
        await M4Mock.MockSeedData.PopulateAsync(notifications, maintenance, lostFound, permissions);
        var community = new Module4Composition(store, notifications, maintenance, lostFound, new M4Mock.MockAccessLogRepository(), permissions, store.AccessTenants);
        return new(store, finance, community);
    }
}
