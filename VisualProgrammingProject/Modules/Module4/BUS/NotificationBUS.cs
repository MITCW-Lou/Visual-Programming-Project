using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.BUS;

public sealed class NotificationBUS
{
    private readonly INotificationRepository dao;
    private readonly AuthorizationBUS auth;

    public NotificationBUS(INotificationRepository dao, AuthorizationBUS auth)
    {
        this.dao = dao;
        this.auth = auth;
    }

    public async Task<IReadOnlyList<NotificationDTO>> SearchAsync(string query = "", NotificationCategory? category = null)
        => (await dao.ListAsync()).Where(x =>
            (category == null || x.Category == category) &&
            (x.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
             x.Content.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(x => x.CreatedAt).ToArray();
    public async Task<NotificationDTO> GetAsync(int id)
        => await dao.GetAsync(id) ?? throw new KeyNotFoundException("Thông báo không còn tồn tại.");
    public async Task SaveAsync(NotificationDTO data)
    {
        int? id = data.Id == 0 ? null : data.Id;
        string title = data.Title;
        string content = data.Content;
        NotificationCategory category = data.Category;
        auth.RequireAdmin();
        title = InputRules.Required(title, "Tiêu đề", 200);
        content = InputRules.Required(content, "Nội dung", 4000);
        InputRules.ValidEnum(category);
        var now = DateTimeOffset.UtcNow;
        if (id is null) await dao.AddAsync(new(0, title, content, category, auth.Current.UserId, now, now));
        else
        {
            var old = await GetAsync(id.Value);
            old.Title = title;
            old.Content = content;
            old.Category = category;
            old.UpdatedAt = now;
            await dao.UpdateAsync(old);
        }
    }
    public Task DeleteAsync(int id) { auth.RequireAdmin(); return dao.DeleteAsync(id); }
}
