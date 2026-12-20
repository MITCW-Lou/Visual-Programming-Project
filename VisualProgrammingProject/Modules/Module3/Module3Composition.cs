using VisualProgrammingProject.Modules.Module3.Repositories;
using VisualProgrammingProject.Modules.Module3.Helpers;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;
using VisualProgrammingProject.Modules.Module3.Repositories.Mock;
using VisualProgrammingProject.Modules.Module3.Services;

namespace VisualProgrammingProject.Modules.Module3;

public sealed class Module3Composition
{
    public AuthorizationService Authorization { get; }
    public InvoiceService Invoices { get; }
    public PaymentService Payments { get; }
    public DebtService Debt { get; }
    public RevenueService Revenue { get; }

    public Module3Composition(
        ICurrentUserContext context,
        ITenantBillingDirectory directory,
        IInvoiceRepository invoiceRepo,
        IPaymentRepository paymentRepo,
        IPaymentReminderRepository reminderRepo)
    {
        Authorization = new(context);
        Invoices = new(invoiceRepo, paymentRepo, directory, Authorization);
        Payments = new(paymentRepo, invoiceRepo, Authorization);
        Debt = new(invoiceRepo, paymentRepo, reminderRepo, directory, Authorization);
        Revenue = new(invoiceRepo, paymentRepo, Authorization);
    }

    internal static Module3Composition CreateSql(ICurrentUserContext context)
    {
        var repository = new SqlFinanceRepository();
        return new(context, repository, repository, repository, repository);
    }

    public static async Task<Module3Composition> CreateMockAsync(MockCurrentUserContext context)
    {
        var directory = new MockTenantBillingDirectory();
        var invoices = new MockInvoiceRepository();
        var payments = new MockPaymentRepository();
        var reminders = new MockPaymentReminderRepository();
        await MockSeedData.PopulateAsync(invoices, payments, reminders);
        return new(context, directory, invoices, payments, reminders);
    }
}
