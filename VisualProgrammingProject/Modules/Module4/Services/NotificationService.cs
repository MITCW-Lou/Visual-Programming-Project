using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.Services;

public sealed class NotificationService(INotificationRepository repository, AuthorizationService auth)
{
    public async Task<IReadOnlyList<Notification>> SearchAsync(string query = "", NotificationCategory? category = null)
        => (await repository.ListAsync()).Where(x =>
            (category == null || x.Category == category) &&
            (x.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
             x.Content.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(x => x.CreatedAt).ToArray();
    public async Task<Notification> GetAsync(int id)
        => await repository.GetAsync(id) ?? throw new KeyNotFoundException("Thông báo không còn tồn tại.");
    public async Task SaveAsync(int? id, string title, string content, NotificationCategory category)
    {
        auth.RequireAdmin();
        title = InputRules.Required(title, "Tiêu đề", 200);
        content = InputRules.Required(content, "Nội dung", 4000);
        InputRules.ValidEnum(category);
        var now = DateTimeOffset.UtcNow;
        if (id is null) await repository.AddAsync(new(0, title, content, category, auth.Current.UserId, now, now));
        else
        {
            var old = await GetAsync(id.Value);
            await repository.UpdateAsync(old with { Title = title, Content = content, Category = category, UpdatedAt = now });
        }
    }
    public Task DeleteAsync(int id) { auth.RequireAdmin(); return repository.DeleteAsync(id); }
}
