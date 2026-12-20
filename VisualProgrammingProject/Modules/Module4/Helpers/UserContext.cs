using VisualProgrammingProject.Modules.Module4.DTO;

namespace VisualProgrammingProject.Modules.Module4.Helpers;

public sealed class SignedInUserContext(UserIdentityDTO identity) : ICurrentUserContext
{
    public UserIdentityDTO Current => identity;
}
// Module 1 can implement this interface using its authenticated session.
public interface ICurrentUserContext { UserIdentityDTO Current { get; } }

public sealed class MockCurrentUserContext : ICurrentUserContext
{
    private static readonly IReadOnlyList<UserIdentityDTO> accounts = Array.AsReadOnly(new[]
    {
        new UserIdentityDTO(1, null, "Quản trị viên (Admin)", UserRole.Admin),
        new UserIdentityDTO(2, 101, "Nguyễn An — P101 (Tenant)", UserRole.Tenant),
        new UserIdentityDTO(3, 102, "Trần Bình — P102 (Tenant)", UserRole.Tenant)
    });
    public static IReadOnlyList<UserIdentityDTO> Accounts => accounts.Select(x => x.Copy()).ToArray();
    private UserIdentityDTO current = accounts[0].Copy();
    public UserIdentityDTO Current => current.Copy();
    public void SwitchTo(int userId) => current = accounts.Single(x => x.UserId == userId).Copy();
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
