using Microsoft.Data.SqlClient;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject.Preview;

public sealed partial class PreviewStore
{
    public bool UsesSql { get; }
    private SqlTransaction? transaction;

    internal PreviewStore(bool usesSql)
    {
        UsesSql = usesSql;
        Reload();
    }

    // Keep the existing form bindings. Reload before validation, then commit all related changes together.
    private T Change<T>(Func<T> action)
    {
        if (!UsesSql || transaction != null) return action();
        using var db = Database.GetConnection();
        db.Open();
        using var tx = db.BeginTransaction(System.Data.IsolationLevel.Serializable);
        transaction = tx;
        try
        {
            Exec("""
                DECLARE @rc int;
                EXEC @rc=sys.sp_getapplock @Resource='SmartStay.Store',@LockMode='Exclusive',@LockTimeout=5000;
                IF @rc<0 THROW 50001,'SmartStay is busy',1;
                """);
            Load(db);
            var result = action();
            tx.Commit();
            return result;
        }
        catch
        {
            if (tx.Connection != null) tx.Rollback();
            transaction = null;
            Load(db);
            throw;
        }
        finally { transaction = null; }
    }

    private void Change(Action action) => Change(() => { action(); return true; });

    private int Exec(string sql, params object?[] values)
    {
        if (transaction == null) throw new InvalidOperationException("Thiếu giao dịch SQL.");
        using var cmd = new SqlCommand(sql, transaction.Connection, transaction);
        for (int i = 0; i < values.Length; i++)
            cmd.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    internal void Reload()
    {
        if (!UsesSql) return;
        using var db = Database.GetConnection();
        db.Open();
        Load(db);
    }

    private void Load(SqlConnection db)
    {
        using var cmd = new SqlCommand("""
            SELECT u.UserID,t.TenantID,u.Username,COALESCE(t.FullName,u.Username),u.PasswordHash,u.Role,u.IsActive,
                   COALESCE(t.Phone,''),COALESCE(t.Email,''),COALESCE(t.CitizenID,'')
            FROM dbo.Users u LEFT JOIN dbo.Tenants t ON t.UserID=u.UserID;
            SELECT RoomID,RoomName,MonthlyRent,Capacity,Status,Floor,Area FROM dbo.Rooms;
            SELECT ContractID,TenantID,RoomID,StartDate,EndDate,RentPrice,Status FROM dbo.Contracts;
            SELECT MachineID,MachineName,Status FROM dbo.WashingMachines ORDER BY MachineID;
            SELECT BookingID,TenantID,MachineID,COALESCE(WashMode,N'Chưa chọn'),BookingStatus,EndTime FROM dbo.LaundryBookings;
            SELECT QueueID,TenantID,CreatedAt FROM dbo.LaundryQueue WHERE QueueStatus='Waiting';
            SELECT TenantID,Message,CreatedAt FROM dbo.LaundryNotifications ORDER BY NotificationID;
            """,db,transaction);
        using var r = cmd.ExecuteReader();
        Accounts.Clear();
        while (r.Read()) Accounts.Add(new(r.GetInt32(0),r.IsDBNull(1)?null:r.GetInt32(1),r.GetString(2),r.GetString(3),
            r.GetString(4),r.GetString(5),r.GetBoolean(6),r.GetString(7),r.GetString(8),r.GetString(9)));
        RefreshDirectory();
        if (Current != null)
        {
            var active = Accounts.Find(a => a.UserId == Current.UserId && a.Active && a.Role == Current.Role && a.TenantId == Current.TenantId);
            if (active == null) Logout(); else Current = active;
        }
        r.NextResult(); Rooms.Clear();
        while (r.Read()) Rooms.Add(new(r.GetInt32(0),r.GetString(1),r.GetDecimal(2),r.GetInt32(3),r.GetString(4)=="Maintenance",r.GetInt32(5),r.GetDecimal(6)));
        r.NextResult(); Contracts.Clear();
        while (r.Read()) Contracts.Add(new(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetDateTime(3),r.GetDateTime(4),r.GetDecimal(5),r.GetString(6)=="Active"));
        r.NextResult(); Machines.Clear();
        while (r.Read()) Machines.Add(new(r.GetInt32(0),r.GetString(1),r.GetString(2)=="Maintenance"));
        r.NextResult(); Washes.Clear();
        while (r.Read())
        {
            string status = r.GetString(4) switch
            {
                "Pending" or "Confirmed" => "Đã giữ chỗ", "InProgress" => "Đang giặt",
                "Completed" => "Hoàn thành", "Expired" => "Hết hạn giữ chỗ", _ => "Đã hủy"
            };
            Washes.Add(new(r.GetInt32(0),r.GetInt32(1),r.GetInt32(2),r.GetString(3),status,r.GetDateTime(5),0));
        }
        r.NextResult(); Queue.Clear();
        while (r.Read()) Queue.Add(new(r.GetInt32(0),r.GetInt32(1),r.GetDateTime(2)));
        r.NextResult(); Messages.Clear();
        while (r.Read()) Messages.Add(new(r.GetInt32(0),r.GetString(1),r.GetDateTime(2)));
    }

    private PreviewAccount StoreAccount(PreviewAccount x, bool create)
    {
        if (create)
        {
            int user = Exec("INSERT dbo.Users(Username,PasswordHash,Role,IsActive) OUTPUT inserted.UserID VALUES(@p0,@p1,'Tenant',1)",x.Username,x.PasswordHash);
            int tenant = Exec("INSERT dbo.Tenants(UserID,FullName,Phone,Email,CitizenID) OUTPUT inserted.TenantID VALUES(@p0,@p1,@p2,@p3,@p4)",
                user,x.Name,x.Phone,x.Email,x.CitizenId);
            return x with { UserId=user, TenantId=tenant };
        }
        Exec("""
            UPDATE dbo.Users SET Username=@p1,PasswordHash=@p2 WHERE UserID=@p0;
            UPDATE dbo.Tenants SET FullName=@p3,Phone=@p4,Email=@p5,CitizenID=@p6 WHERE UserID=@p0;
            """,x.UserId,x.Username,x.PasswordHash,x.Name,x.Phone,x.Email,x.CitizenId);
        return x;
    }

    private void RoomStatus(int id)
    {
        if (UsesSql) Exec("""
            UPDATE dbo.Rooms SET Status=CASE WHEN EXISTS(SELECT 1 FROM dbo.Contracts WHERE RoomID=@p0
            AND Status='Active' AND CAST(GETDATE() AS date) BETWEEN StartDate AND EndDate)
            THEN 'Occupied' ELSE 'Available' END WHERE RoomID=@p0 AND Status<>'Maintenance'
            """,id);
    }

    private void Notify(int tenant, string text)
    {
        var now = DateTime.Now;
        if (UsesSql) Exec("INSERT dbo.LaundryNotifications(TenantID,NotificationType,Message,CreatedAt) VALUES(@p0,'Booking',@p1,@p2)",tenant,text,now);
        Messages.Add(new(tenant,text,now));
    }

    private void CloseBooking(PreviewWash wash, string status, DateTime end)
    {
        if (!UsesSql) return;
        Exec("""
            UPDATE dbo.LaundryBookings SET BookingStatus=@p1,EndTime=@p2 WHERE BookingID=@p0;
            UPDATE dbo.WashingMachines SET Status='Available' WHERE MachineID=@p3;
            IF @p1='Completed'
                INSERT dbo.LaundryHistory(BookingID,MachineID,TenantID,StartTime,EndTime,Note)
                SELECT BookingID,MachineID,TenantID,StartTime,EndTime,WashMode FROM dbo.LaundryBookings WHERE BookingID=@p0;
            """,wash.Id,status,end,wash.MachineId);
    }
}
