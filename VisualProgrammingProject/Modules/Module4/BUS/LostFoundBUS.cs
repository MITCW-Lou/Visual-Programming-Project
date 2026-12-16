using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.BUS;

public sealed class LostFoundBUS
{
    private readonly ILostFoundRepository dao;
    private readonly AuthorizationBUS auth;

    public LostFoundBUS(ILostFoundRepository dao, AuthorizationBUS auth)
    {
        this.dao = dao;
        this.auth = auth;
    }

    public async Task<IReadOnlyList<LostFoundItemDTO>> SearchAsync(string query = "", LostFoundType? type = null)
        => (await dao.ListAsync()).Where(x => (type == null || x.Type == type) &&
            (x.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
             x.Description.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
             x.Location.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(x => x.CreatedAt).ToArray();
    public async Task<LostFoundItemDTO> GetAsync(int id)
        => await dao.GetAsync(id) ?? throw new KeyNotFoundException("Tin đăng không còn tồn tại.");
    public Task<LostFoundItemDTO> CreateAsync(LostFoundItemDTO data)
    {
        string title = data.Title;
        string description = data.Description;
        string location = data.Location;
        string contact = data.Contact;
        LostFoundType type = data.Type;
        if (!auth.IsAdmin) auth.RequireTenant();
        title = InputRules.Required(title, "Tiêu đề", 200);
        description = InputRules.Required(description, "Mô tả", 4000);
        location = InputRules.Required(location, "Địa điểm", 200);
        contact = InputRules.Required(contact, "Liên hệ", 200);
        InputRules.ValidEnum(type);
        var now = DateTimeOffset.UtcNow;
        return dao.AddAsync(new(0, auth.Current.UserId, auth.Current.TenantId, title, description,
            location, contact, type, LostFoundStatus.Open, now, now));
    }
    public async Task UpdateStatusAsync(int id, LostFoundStatus status)
    {
        auth.RequireAdmin(); InputRules.ValidEnum(status);
        var old = await GetAsync(id);
        old.Status = status;
        old.UpdatedAt = DateTimeOffset.UtcNow;
        await dao.UpdateAsync(old);
    }
}
