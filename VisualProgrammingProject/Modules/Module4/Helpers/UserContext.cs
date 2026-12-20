using VisualProgrammingProject.Modules.Module4.Models;

namespace VisualProgrammingProject.Modules.Module4.Helpers;

public sealed class SignedInUserContext(UserIdentity identity) : ICurrentUserContext
{
    public UserIdentity Current => identity;
}

// Module 1 can implement this interface using its authenticated session.
public interface ICurrentUserContext { UserIdentity Current { get; } }

public sealed class MockCurrentUserContext : ICurrentUserContext
{
    public static IReadOnlyList<UserIdentity> Accounts { get; } = Array.AsReadOnly(new[]
    {
        new UserIdentity(1, null, "Quản trị viên (Admin)", UserRole.Admin),
        new UserIdentity(2, 101, "Nguyễn An — P101 (Tenant)", UserRole.Tenant),
        new UserIdentity(3, 102, "Trần Bình — P102 (Tenant)", UserRole.Tenant)
    });
    public UserIdentity Current { get; private set; } = Accounts[0];
    public void SwitchTo(int userId) => Current = Accounts.Single(x => x.UserId == userId);
}

public sealed class AuthorizationService(ICurrentUserContext context)
{
    public UserIdentity Current => context.Current;
    public bool IsAdmin => Current.Role == UserRole.Admin;
    public void RequireAdmin()
    {
        if (!IsAdmin) throw new UnauthorizedAccessException("Chức năng này chỉ dành cho Admin.");
    }
    public int RequireTenant()
    {
        if (Current.Role != UserRole.Tenant || Current.TenantId is not > 0)
            throw new UnauthorizedAccessException("Hãy chọn tài khoản Tenant để thực hiện chức năng này.");
        return Current.TenantId.Value;
    }
}

internal static class InputRules
{
    public static string Required(string? value, string label, int max)
    {
        var text = value?.Trim() ?? "";
        if (text.Length == 0 || text.Length > max)
            throw new ArgumentException($"{label} phải có từ 1 đến {max} ký tự.");
        return text;
    }
    public static string Optional(string? value, string label, int max)
    {
        var text = value?.Trim() ?? "";
        if (text.Length > max) throw new ArgumentException($"{label} tối đa {max} ký tự.");
        return text;
    }
    public static T ValidEnum<T>(T value) where T : struct, Enum
        => Enum.IsDefined(value) ? value : throw new ArgumentException("Giá trị phân loại/trạng thái không hợp lệ.");
}
