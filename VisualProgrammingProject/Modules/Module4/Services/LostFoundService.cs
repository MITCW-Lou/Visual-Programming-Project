using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.Services;

public sealed class LostFoundService(ILostFoundRepository repository, AuthorizationService auth)
{
    public async Task<IReadOnlyList<LostFoundItem>> SearchAsync(string query = "", LostFoundType? type = null)
        => (await repository.ListAsync()).Where(x => (type == null || x.Type == type) &&
            (x.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
             x.Description.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
             x.Location.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(x => x.CreatedAt).ToArray();
    public async Task<LostFoundItem> GetAsync(int id)
        => await repository.GetAsync(id) ?? throw new KeyNotFoundException("Tin đăng không còn tồn tại.");
    public Task<LostFoundItem> CreateAsync(string title, string description, string location, string contact, LostFoundType type)
    {
        if (!auth.IsAdmin) auth.RequireTenant();
        title = InputRules.Required(title, "Tiêu đề", 200);
        description = InputRules.Required(description, "Mô tả", 4000);
        location = InputRules.Required(location, "Địa điểm", 200);
        contact = InputRules.Required(contact, "Liên hệ", 200);
        InputRules.ValidEnum(type);
        var now = DateTimeOffset.UtcNow;
        return repository.AddAsync(new(0, auth.Current.UserId, auth.Current.TenantId, title, description,
            location, contact, type, LostFoundStatus.Open, now, now));
    }
    public async Task UpdateStatusAsync(int id, LostFoundStatus status)
    {
        auth.RequireAdmin(); InputRules.ValidEnum(status);
        var old = await GetAsync(id);
        await repository.UpdateAsync(old with { Status = status, UpdatedAt = DateTimeOffset.UtcNow });
    }
}
