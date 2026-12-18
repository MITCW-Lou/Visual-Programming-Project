using System.Globalization;
using VisualProgrammingProject.Modules.Module3.Models;

namespace VisualProgrammingProject.Modules.Module3.Helpers;

public static class DisplayText
{
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static string Currency(decimal amount)
        => string.Format(ViCulture, "{0:N0} đ", amount);

    public static string Label(Enum value) => value switch
    {
        UserRole.Admin => "Quản trị viên (Admin)",
        UserRole.Tenant => "Người thuê (Tenant)",
        InvoiceStatus.Unpaid => "Chưa thanh toán",
        InvoiceStatus.Partial => "Thanh toán một phần",
        InvoiceStatus.Paid => "Đã thanh toán",
        InvoiceStatus.Overdue => "Quá hạn",
        PaymentMethod.Cash => "Tiền mặt",
        PaymentMethod.BankTransfer => "Chuyển khoản",
        _ => value.ToString()
    };
}
