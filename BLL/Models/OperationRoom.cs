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
