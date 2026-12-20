using VisualProgrammingProject.Modules.Module4.DTO;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;

namespace VisualProgrammingProject.Modules.Module4.DAO.Mock;

// DAO mẫu: lưu trong bộ nhớ; trả bản sao để bên ngoài không sửa trực tiếp dữ liệu.
public sealed class MockLostFoundRepository : ILostFoundRepository
{
    private readonly List<LostFoundItemDTO> rows = new List<LostFoundItemDTO>();
    private readonly object gate = new object();
    private int nextId = 1;

    public Task<IReadOnlyList<LostFoundItemDTO>> ListAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            var result = new List<LostFoundItemDTO>();
            foreach (var row in rows)
            {
                result.Add(row.Copy());
            }
            return Task.FromResult<IReadOnlyList<LostFoundItemDTO>>(result);
        }
    }

    public Task<LostFoundItemDTO?> GetAsync(int id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (gate)
        {
            var row = rows.Find(x => x.Id == id);
            return Task.FromResult(row == null ? null : row.Copy());
        }
    }

    public Task<LostFoundItemDTO> AddAsync(LostFoundItemDTO item, CancellationToken ct = default)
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

    public Task UpdateAsync(LostFoundItemDTO item, CancellationToken ct = default)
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
