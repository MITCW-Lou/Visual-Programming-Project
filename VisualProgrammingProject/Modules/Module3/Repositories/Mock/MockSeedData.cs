using VisualProgrammingProject.Modules.Module3.Models;
using VisualProgrammingProject.Modules.Module3.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module3.Repositories.Mock;

public static class MockSeedData
{
    public const decimal DefaultElectricityUnitPrice = 3_500m;
    public const decimal DefaultWaterUnitPrice = 15_000m;

    public static async Task PopulateAsync(
        IInvoiceRepository invoices,
        IPaymentRepository payments,
        IPaymentReminderRepository reminders)
    {
        var now = DateTimeOffset.Now;
        var currentMonth = now.Month;
        var currentYear = now.Year;
        var prevDate = now.AddMonths(-1);
        var prev2Date = now.AddMonths(-2);

        static decimal CalcTotal(decimal room, int eOld, int eNew, int wOld, int wNew, decimal service)
            => room + (eNew - eOld) * DefaultElectricityUnitPrice + (wNew - wOld) * DefaultWaterUnitPrice + service;

        // Kỳ 2 tháng trước: tất cả đã thanh toán đủ
        var i1 = await invoices.CreateAsync(new Invoice(
            0, 1001, 101, "P101", "Nguyễn An", prev2Date.Month, prev2Date.Year,
            3_200_000m, 1100, 1170, DefaultElectricityUnitPrice, 75, 80, DefaultWaterUnitPrice,
            150_000m, CalcTotal(3_200_000m, 1100, 1170, 75, 80, 150_000m),
            new DateTime(prev2Date.Year, prev2Date.Month, 10), InvoiceStatus.Paid,
            "Bao gồm wifi, rác và máy giặt chung", 1, now.AddMonths(-2), now.AddMonths(-2)));

        var i2 = await invoices.CreateAsync(new Invoice(
            0, 1002, 102, "P102", "Trần Bình", prev2Date.Month, prev2Date.Year,
            3_500_000m, 840, 910, DefaultElectricityUnitPrice, 50, 56, DefaultWaterUnitPrice,
            150_000m, CalcTotal(3_500_000m, 840, 910, 50, 56, 150_000m),
            new DateTime(prev2Date.Year, prev2Date.Month, 10), InvoiceStatus.Paid,
            "Bao gồm wifi, rác và máy giặt chung", 1, now.AddMonths(-2), now.AddMonths(-2)));

        var i3 = await invoices.CreateAsync(new Invoice(
            0, 1003, 103, "P103", "Lê Cường", prev2Date.Month, prev2Date.Year,
            3_000_000m, 500, 555, DefaultElectricityUnitPrice, 35, 39, DefaultWaterUnitPrice,
            120_000m, CalcTotal(3_000_000m, 500, 555, 35, 39, 120_000m),
            new DateTime(prev2Date.Year, prev2Date.Month, 10), InvoiceStatus.Paid,
            "Phí dịch vụ cơ bản", 1, now.AddMonths(-2), now.AddMonths(-2)));

        // Kỳ tháng trước: P101 & P103 đã trả, P102 quá hạn chưa trả đủ
        var i4 = await invoices.CreateAsync(new Invoice(
            0, 1001, 101, "P101", "Nguyễn An", prevDate.Month, prevDate.Year,
            3_200_000m, 1170, 1240, DefaultElectricityUnitPrice, 80, 85, DefaultWaterUnitPrice,
            150_000m, CalcTotal(3_200_000m, 1170, 1240, 80, 85, 150_000m),
            new DateTime(prevDate.Year, prevDate.Month, 10), InvoiceStatus.Paid,
            "Đã quyết toán kỳ trước", 1, now.AddMonths(-1), now.AddMonths(-1)));

        var i5Total = CalcTotal(3_500_000m, 910, 980, 56, 62, 150_000m);
        var i5 = await invoices.CreateAsync(new Invoice(
            0, 1002, 102, "P102", "Trần Bình", prevDate.Month, prevDate.Year,
            3_500_000m, 910, 980, DefaultElectricityUnitPrice, 56, 62, DefaultWaterUnitPrice,
            150_000m, i5Total,
            new DateTime(prevDate.Year, prevDate.Month, 10), InvoiceStatus.Overdue,
            "Mới đóng trước một phần, còn dư nợ quá hạn", 1, now.AddMonths(-1), now.AddDays(-5)));

        var i6 = await invoices.CreateAsync(new Invoice(
            0, 1003, 103, "P103", "Lê Cường", prevDate.Month, prevDate.Year,
            3_000_000m, 555, 610, DefaultElectricityUnitPrice, 39, 44, DefaultWaterUnitPrice,
            120_000m, CalcTotal(3_000_000m, 555, 610, 39, 44, 120_000m),
            new DateTime(prevDate.Year, prevDate.Month, 10), InvoiceStatus.Paid,
            "Đã chuyển khoản đúng hạn", 1, now.AddMonths(-1), now.AddMonths(-1)));

        // Kỳ tháng hiện tại: P101 chưa đóng (sắp tới hạn), P102 đóng một phần, P103 đã đóng đủ
        var i7 = await invoices.CreateAsync(new Invoice(
            0, 1001, 101, "P101", "Nguyễn An", currentMonth, currentYear,
            3_200_000m, 1240, 1325, DefaultElectricityUnitPrice, 85, 91, DefaultWaterUnitPrice,
            150_000m, CalcTotal(3_200_000m, 1240, 1325, 85, 91, 150_000m),
            now.Date.AddDays(3), InvoiceStatus.Unpaid,
            "Hóa đơn tháng hiện tại, sắp đến hạn đóng", 1, now.AddDays(-2), now.AddDays(-2)));

        var i8 = await invoices.CreateAsync(new Invoice(
            0, 1002, 102, "P102", "Trần Bình", currentMonth, currentYear,
            3_500_000m, 980, 1060, DefaultElectricityUnitPrice, 62, 69, DefaultWaterUnitPrice,
            150_000m, CalcTotal(3_500_000m, 980, 1060, 62, 69, 150_000m),
            now.Date.AddDays(5), InvoiceStatus.Partial,
            "Đã cọc trước 2.000.000 đ", 1, now.AddDays(-2), now.AddDays(-1)));

        var i9 = await invoices.CreateAsync(new Invoice(
            0, 1003, 103, "P103", "Lê Cường", currentMonth, currentYear,
            3_000_000m, 610, 668, DefaultElectricityUnitPrice, 44, 48, DefaultWaterUnitPrice,
            120_000m, CalcTotal(3_000_000m, 610, 668, 44, 48, 120_000m),
            now.Date.AddDays(5), InvoiceStatus.Paid,
            "Thanh toán sớm đầu tháng", 1, now.AddDays(-2), now.AddDays(-1)));

        // Lịch sử thanh toán tương ứng
        await payments.CreateAsync(new Payment(0, i1.Id, 101, "P101", "Nguyễn An", i1.BillingMonth, i1.BillingYear, i1.TotalAmount, now.AddMonths(-2).AddDays(2), PaymentMethod.BankTransfer, "Chuyển khoản Vietcombank", 1));
        await payments.CreateAsync(new Payment(0, i2.Id, 102, "P102", "Trần Bình", i2.BillingMonth, i2.BillingYear, i2.TotalAmount, now.AddMonths(-2).AddDays(3), PaymentMethod.Cash, "Thu tiền mặt tại phòng", 1));
        await payments.CreateAsync(new Payment(0, i3.Id, 103, "P103", "Lê Cường", i3.BillingMonth, i3.BillingYear, i3.TotalAmount, now.AddMonths(-2).AddDays(1), PaymentMethod.BankTransfer, "Chuyển khoản Momo", 1));

        await payments.CreateAsync(new Payment(0, i4.Id, 101, "P101", "Nguyễn An", i4.BillingMonth, i4.BillingYear, i4.TotalAmount, now.AddMonths(-1).AddDays(2), PaymentMethod.BankTransfer, "Chuyển khoản đủ kỳ trước", 1));
        await payments.CreateAsync(new Payment(0, i5.Id, 102, "P102", "Trần Bình", i5.BillingMonth, i5.BillingYear, 2_000_000m, now.AddMonths(-1).AddDays(5), PaymentMethod.Cash, "Đóng trước một phần kỳ trước", 1));
        await payments.CreateAsync(new Payment(0, i6.Id, 103, "P103", "Lê Cường", i6.BillingMonth, i6.BillingYear, i6.TotalAmount, now.AddMonths(-1).AddDays(1), PaymentMethod.BankTransfer, "Chuyển khoản đúng hạn", 1));

        await payments.CreateAsync(new Payment(0, i8.Id, 102, "P102", "Trần Bình", i8.BillingMonth, i8.BillingYear, 2_000_000m, now.AddDays(-1), PaymentMethod.BankTransfer, "Chuyển khoản đợt 1 tháng này", 1));
        await payments.CreateAsync(new Payment(0, i9.Id, 103, "P103", "Lê Cường", i9.BillingMonth, i9.BillingYear, i9.TotalAmount, now.AddDays(-1), PaymentMethod.BankTransfer, "Thanh toán đủ tháng này", 1));

        // Thông báo nhắc thanh toán mẫu
        await reminders.CreateAsync(new PaymentReminder(
            0, i7.Id, 101, 2, "P101", "Nguyễn An",
            $"Nhắc đóng tiền phòng kỳ {i7.BillingMonth:D2}/{i7.BillingYear}",
            $"Phòng P101 còn hóa đơn {i7.TotalAmount:N0} đ sắp đến hạn vào {i7.DueDate:dd/MM/yyyy}. Vui lòng thanh toán đúng hạn.",
            i7.TotalAmount, i7.DueDate, 1, now.AddHours(-6), false));

        await reminders.CreateAsync(new PaymentReminder(
            0, i5.Id, 102, 3, "P102", "Trần Bình",
            $"Cảnh báo quá hạn thanh toán kỳ {i5.BillingMonth:D2}/{i5.BillingYear}",
            $"Phòng P102 còn thiếu {(i5.TotalAmount - 2_000_000m):N0} đ đã quá hạn từ {i5.DueDate:dd/MM/yyyy}. Vui lòng thanh toán sớm.",
            i5.TotalAmount - 2_000_000m, i5.DueDate, 1, now.AddDays(-2), false));
    }
}
