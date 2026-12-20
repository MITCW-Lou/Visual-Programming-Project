using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Modules.Module4.DAO.Interfaces;
using VisualProgrammingProject.Modules.Module4.DTO;

namespace VisualProgrammingProject.Modules.Module4.DAO;

internal static class SqlDao
{
    public static async Task<List<T>> Read<T>(string sql, Func<SqlDataReader,T> map, CancellationToken ct, int? id = null)
    {
        await using var db = Database.GetConnection();
        await db.OpenAsync(ct);
        using var cmd = new SqlCommand(sql, db);
        cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = (object?)id ?? DBNull.Value;
        await using var rows = await cmd.ExecuteReaderAsync(ct);
        var result = new List<T>();
        while (await rows.ReadAsync(ct)) result.Add(map(rows));
        return result;
    }

    public static async Task<int> Write(string sql, CancellationToken ct, params object?[] values)
    {
        await using var db = Database.GetConnection();
        await db.OpenAsync(ct);
        using var cmd = new SqlCommand(sql, db);
        for (int i = 0; i < values.Length; i++)
            cmd.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
        return (int)(await cmd.ExecuteScalarAsync(ct) ?? throw new KeyNotFoundException("Dữ liệu không còn tồn tại."));
    }
}

internal sealed class SqlNotificationDAO : INotificationRepository
{
    private const string Select = "SELECT NotificationID,Title,Content,Category,CreatedByUserID,CreatedAt,UpdatedAt FROM dbo.AppNotifications";
    private static NotificationDTO Map(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2),
        Enum.Parse<NotificationCategory>(r.GetString(3)), r.GetInt32(4), r.GetDateTimeOffset(5), r.GetDateTimeOffset(6));

    public async Task<IReadOnlyList<NotificationDTO>> ListAsync(CancellationToken ct = default)
        => await SqlDao.Read(Select, Map, ct);
    public async Task<NotificationDTO?> GetAsync(int id, CancellationToken ct = default)
        => (await SqlDao.Read(Select + " WHERE NotificationID=@id", Map, ct, id)).SingleOrDefault();
    public async Task<NotificationDTO> AddAsync(NotificationDTO x, CancellationToken ct = default)
    {
        x.Id = await SqlDao.Write("""
            INSERT dbo.AppNotifications(Title,Content,Category,CreatedByUserID,CreatedAt,UpdatedAt)
            OUTPUT inserted.NotificationID VALUES(@p0,@p1,@p2,@p3,@p4,@p5)
            """, ct, x.Title,x.Content,x.Category.ToString(),x.CreatedByUserId,x.CreatedAt,x.UpdatedAt);
        return x;
    }
    public Task UpdateAsync(NotificationDTO x, CancellationToken ct = default)
        => SqlDao.Write("""
            UPDATE dbo.AppNotifications SET Title=@p0,Content=@p1,Category=@p2,UpdatedAt=@p3
            OUTPUT inserted.NotificationID WHERE NotificationID=@p4
            """, ct,x.Title,x.Content,x.Category.ToString(),x.UpdatedAt,x.Id);
    public Task DeleteAsync(int id, CancellationToken ct = default)
        => SqlDao.Write("""
            SET XACT_ABORT ON;
            BEGIN TRAN;
            DELETE dbo.NotificationRecipients WHERE NotificationID=@p0;
            DELETE dbo.AppNotifications OUTPUT deleted.NotificationID WHERE NotificationID=@p0;
            COMMIT;
            """, ct,id);
}

internal sealed class SqlMaintenanceDAO : IMaintenanceRepository
{
    private const string Select = """
        SELECT m.RequestID,m.TenantID,COALESCE(m.RoomLabel,r.RoomName,''),m.Title,m.Description,m.Status,
               COALESCE(m.ProcessingNotes,''),m.CreatedAt,m.UpdatedAt
        FROM dbo.MaintenanceRequests m LEFT JOIN dbo.Rooms r ON r.RoomID=m.RoomID
        """;
    private static MaintenanceRequestDTO Map(SqlDataReader r) => new(r.GetInt32(0),r.GetInt32(1),r.GetString(2),
        r.GetString(3),r.GetString(4),Enum.Parse<MaintenanceStatus>(r.GetString(5)),r.GetString(6),r.GetDateTimeOffset(7),r.GetDateTimeOffset(8));
    public async Task<IReadOnlyList<MaintenanceRequestDTO>> ListAsync(int? tenantId = null, CancellationToken ct = default)
        => await SqlDao.Read(Select + " WHERE @id IS NULL OR m.TenantID=@id", Map, ct, tenantId);
    public async Task<MaintenanceRequestDTO?> GetAsync(int id, CancellationToken ct = default)
        => (await SqlDao.Read(Select + " WHERE m.RequestID=@id", Map, ct, id)).SingleOrDefault();
    public async Task<MaintenanceRequestDTO> AddAsync(MaintenanceRequestDTO x, CancellationToken ct = default)
    {
        x.Id = await SqlDao.Write("""
            INSERT dbo.MaintenanceRequests(TenantID,RoomID,RoomLabel,Title,Description,Status,CreatedAt,UpdatedAt)
            OUTPUT inserted.RequestID VALUES(@p0,(SELECT RoomID FROM dbo.Rooms WHERE RoomName=@p1),@p1,@p2,@p3,@p4,@p5,@p6)
            """,ct,x.TenantId,x.Room,x.Title,x.Description,x.Status.ToString(),x.CreatedAt,x.UpdatedAt);
        return x;
    }
    public Task UpdateAsync(MaintenanceRequestDTO x, CancellationToken ct = default)
        => SqlDao.Write("""
            UPDATE dbo.MaintenanceRequests SET Status=@p0,ProcessingNotes=@p1,UpdatedAt=@p2
            OUTPUT inserted.RequestID WHERE RequestID=@p3
            """,ct,x.Status.ToString(),x.ProcessingNotes,x.UpdatedAt,x.Id);
}

