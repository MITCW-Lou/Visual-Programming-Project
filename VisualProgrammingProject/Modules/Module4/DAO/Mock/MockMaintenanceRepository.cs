using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.DAO.Mock;

// DAO mẫu: lưu trong bộ nhớ; trả bản sao để bên ngoài không sửa trực tiếp dữ liệu.
public sealed class MockMaintenanceRepository : IMaintenanceRepository
{
    private readonly List<MaintenanceRequestDTO> rows = new List<MaintenanceRequestDTO>();
    private readonly object gate = new object();
    private int nextId = 1;

    public Task<IReadOnlyList<MaintenanceRequestDTO>> ListAsync(int? tenantId = null, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            var result = new List<MaintenanceRequestDTO>();
            foreach (var row in rows)
            {
                if (tenantId != null && row.TenantId != tenantId) continue;
                result.Add(row.Copy());
            }
            return Task.FromResult<IReadOnlyList<MaintenanceRequestDTO>>(result);
        }
    }

    public Task<MaintenanceRequestDTO?> GetAsync(int id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            var row = rows.Find(x => x.Id == id);
            return Task.FromResult(row == null ? null : row.Copy());
        }
    }

    public Task<MaintenanceRequestDTO> AddAsync(MaintenanceRequestDTO item, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            var saved = item.Copy();
            saved.Id = nextId++;
            rows.Add(saved);
            return Task.FromResult(saved.Copy());
        }
    }

    public Task UpdateAsync(MaintenanceRequestDTO item, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            int index = rows.FindIndex(x => x.Id == item.Id);
            if (index < 0) throw new KeyNotFoundException("Dữ liệu không còn tồn tại.");
            rows[index] = item.Copy();
        }
        return Task.CompletedTask;
    }
}
