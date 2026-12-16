using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.BUS;

public sealed class MaintenanceBUS
{
    private readonly IMaintenanceRepository dao;
    private readonly AuthorizationBUS auth;

    public MaintenanceBUS(IMaintenanceRepository dao, AuthorizationBUS auth)
    {
        this.dao = dao;
        this.auth = auth;
    }

    public async Task<IReadOnlyList<MaintenanceRequestDTO>> SearchAsync(MaintenanceStatus? status = null)
    {
        int? tenantId = auth.IsAdmin ? null : auth.RequireTenant();
        return (await dao.ListAsync(tenantId)).Where(x => (tenantId == null || x.TenantId == tenantId) &&
            (status == null || x.Status == status)).OrderByDescending(x => x.CreatedAt).ToArray();
    }
    public async Task<MaintenanceRequestDTO> GetAsync(int id)
    {
        var item = await dao.GetAsync(id) ?? throw new KeyNotFoundException("Yêu cầu không còn tồn tại.");
        if (!auth.IsAdmin && item.TenantId != auth.RequireTenant()) throw new UnauthorizedAccessException("Bạn chỉ được xem yêu cầu của bản thân.");
        return item;
    }
    public Task<MaintenanceRequestDTO> CreateAsync(MaintenanceRequestDTO data)
    {
        string room = data.Room;
        string title = data.Title;
        string description = data.Description;
        var tenantId = auth.RequireTenant();
        room = InputRules.Required(room, "Phòng", 50);
        title = InputRules.Required(title, "Tiêu đề", 200);
        description = InputRules.Required(description, "Mô tả", 4000);
        var now = DateTimeOffset.UtcNow;
        return dao.AddAsync(new(0, tenantId, room, title, description, MaintenanceStatus.Pending, "", now, now));
    }
    public async Task ProcessAsync(int id, MaintenanceStatus status, string notes)
    {
        auth.RequireAdmin(); InputRules.ValidEnum(status);
        notes = InputRules.Optional(notes, "Ghi chú xử lý", 4000);
        if (status is MaintenanceStatus.Completed or MaintenanceStatus.Rejected)
            notes = InputRules.Required(notes, "Ghi chú khi hoàn thành / từ chối", 4000);
        var old = await GetAsync(id);
        old.Status = status;
        old.ProcessingNotes = notes;
        old.UpdatedAt = DateTimeOffset.UtcNow;
        await dao.UpdateAsync(old);
    }
}
