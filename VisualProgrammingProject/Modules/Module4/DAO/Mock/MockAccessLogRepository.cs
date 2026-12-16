using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.DAO.Mock;

// DAO mẫu: lưu trong bộ nhớ; trả bản sao để bên ngoài không sửa trực tiếp dữ liệu.
public sealed class MockAccessLogRepository : IAccessLogRepository
{
    private readonly List<AccessLogDTO> rows = new List<AccessLogDTO>();
    private readonly object gate = new object();
    private int nextId = 1;

    public Task<IReadOnlyList<AccessLogDTO>> ListAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            var result = new List<AccessLogDTO>();
            foreach (var row in rows)
            {
                result.Add(row.Copy());
            }
            return Task.FromResult<IReadOnlyList<AccessLogDTO>>(result);
        }
    }

    public Task<AccessLogDTO> AddAsync(AccessLogDTO item, CancellationToken ct = default)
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
}
