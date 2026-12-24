using System.Data;

namespace VisualProgrammingProject.DTO;

public static class DtoMapper
{
    // ---------- hàm đọc an toàn: cột không có hoặc NULL thì trả giá trị mặc định ----------
    private static bool Has(DataRow r, string c) =>
        r.Table.Columns.Contains(c) && r[c] != DBNull.Value;

    private static string S(DataRow r, string c) => Has(r, c) ? Convert.ToString(r[c]) ?? "" : "";
    private static string? SN(DataRow r, string c) => Has(r, c) ? Convert.ToString(r[c]) : null;
    private static int I(DataRow r, string c) => Has(r, c) ? Convert.ToInt32(r[c]) : 0;
    private static int? IN(DataRow r, string c) => Has(r, c) ? Convert.ToInt32(r[c]) : null;
    private static decimal D(DataRow r, string c) => Has(r, c) ? Convert.ToDecimal(r[c]) : 0m;
    private static bool B(DataRow r, string c) => Has(r, c) && Convert.ToBoolean(r[c]);
    private static DateTime DT(DataRow r, string c) => Has(r, c) ? Convert.ToDateTime(r[c]) : DateTime.MinValue;
    private static DateTime? DTN(DataRow r, string c) => Has(r, c) ? Convert.ToDateTime(r[c]) : null;

    // ---------- Module 1 ----------
    public static RoomDTO ToRoom(DataRow r) => new()
    {
        RoomID = I(r, "RoomID"),
        RoomName = S(r, "RoomName"),
        Floor = I(r, "Floor"),
        Area = D(r, "Area"),
        MonthlyRent = D(r, "MonthlyRent"),
        Status = S(r, "Status")
    };

    public static TenantDTO ToTenant(DataRow r) => new()
    {
        TenantID = I(r, "TenantID"),
        UserID = I(r, "UserID"),
        Username = S(r, "Username"),
        FullName = S(r, "FullName"),
        Phone = S(r, "Phone"),
        Email = S(r, "Email"),
        CitizenID = S(r, "CitizenID"),
        IsActive = B(r, "IsActive")
    };

    public static ContractListDTO ToContractList(DataRow r) => new()
    {
        ContractID = I(r, "ContractID"),
        RoomName = S(r, "RoomName"),
        FullName = S(r, "FullName"),
        StartDate = DT(r, "StartDate"),
        EndDate = DT(r, "EndDate"),
        RentPrice = D(r, "RentPrice"),
        Status = S(r, "Status")
    };

    public static TenantContractDTO ToTenantContract(DataRow r) => new()
    {
        ContractID = I(r, "ContractID"),
        RoomName = S(r, "RoomName"),
        StartDate = DT(r, "StartDate"),
        EndDate = DT(r, "EndDate"),
        RentPrice = D(r, "RentPrice"),
        Status = S(r, "Status")
    };

    public static ContractDetailDTO ToContractDetail(DataRow r) => new()
    {
        ContractID = I(r, "ContractID"),
        RoomName = S(r, "RoomName"),
        FullName = S(r, "FullName"),
        Phone = S(r, "Phone"),
        Email = S(r, "Email"),
        CitizenID = S(r, "CitizenID"),
        StartDate = DT(r, "StartDate"),
        EndDate = DT(r, "EndDate"),
        RentPrice = D(r, "RentPrice"),
        Status = S(r, "Status"),
        SignatureStatus = S(r, "SignatureStatus"),
        SignedBy = S(r, "SignedBy"),
        SignedAt = DTN(r, "SignedAt"),
        PdfDriveUrl = S(r, "PdfDriveUrl"),
        PdfLocalPath = S(r, "PdfLocalPath")
    };

    public static ContractSigningDTO ToContractSigning(DataRow r) => new()
    {
        ContractID = I(r, "ContractID"),
        RoomName = S(r, "RoomName"),
        FullName = S(r, "FullName"),
        DateOfBirth = r["DateOfBirth"] == DBNull.Value ? null : Convert.ToDateTime(r["DateOfBirth"]),
        CitizenID = S(r, "CitizenID"),
        Phone = S(r, "Phone"),
        StartDate = DT(r, "StartDate"),
        EndDate = DT(r, "EndDate"),
        RentPrice = D(r, "RentPrice"),
        SignatureStatus = S(r, "SignatureStatus")
    };

