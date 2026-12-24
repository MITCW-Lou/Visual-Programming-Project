namespace VisualProgrammingProject.DTO;

// ---------- Module 1 ----------
public class RoomDTO
{
    public int RoomID { get; set; }
    public string RoomName { get; set; } = "";
    public int Floor { get; set; }
    public decimal Area { get; set; }
    public decimal MonthlyRent { get; set; }
    public string Status { get; set; } = "";
}

public class TenantDTO
{
    public int TenantID { get; set; }
    public int UserID { get; set; }
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string CitizenID { get; set; } = "";
    public bool IsActive { get; set; }
}

public class ContractListDTO
{
    public int ContractID { get; set; }
    public string RoomName { get; set; } = "";
    public string FullName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal RentPrice { get; set; }
    public string Status { get; set; } = "";
}

public class TenantContractDTO
{
    public int ContractID { get; set; }
    public string RoomName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal RentPrice { get; set; }
    public string Status { get; set; } = "";
}

public class ContractDetailDTO
{
    public int ContractID { get; set; }
    public string RoomName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string CitizenID { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal RentPrice { get; set; }
    public string Status { get; set; } = "";
    public string SignatureStatus { get; set; } = "";
    public string SignedBy { get; set; } = "";
    public DateTime? SignedAt { get; set; }
    public string PdfDriveUrl { get; set; } = "";
    public string PdfLocalPath { get; set; } = "";
}

public class ContractSigningDTO
{
    public int ContractID { get; set; }
    public string RoomName { get; set; } = "";
    public string FullName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal RentPrice { get; set; }
    public string SignatureStatus { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string CitizenID { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class LoginUserDTO
{
    public int UserID { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";
    public int? TenantID { get; set; }
}

// ---------- Laundry ----------
public class WashingMachineDTO
{
    public int MachineID { get; set; }
    public string MachineName { get; set; } = "";
    public string Status { get; set; } = "";
    public string? Description { get; set; }
}

public class LaundryBookingDTO
{
    public int BookingID { get; set; }
    public int MachineID { get; set; }
    public string MachineName { get; set; } = "";
    public int TenantID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string BookingStatus { get; set; } = "";
    public DateTime? ReservationExpiresAt { get; set; }
    public DateTime? ArrivalConfirmedAt { get; set; }
    public string? ArrivalCondition { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LaundryQueueDTO
{
    public int QueueID { get; set; }
    public int? MachineID { get; set; }
    public string MachineName { get; set; } = "";
    public int TenantID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string QueueStatus { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? OfferedAt { get; set; }
    public DateTime? OfferExpiresAt { get; set; }
}

public class LaundrySessionDTO
{
    public int SessionID { get; set; }
    public int BookingID { get; set; }
    public int MachineID { get; set; }
    public string MachineName { get; set; } = "";
    public int TenantID { get; set; }
    public DateTime ArrivalTime { get; set; }
    public DateTime? WashStartTime { get; set; }
    public DateTime? ExpectedEndTime { get; set; }
    public DateTime? ActualEndTime { get; set; }
    public int? WashDuration { get; set; }
    public string? WashMode { get; set; }
    public string? DoorStatus { get; set; }
    public string? PowerStatus { get; set; }
    public string SessionStatus { get; set; } = "";
    public string? Note { get; set; }
}

public class LaundryHistoryDTO
{
    public int HistoryID { get; set; }
    public int BookingID { get; set; }
    public int MachineID { get; set; }
    public string MachineName { get; set; } = "";
    public int TenantID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Note { get; set; }
}

public class LaundryNotificationDTO
{
    public int NotificationID { get; set; }
    public int TenantID { get; set; }
    public int? BookingID { get; set; }
    public int? SessionID { get; set; }
    public string NotificationType { get; set; } = "";
    public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public bool IsPlayed { get; set; }
    public DateTime CreatedAt { get; set; }
}