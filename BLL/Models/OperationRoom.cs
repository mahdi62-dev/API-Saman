namespace BLL.Models;

public class OperationRoomPatient
{
    public int EncID { get; set; }
    public int PatientID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string NationalCode { get; set; } = string.Empty;
    public int Age { get; set; }
    public int Gender { get; set; }
    public string GenderName { get; set; } = string.Empty;
    public int EncType { get; set; }
    public string EncTypeName { get; set; } = string.Empty;
    public int EncStatus { get; set; }
    public string EncStatusName { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public string OprReserveDate { get; set; } = string.Empty;
    public int ModID { get; set; }
    public int DepID { get; set; }
    public string DepName { get; set; } = string.Empty;
    public int DrID { get; set; }
    public string DrName { get; set; } = string.Empty;
    public int OprPageCount { get; set; }
    public int OprDoneCount { get; set; }
    public int OprDrugPageCount { get; set; }
    public long TotalAmount { get; set; }
    public long PayAmount { get; set; }
    public long RemainAmount { get; set; }
    public string QueueSource { get; set; } = string.Empty;
    public string QueueStatus { get; set; } = string.Empty;
}

public class OperationRoomPage
{
    public int PageID { get; set; }
    public int PageCode { get; set; }
    public int EncID { get; set; }
    public int ModID { get; set; }
    public int DepID { get; set; }
    public string Date { get; set; } = string.Empty;
    public string Date2 { get; set; } = string.Empty;
    public string Date3 { get; set; } = string.Empty;
    public long TotalAmount { get; set; }
    public long PatientAmount { get; set; }
    public long PayAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long ResultAmount { get; set; }
    public long RemainAmount { get; set; }
    public bool IsReadOnly { get; set; }
    public bool HasOprData { get; set; }
}

public class OperationRoomPageOpr
{
    public int CRUD { get; set; }
    public int PageID { get; set; }
    public int OprServiceID { get; set; }
    public int OprCategory { get; set; }
    public int OprCategory2 { get; set; }
    public int OprType { get; set; }
    public int ADrID { get; set; }
    public int AnesType { get; set; }
    public int OprTime { get; set; }
    public string OprStartTime { get; set; } = string.Empty;
    public string OprEndTime { get; set; } = string.Empty;
    public int AnesTime { get; set; }
    public string AnesStartTime { get; set; } = string.Empty;
    public string AnesEndTime { get; set; } = string.Empty;
    public int RecoveryTime { get; set; }
    public string RecoveryStartTime { get; set; } = string.Empty;
    public string RecoveryEndTime { get; set; } = string.Empty;
    public int AndoTime { get; set; }
    public double TotalOprK { get; set; }
    public double TotalAnesK { get; set; }
    public double TotalOprRoomK { get; set; }
    public int UserPersID { get; set; }
}