    public static LoginUserDTO ToLoginUser(DataRow r) => new()
    {
        UserID = I(r, "UserID"),
        Username = S(r, "Username"),
        PasswordHash = S(r, "PasswordHash"),
        Role = S(r, "Role"),
        TenantID = IN(r, "TenantID")
    };

    // ---------- Laundry ----------
    public static WashingMachineDTO ToMachine(DataRow r) => new()
    {
        MachineID = I(r, "MachineID"),
        MachineName = S(r, "MachineName"),
        Status = S(r, "Status"),
        Description = SN(r, "Description")
    };

    public static LaundryBookingDTO ToBooking(DataRow r) => new()
    {
        BookingID = I(r, "BookingID"),
        MachineID = I(r, "MachineID"),
        MachineName = S(r, "MachineName"),
        TenantID = I(r, "TenantID"),
        StartTime = DT(r, "StartTime"),
        EndTime = DT(r, "EndTime"),
        BookingStatus = S(r, "BookingStatus"),
        ReservationExpiresAt = DTN(r, "ReservationExpiresAt"),
        ArrivalConfirmedAt = DTN(r, "ArrivalConfirmedAt"),
        ArrivalCondition = SN(r, "ArrivalCondition"),
        CreatedAt = DT(r, "CreatedAt")
    };

    public static LaundryQueueDTO ToQueue(DataRow r) => new()
    {
        QueueID = I(r, "QueueID"),
        MachineID = IN(r, "MachineID"),
        MachineName = S(r, "MachineName"),
        TenantID = I(r, "TenantID"),
        StartTime = DT(r, "StartTime"),
        EndTime = DT(r, "EndTime"),
        QueueStatus = S(r, "QueueStatus"),
        CreatedAt = DT(r, "CreatedAt"),
        OfferedAt = DTN(r, "OfferedAt"),
        OfferExpiresAt = DTN(r, "OfferExpiresAt")
    };

    public static LaundrySessionDTO ToSession(DataRow r) => new()
    {
        SessionID = I(r, "SessionID"),
        BookingID = I(r, "BookingID"),
        MachineID = I(r, "MachineID"),
        MachineName = S(r, "MachineName"),
        TenantID = I(r, "TenantID"),
        ArrivalTime = DT(r, "ArrivalTime"),
        WashStartTime = DTN(r, "WashStartTime"),
        ExpectedEndTime = DTN(r, "ExpectedEndTime"),
        ActualEndTime = DTN(r, "ActualEndTime"),
        WashDuration = IN(r, "WashDuration"),
        WashMode = SN(r, "WashMode"),
        DoorStatus = SN(r, "DoorStatus"),
        PowerStatus = SN(r, "PowerStatus"),
        SessionStatus = S(r, "SessionStatus"),
        Note = SN(r, "Note")
    };

    public static LaundryHistoryDTO ToHistory(DataRow r) => new()
    {
        HistoryID = I(r, "HistoryID"),
        BookingID = I(r, "BookingID"),
        MachineID = I(r, "MachineID"),
        MachineName = S(r, "MachineName"),
        TenantID = I(r, "TenantID"),
        StartTime = DT(r, "StartTime"),
        EndTime = DT(r, "EndTime"),
        Note = SN(r, "Note")
    };

    public static LaundryNotificationDTO ToNotification(DataRow r) => new()
    {
        NotificationID = I(r, "NotificationID"),
        TenantID = I(r, "TenantID"),
        BookingID = IN(r, "BookingID"),
        SessionID = IN(r, "SessionID"),
        NotificationType = S(r, "NotificationType"),
        Message = S(r, "Message"),
        IsRead = B(r, "IsRead"),
        IsPlayed = B(r, "IsPlayed"),
        CreatedAt = DT(r, "CreatedAt")
    };
}