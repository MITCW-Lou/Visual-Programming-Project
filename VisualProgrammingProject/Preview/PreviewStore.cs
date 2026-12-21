using VisualProgrammingProject.Helpers;
using VisualProgrammingProject.Models;
using M3 = VisualProgrammingProject.Modules.Module3.Models;
using M4 = VisualProgrammingProject.Modules.Module4.DTO;

namespace VisualProgrammingProject.Preview;

public sealed record PreviewAccount(int UserId, int? TenantId, string Username, string Name, string PasswordHash, string Role, bool Active, string Phone = "", string Email = "", string CitizenId = "");
public sealed record PreviewRoom(int Id, string Name, decimal Price, int Capacity, bool Maintenance, int Floor = 1, decimal Area = 20);
public sealed record PreviewContract(int Id, int TenantId, int RoomId, DateTime Start, DateTime End, decimal Price, bool Active);
public sealed record PreviewMachine(int Id, string Name, bool Maintenance);
public sealed record PreviewWash(int Id, int TenantId, int MachineId, string Mode, string Status, DateTime Due, decimal Fee);
public sealed record PreviewQueue(int Id, int TenantId, DateTime Created);
public sealed record PreviewMessage(int TenantId, string Text, DateTime Created);

// Shared Guna form state. SQL writes run in PreviewStore.Sql.cs. Tests use the parameterless constructor.
public sealed partial class PreviewStore :
    VisualProgrammingProject.Modules.Module3.Helpers.ICurrentUserContext,
    VisualProgrammingProject.Modules.Module4.Helpers.ICurrentUserContext,
    VisualProgrammingProject.Modules.Module3.Repositories.Interfaces.ITenantBillingDirectory
{
    public List<PreviewAccount> Accounts { get; } = [];
    public List<PreviewRoom> Rooms { get; } = [];
    public List<PreviewContract> Contracts { get; } = [];
    public List<PreviewMachine> Machines { get; } = [];
    public List<PreviewWash> Washes { get; } = [];
    public List<PreviewQueue> Queue { get; } = [];
    public List<PreviewMessage> Messages { get; } = [];
    public List<M4.UserIdentityDTO> AccessTenants { get; } = [];
    public PreviewAccount? Current { get; private set; }
    public bool IsAdmin => Current?.Role == "Admin";
    private int nextUser = 5, nextTenant = 104, nextRoom = 5, nextContract = 1004, nextMachine = 4, nextWash = 1, nextQueue = 1;

    M3.UserIdentity VisualProgrammingProject.Modules.Module3.Helpers.ICurrentUserContext.Current
    {
        get { var u = RequireUser(); return new(u.UserId, u.TenantId, u.Name, IsAdmin ? M3.UserRole.Admin : M3.UserRole.Tenant); }
    }
    M4.UserIdentityDTO VisualProgrammingProject.Modules.Module4.Helpers.ICurrentUserContext.Current
    {
        get { var u = RequireUser(); return new(u.UserId, u.TenantId, u.Name, IsAdmin ? M4.UserRole.Admin : M4.UserRole.Tenant); }
    }
    public PreviewStore()
    {
        Accounts.Add(new(1, null, "admin", "Quản trị viên", PasswordHelper.HashPassword("Admin@123"), "Admin", true));
        string[] names = ["Nguyễn An", "Trần Bình", "Lê Cường"];
        decimal[] prices = [3200000m, 3500000m, 3000000m];
        for (int i = 0; i < 3; i++)
        {
            Accounts.Add(new(i + 2, i + 101, "tenant" + (i + 1), names[i], PasswordHelper.HashPassword("Tenant@123"), "Tenant", true));
            Rooms.Add(new(i + 1, "P" + (i + 101), prices[i], 2, false));
            Contracts.Add(new(i + 1001, i + 101, i + 1, DateTime.Today.AddMonths(-2), DateTime.Today.AddMonths(10), prices[i], true));
        }
        Rooms.Add(new(4, "P104", 2800000m, 2, false));
        Machines.AddRange([new(1, "Máy giặt 01", false), new(2, "Máy giặt 02", false), new(3, "Máy giặt 03", true)]);
        RefreshDirectory();
    }
    public bool Login(string username, string password)
    {
        Reload();
        var user = Accounts.Find(x => x.Active && x.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
        if (user == null || !PasswordHelper.VerifyPassword(password, user.PasswordHash)) return false;
        Current = user; Session.UserID = user.UserId; Session.TenantID = user.TenantId; Session.Username = user.Username; Session.Role = user.Role;
        return true;
    }
    public void Logout() { Current = null; Session.Clear(); }
    public PreviewAccount RequireUser()
    {
        if (Current is null || !Accounts.Any(x => x.UserId == Current.UserId && x.Active)) throw new UnauthorizedAccessException("Hãy đăng nhập bằng tài khoản đang hoạt động.");
        return Current;
    }
    public void RequireAdmin() { RequireUser(); if (!IsAdmin) throw new UnauthorizedAccessException("Chỉ Admin được thực hiện thao tác này."); }
    public int RequireTenant()
    {
        var user = RequireUser();
        if (IsAdmin || user.TenantId == null) throw new UnauthorizedAccessException("Hãy đăng nhập tài khoản Tenant.");
        return user.TenantId.Value;
    }
    private static string Required(string text, string label)
    {
        text = text.Trim(); if (text.Length == 0 || text.Length > 200) throw new ArgumentException(label + " cần từ 1 đến 200 ký tự."); return text;
    }
    public string TenantName(int id) => Accounts.Find(x => x.TenantId == id)?.Name ?? $"Tenant {id}";
    public string RoomName(int id) => Rooms.Find(x => x.Id == id)?.Name ?? "—";
    public PreviewAccount SaveTenant(int? id, string username, string name, string password, string phone = "", string email = "", string citizenId = "")
        => Change(() => SaveTenantCore(id, username, name, password, phone, email, citizenId));

    private PreviewAccount SaveTenantCore(int? id, string username, string name, string password, string phone = "", string email = "", string citizenId = "")
    {
        RequireAdmin(); username = Required(username, "Tài khoản"); name = Required(name, "Họ tên");
        if (Accounts.Any(x => x.UserId != id && x.Username.Equals(username, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("Tên đăng nhập đã tồn tại.");
        var old = id == null ? null : Accounts.Single(x => x.UserId == id && x.Role == "Tenant");
        if (old == null || password.Length > 0)
        {
            if (password.Length < 6 || password.Length > 100) throw new ArgumentException("Mật khẩu phải có 6–100 ký tự.");
        }
        var saved = new PreviewAccount(old?.UserId ?? nextUser++, old?.TenantId ?? nextTenant++, username, name,
            password.Length > 0 ? PasswordHelper.HashPassword(password) : old!.PasswordHash, "Tenant", old?.Active ?? true, phone.Trim(), email.Trim(), citizenId.Trim());
        if (UsesSql) saved = StoreAccount(saved,old == null);
        if (old != null) Accounts.Remove(old); Accounts.Add(saved); RefreshDirectory(); return saved;
    }
    public void ToggleTenant(int userId)
        => Change(() => ToggleTenantCore(userId));

    private void ToggleTenantCore(int userId)
    {
        RequireAdmin(); var old = Accounts.Single(x => x.UserId == userId && x.Role == "Tenant");
        if (UsesSql) Exec("UPDATE dbo.Users SET IsActive=@p0 WHERE UserID=@p1",!old.Active,userId);
        Accounts[Accounts.IndexOf(old)] = old with { Active = !old.Active }; RefreshDirectory();
    }
    private void RefreshDirectory()
    {
        AccessTenants.Clear();
        foreach (var user in Accounts.Where(x => x.Role == "Tenant" && x.Active)) AccessTenants.Add(new(user.UserId, user.TenantId, user.Name, M4.UserRole.Tenant));
    }
    public PreviewRoom SaveRoom(int? id, string name, decimal price, int capacity, bool maintenance, int floor = 1, decimal area = 20)
        => Change(() => SaveRoomCore(id, name, price, capacity, maintenance, floor, area));

    private PreviewRoom SaveRoomCore(int? id, string name, decimal price, int capacity, bool maintenance, int floor = 1, decimal area = 20)
    {
        RequireAdmin(); name = Required(name, "Tên phòng");
        if (price < 0 || capacity < 1 || capacity > 20) throw new ArgumentException("Giá phải >= 0, sức chứa từ 1 đến 20.");
        if (floor < 0 || area <= 0) throw new ArgumentException("Tầng phải >= 0 và diện tích phải > 0.");
        if (Rooms.Any(x => x.Id != id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("Tên phòng đã tồn tại.");
        var old = id == null ? null : Rooms.Single(x => x.Id == id);
        if (ActiveContracts().Count(x => x.RoomId == id) > capacity) throw new ArgumentException("Sức chứa nhỏ hơn số người đang thuê.");
        var saved = new PreviewRoom(old?.Id ?? nextRoom++, name, price, capacity, maintenance, floor, area);
        if (UsesSql)
        {
            string status = maintenance ? "Maintenance" : "Available";
            if (old == null)
                saved = saved with { Id = Exec("INSERT dbo.Rooms(RoomName,MonthlyRent,Capacity,Status,Floor,Area) OUTPUT inserted.RoomID VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",name,price,capacity,status,floor,area) };
            else
                Exec("UPDATE dbo.Rooms SET RoomName=@p0,MonthlyRent=@p1,Capacity=@p2,Status=@p3,Floor=@p4,Area=@p5 WHERE RoomID=@p6",name,price,capacity,status,floor,area,id);
            RoomStatus(saved.Id);
        }
        if (old != null) Rooms.Remove(old); Rooms.Add(saved); return saved;
    }
    public void DeleteRoom(int id)
        => Change(() => DeleteRoomCore(id));

    private void DeleteRoomCore(int id)
    {
        RequireAdmin(); if (Contracts.Any(x => x.RoomId == id)) throw new ArgumentException("Không xóa phòng đã có hợp đồng; hãy đánh dấu bảo trì.");
        if (UsesSql) Exec("DELETE dbo.Rooms WHERE RoomID=@p0",id);
        if (Rooms.RemoveAll(x => x.Id == id) == 0) throw new ArgumentException("Không tìm thấy phòng.");
    }
    private IEnumerable<PreviewContract> ActiveContracts() => Contracts.Where(x => x.Active && x.Start <= DateTime.Today && x.End >= DateTime.Today);
    public PreviewContract AddContract(int tenantId, int roomId, DateTime start, DateTime end, decimal price)
        => Change(() => AddContractCore(tenantId, roomId, start, end, price));

    private PreviewContract AddContractCore(int tenantId, int roomId, DateTime start, DateTime end, decimal price)
    {
        RequireAdmin();
        if (!Accounts.Any(x => x.TenantId == tenantId && x.Active)) throw new ArgumentException("Người thuê không hợp lệ/đã khóa.");
        var room = Rooms.Single(x => x.Id == roomId);
        if (end.Date < start.Date || price < 0) throw new ArgumentException("Ngày kết thúc hoặc tiền thuê không hợp lệ.");
        if (room.Maintenance) throw new ArgumentException("Phòng đang bảo trì.");
        if (Contracts.Any(x => x.Active && x.TenantId == tenantId && x.Start <= end && x.End >= start)) throw new ArgumentException("Người thuê đã có hợp đồng trùng thời gian.");
        if (Contracts.Count(x => x.Active && x.RoomId == roomId && x.Start <= end && x.End >= start) >= room.Capacity) throw new ArgumentException("Phòng đã đủ sức chứa trong thời gian này.");
        var contract = new PreviewContract(nextContract++, tenantId, roomId, start.Date, end.Date, price, true);
        if (UsesSql)
        {
            contract = contract with { Id = Exec("INSERT dbo.Contracts(TenantID,RoomID,StartDate,EndDate,RentPrice,Status) OUTPUT inserted.ContractID VALUES(@p0,@p1,@p2,@p3,@p4,'Active')",tenantId,roomId,start.Date,end.Date,price) };
            RoomStatus(roomId);
        }
        Contracts.Add(contract); return contract;
    }
    public void ExtendContract(int id, DateTime end)
        => Change(() => ExtendContractCore(id, end));

    private void ExtendContractCore(int id, DateTime end)
    {
        RequireAdmin(); var old = Contracts.Single(x => x.Id == id);
        if (!old.Active || end.Date <= old.End) throw new ArgumentException("Hợp đồng phải còn hiệu lực và ngày mới phải sau ngày kết thúc cũ.");
        if (Contracts.Any(x => x.Id != id && x.Active && x.TenantId == old.TenantId && x.Start <= end && x.End > old.End)) throw new ArgumentException("Trùng lịch hợp đồng tiếp theo của người thuê.");
        var room = Rooms.Single(x => x.Id == old.RoomId);
        if (Contracts.Count(x => x.Id != id && x.Active && x.RoomId == old.RoomId && x.Start <= end && x.End > old.End) >= room.Capacity) throw new ArgumentException("Không đủ sức chứa để gia hạn.");
        if (UsesSql) Exec("UPDATE dbo.Contracts SET EndDate=@p0 WHERE ContractID=@p1",end.Date,id);
        RoomStatus(old.RoomId);
        Contracts[Contracts.IndexOf(old)] = old with { End = end.Date };
    }
    public void EndContract(int id)
        => Change(() => EndContractCore(id));

    private void EndContractCore(int id)
    {
        RequireAdmin(); var old = Contracts.Single(x => x.Id == id);
        if (UsesSql) Exec("UPDATE dbo.Contracts SET Status='Cancelled' WHERE ContractID=@p0",id);
        RoomStatus(old.RoomId);
        Contracts[Contracts.IndexOf(old)] = old with { Active = false };
    }
    public Task<IReadOnlyList<M3.TenantRoomInfo>> ListActiveContractsAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        IReadOnlyList<M3.TenantRoomInfo> result = ActiveContracts().Where(x => Accounts.Any(u => u.TenantId == x.TenantId && u.Active)).Select(x =>
        {
            var user = Accounts.Single(u => u.TenantId == x.TenantId);
            return new M3.TenantRoomInfo(x.TenantId, user.UserId, x.Id, user.Name, RoomName(x.RoomId), x.Price, 150000m, 0, 0);
        }).ToArray();
        return Task.FromResult(result);
    }
    public async Task<M3.TenantRoomInfo?> GetByTenantIdAsync(int tenantId, CancellationToken ct = default)
        => (await ListActiveContractsAsync(ct)).FirstOrDefault(x => x.TenantId == tenantId);

    public void SaveMachine(int? id, string name, bool maintenance)
        => Change(() => SaveMachineCore(id, name, maintenance));

    private void SaveMachineCore(int? id, string name, bool maintenance)
    {
        RequireAdmin(); name = Required(name, "Tên máy");
        if (Machines.Any(x => x.Id != id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new ArgumentException("Tên máy đã tồn tại.");
        if (id != null && Washes.Any(x => x.MachineId == id && IsLive(x))) throw new ArgumentException("Máy đang có lượt đặt/giặt.");
        string status = maintenance ? "Maintenance" : "Available";
        if (UsesSql && id != null) Exec("UPDATE dbo.WashingMachines SET MachineName=@p0,Status=@p1 WHERE MachineID=@p2",name,status,id);
        if (id == null)
        {
            int key = UsesSql ? Exec("INSERT dbo.WashingMachines(MachineName,Status) OUTPUT inserted.MachineID VALUES(@p0,@p1)",name,status) : nextMachine++;
            Machines.Add(new(key,name,maintenance));
        }
        else { var old = Machines.Single(x => x.Id == id); Machines[Machines.IndexOf(old)] = old with { Name = name, Maintenance = maintenance }; }
        ProcessQueue();
    }
    public void DeleteMachine(int id)
        => Change(() => DeleteMachineCore(id));

    private void DeleteMachineCore(int id)
    {
        RequireAdmin(); if (Washes.Any(x => x.MachineId == id)) throw new ArgumentException("Máy có lịch sử không thể xóa; hãy đặt bảo trì.");
        if (UsesSql) Exec("DELETE dbo.WashingMachines WHERE MachineID=@p0",id);
        Machines.RemoveAll(x => x.Id == id);
    }
    public static bool IsLive(PreviewWash wash) => wash.Status is "Đã giữ chỗ" or "Đang giặt";
    public string MachineStatus(int id)
    {
        if (Machines.Single(x => x.Id == id).Maintenance) return "Bảo trì";
        return Washes.Find(x => x.MachineId == id && IsLive(x))?.Status ?? "Sẵn sàng";
    }
    public PreviewWash Reserve(int machineId)
        => Change(() => ReserveCore(machineId));

    private PreviewWash ReserveCore(int machineId)
    {
        var tenantId = RequireTenant(); Tick();
        if (!ActiveContracts().Any(x => x.TenantId == tenantId)) throw new ArgumentException("Cần hợp đồng thuê đang hiệu lực để đặt máy.");
        if (Washes.Any(x => x.TenantId == tenantId && IsLive(x)) || Queue.Any(x => x.TenantId == tenantId)) throw new ArgumentException("Bạn đã có lượt giặt hoặc đang xếp hàng.");
        if (MachineStatus(machineId) != "Sẵn sàng") throw new ArgumentException("Máy không còn sẵn sàng.");
        return ReserveFor(tenantId, machineId);
    }
    private PreviewWash ReserveFor(int tenantId, int machineId)
    {
        var wash = new PreviewWash(nextWash++, tenantId, machineId, "Chưa chọn", "Đã giữ chỗ", DateTime.Now.AddMinutes(5), 0);
        if (UsesSql)
        {
            int key = Exec("INSERT dbo.LaundryBookings(TenantID,MachineID,StartTime,EndTime,BookingStatus,ReservationExpiresAt) OUTPUT inserted.BookingID VALUES(@p0,@p1,GETDATE(),@p2,'Confirmed',@p2)",tenantId,machineId,wash.Due);
            wash = wash with { Id=key };
            Exec("UPDATE dbo.WashingMachines SET Status='InUse' WHERE MachineID=@p0",machineId);
        }
        Washes.Add(wash); Notify(tenantId, $"Đã giữ {Machines.Single(x => x.Id == machineId).Name}. Xác nhận giặt trong 15 phút."); return wash;
    }
    public void StartWash(int id, string mode)
        => Change(() => StartWashCore(id, mode));

    private void StartWashCore(int id, string mode)
    {
        int tenantId = RequireTenant(); Tick(); var old = Washes.Single(x => x.Id == id && x.TenantId == tenantId);
        if (old.Status != "Đã giữ chỗ") throw new ArgumentException("Chỉ có thể bắt đầu lượt đang giữ chỗ.");
        string code = mode switch { "Nhanh" => "QUICK", "Thường" => "NORMAL", "Kỹ" => "INTENSIVE", _ => mode };
        // Reuse the original branch's hardware-independent mode catalog (30/60/90 minutes).
        var selected = DAL.LaundryWashModeDAL.GetMode(old.MachineId, code) ?? throw new ArgumentException("Chọn chế độ giặt hợp lệ.");
        var due = DateTime.Now.AddMinutes(selected.DurationMinutes);
        if (UsesSql) Exec("UPDATE dbo.LaundryBookings SET WashMode=@p0,BookingStatus='InProgress',StartTime=GETDATE(),EndTime=@p1,ArrivalConfirmedAt=GETDATE() WHERE BookingID=@p2",selected.DisplayName,due,id);
        Washes[Washes.IndexOf(old)] = old with { Mode = selected.DisplayName, Status = "Đang giặt", Due = due };
    }
    public void ContinueWash(int id, string mode)
        => Change(() => ContinueWashCore(id, mode));

    private void ContinueWashCore(int id, string mode)
    {
        int tenantId = RequireTenant(); Tick();
        var previous = Washes.Single(x => x.Id == id && x.TenantId == tenantId);
        if (previous.Status != "Hoàn thành") throw new ArgumentException("Chỉ giặt tiếp từ lượt đã hoàn thành.");
        // Reserve checks availability after queued tenants have been served.
        var next = Reserve(previous.MachineId); StartWash(next.Id, mode);
    }
    public void FinishWash(int id, bool cancel)
        => Change(() => FinishWashCore(id, cancel));

    private void FinishWashCore(int id, bool cancel)
    {
        int tenantId = RequireTenant(); var old = Washes.Single(x => x.Id == id && x.TenantId == tenantId);
        if (!IsLive(old)) throw new ArgumentException("Lượt giặt đã kết thúc.");
        if (cancel && old.Status != "Đã giữ chỗ") throw new ArgumentException("Máy đang giặt: dùng Trả máy / Hoàn tất.");
        if (!cancel && old.Status != "Đang giặt") throw new ArgumentException("Chưa bắt đầu giặt.");
        CloseBooking(old,cancel ? "Cancelled" : "Completed",DateTime.Now);
        Washes[Washes.IndexOf(old)] = old with { Status = cancel ? "Đã hủy" : "Hoàn thành", Due = DateTime.Now };
        ProcessQueue();
    }
    public void JoinQueue()
        => Change(() => JoinQueueCore());

    private void JoinQueueCore()
    {
        int tenantId = RequireTenant(); Tick();
        if (!ActiveContracts().Any(x => x.TenantId == tenantId)) throw new ArgumentException("Cần hợp đồng đang hiệu lực.");
        if (Queue.Any(x => x.TenantId == tenantId) || Washes.Any(x => x.TenantId == tenantId && IsLive(x))) throw new ArgumentException("Bạn đã có lượt đặt/giặt hoặc hàng chờ.");
        int key = UsesSql ? Exec("INSERT dbo.LaundryQueue(TenantID,StartTime,EndTime,QueueStatus) OUTPUT inserted.QueueID VALUES(@p0,GETDATE(),DATEADD(minute,5,GETDATE()),'Waiting')",tenantId) : nextQueue++;
        Queue.Add(new(key, tenantId, DateTime.Now)); ProcessQueue();
    }
    public void LeaveQueue()
        => Change(() => LeaveQueueCore());

    private void LeaveQueueCore() { int id = RequireTenant(); if (UsesSql) Exec("UPDATE dbo.LaundryQueue SET QueueStatus='Cancelled' WHERE TenantID=@p0 AND QueueStatus='Waiting'",id); Queue.RemoveAll(x => x.TenantId == id); }
    public void Tick()
    {
        if (UsesSql && transaction == null && !Washes.Any(x => IsLive(x) && x.Due <= DateTime.Now)
            && !(Queue.Count > 0 && Machines.Any(m => MachineStatus(m.Id) == "Sẵn sàng"))) return;
        Change(TickCore);
    }
    private void TickCore()
    {
        for (int i = 0; i < Washes.Count; i++)
        {
            var old = Washes[i];
            if (IsLive(old) && old.Due <= DateTime.Now)
            {
                string status = old.Status == "Đang giặt" ? "Hoàn thành" : "Hết hạn giữ chỗ";
                CloseBooking(old,status == "Hoàn thành" ? "Completed" : "Expired",old.Due);
                Washes[i] = old with { Status = status }; Notify(old.TenantId, $"Lượt #{old.Id}: {status}.");
            }
        }
        ProcessQueue();
    }
    private void ProcessQueue()
    {
        foreach (var item in Queue.OrderBy(x => x.Id).ToArray())
        {
            if (!Accounts.Any(x => x.TenantId == item.TenantId && x.Active) || !ActiveContracts().Any(x => x.TenantId == item.TenantId)) {
                if (UsesSql) Exec("UPDATE dbo.LaundryQueue SET QueueStatus='Expired' WHERE QueueID=@p0",item.Id);
                Queue.Remove(item); continue;
            }
            var machine = Machines.FirstOrDefault(x => MachineStatus(x.Id) == "Sẵn sàng");
            if (machine == null) break;
            if (UsesSql) Exec("UPDATE dbo.LaundryQueue SET QueueStatus='Confirmed',MachineID=@p0 WHERE QueueID=@p1",machine.Id,item.Id);
            Queue.Remove(item); ReserveFor(item.TenantId, machine.Id);
        }
    }
}
