using VisualProgrammingProject.Modules.Module4.Helpers;
using VisualProgrammingProject.Modules.Module4.Models;
using VisualProgrammingProject.Modules.Module4.Repositories.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.Services;

public sealed class MaintenanceService(IMaintenanceRepository repository, AuthorizationService auth)
{
    public async Task<IReadOnlyList<MaintenanceRequest>> SearchAsync(MaintenanceStatus? status = null)
    {
        int? tenantId = auth.IsAdmin ? null : auth.RequireTenant();
        return (await repository.ListAsync(tenantId)).Where(x => (tenantId == null || x.TenantId == tenantId) &&
            (status == null || x.Status == status)).OrderByDescending(x => x.CreatedAt).ToArray();
    }
    public async Task<MaintenanceRequest> GetAsync(int id)
    {
        var item = await repository.GetAsync(id) ?? throw new KeyNotFoundException("Yêu cầu không còn tồn tại.");
        if (!auth.IsAdmin && item.TenantId != auth.RequireTenant()) throw new UnauthorizedAccessException("Bạn chỉ được xem yêu cầu của bản thân.");
        return item;
    }
    public Task<MaintenanceRequest> CreateAsync(string room, string title, string description)
    {
        var tenantId = auth.RequireTenant();
        room = InputRules.Required(room, "Phòng", 50);
        title = InputRules.Required(title, "Tiêu đề", 200);
        description = InputRules.Required(description, "Mô tả", 4000);
        var now = DateTimeOffset.UtcNow;
        return repository.AddAsync(new(0, tenantId, room, title, description, MaintenanceStatus.Pending, "", now, now));
    }
    public async Task ProcessAsync(int id, MaintenanceStatus status, string notes)
    {
        auth.RequireAdmin(); InputRules.ValidEnum(status);
        notes = InputRules.Optional(notes, "Ghi chú xử lý", 4000);
        if (status is MaintenanceStatus.Completed or MaintenanceStatus.Rejected)
            notes = InputRules.Required(notes, "Ghi chú khi hoàn thành / từ chối", 4000);
        var old = await GetAsync(id);
        await repository.UpdateAsync(old with { Status = status, ProcessingNotes = notes, UpdatedAt = DateTimeOffset.UtcNow });
    }
}
