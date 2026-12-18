using QRCoder;
using System.Text.Json;
using VietQR.Core;

namespace VisualProgrammingProject.Modules.Module3.Services;

internal sealed record PaymentQrAccount(string BankBin, string AccountNumber, string AccountName)
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SmartStay", "payment-account.json");

    public static PaymentQrAccount? Load() => File.Exists(SettingsPath)
        ? JsonSerializer.Deserialize<PaymentQrAccount>(File.ReadAllText(SettingsPath))
        : null;

    public void Save()
    {
        Validate();
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        var temporaryPath = Path.Combine(Path.GetDirectoryName(SettingsPath)!, Path.GetRandomFileName());
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(this));
            File.Move(temporaryPath, SettingsPath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    public byte[] CreateQr(decimal amount, string description)
    {
        Validate();
        if (amount <= 0 || amount != decimal.Truncate(amount))
            throw new ArgumentException("Số tiền VietQR phải là số nguyên dương tính bằng đồng.");

        var payload = VietQrPayload.CreateDynamic(VietQR.Core.BankBin.Create(BankBin),
            AccountNumber, amount: decimal.ToInt64(amount), description: description);
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        using var qr = new PngByteQRCode(data);
        return qr.GetGraphic(8);
    }

    private void Validate()
    {
        if (BankBin.Length != 6 || !BankBin.All(char.IsAsciiDigit))
            throw new ArgumentException("Mã BIN ngân hàng phải gồm đúng 6 chữ số.");
        if (AccountNumber.Length is < 1 or > 25 || !AccountNumber.All(char.IsAsciiDigit))
            throw new ArgumentException("Số tài khoản phải gồm từ 1 đến 25 chữ số.");
        if (string.IsNullOrWhiteSpace(AccountName))
            throw new ArgumentException("Vui lòng nhập tên chủ tài khoản.");
    }
}