internal sealed class SqlLostFoundDAO : ILostFoundRepository
{
    private const string Select = """
        SELECT ItemID,PostedByUserID,TenantID,Title,Description,Location,Contact,ItemType,Status,CreatedAt,UpdatedAt
        FROM dbo.LostFoundItems
        """;
    private static LostFoundItemDTO Map(SqlDataReader r) => new(r.GetInt32(0),r.GetInt32(1),r.IsDBNull(2)?null:r.GetInt32(2),
        r.GetString(3),r.GetString(4),r.GetString(5),r.GetString(6),Enum.Parse<LostFoundType>(r.GetString(7)),
        Enum.Parse<LostFoundStatus>(r.GetString(8)),r.GetDateTimeOffset(9),r.GetDateTimeOffset(10));
    public async Task<IReadOnlyList<LostFoundItemDTO>> ListAsync(CancellationToken ct = default)
        => await SqlDao.Read(Select, Map, ct);
    public async Task<LostFoundItemDTO?> GetAsync(int id, CancellationToken ct = default)
        => (await SqlDao.Read(Select + " WHERE ItemID=@id", Map, ct, id)).SingleOrDefault();
    public async Task<LostFoundItemDTO> AddAsync(LostFoundItemDTO x, CancellationToken ct = default)
    {
        x.Id = await SqlDao.Write("""
            INSERT dbo.LostFoundItems(PostedByUserID,TenantID,Title,Description,Location,Contact,ItemType,Status,CreatedAt,UpdatedAt)
            OUTPUT inserted.ItemID VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9)
            """,ct,x.PostedByUserId,x.TenantId,x.Title,x.Description,x.Location,x.Contact,x.Type.ToString(),x.Status.ToString(),x.CreatedAt,x.UpdatedAt);
        return x;
    }
    public Task UpdateAsync(LostFoundItemDTO x, CancellationToken ct = default)
        => SqlDao.Write("UPDATE dbo.LostFoundItems SET Status=@p0,UpdatedAt=@p1 OUTPUT inserted.ItemID WHERE ItemID=@p2",
            ct,x.Status.ToString(),x.UpdatedAt,x.Id);
}

internal sealed class SqlAccessDAO : IAccessLogRepository, IAccessPermissionRepository
{
    public async Task<IReadOnlyList<AccessLogDTO>> ListAsync(CancellationToken ct = default)
        => await SqlDao.Read("SELECT AccessLogID,UserID,TenantID,OccurredAt,Result,DoorOpened,COALESCE(Reason,'') FROM dbo.AccessLogs",
            r => new AccessLogDTO(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetDateTimeOffset(3),
                Enum.Parse<AccessResult>(r.GetString(4)),r.GetBoolean(5),r.GetString(6)),ct);
    public async Task<AccessLogDTO> AddAsync(AccessLogDTO x, CancellationToken ct = default)
    {
        x.Id = await SqlDao.Write("""
            INSERT dbo.AccessLogs(UserID,TenantID,OccurredAt,Result,DoorOpened,Reason)
            OUTPUT inserted.AccessLogID VALUES(@p0,@p1,@p2,@p3,@p4,@p5)
            """,ct,x.UserId,x.TenantId,x.OccurredAt,x.Result.ToString(),x.DoorOpened,x.Reason);
        return x;
    }
    public async Task<AccessPermissionDTO?> GetAsync(int tenantId, CancellationToken ct = default)
        => (await SqlDao.Read("SELECT TenantID,IsGranted,ChangedByUserID,UpdatedAt FROM dbo.AccessPermissions WHERE TenantID=@id",
            r => new AccessPermissionDTO(r.GetInt32(0),r.GetBoolean(1),r.GetInt32(2),r.GetDateTimeOffset(3)),ct,tenantId)).SingleOrDefault();
    public Task SetAsync(AccessPermissionDTO x, CancellationToken ct = default)
        => SqlDao.Write("""
            SET XACT_ABORT ON;
            BEGIN TRAN;
            UPDATE dbo.AccessPermissions WITH (UPDLOCK,HOLDLOCK) SET IsGranted=@p1,ChangedByUserID=@p2,UpdatedAt=@p3 WHERE TenantID=@p0;
            IF @@ROWCOUNT=0 INSERT dbo.AccessPermissions(TenantID,IsGranted,ChangedByUserID,UpdatedAt) VALUES(@p0,@p1,@p2,@p3);
            COMMIT;
            SELECT @p0;
            """,ct,x.TenantId,x.IsGranted,x.ChangedByUserId,x.UpdatedAt);
}
