namespace BLL.Models;

public class InpatientWardPatient
{
    public int EncID { get; set; }
    public int PatientID { get; set; }
    public string NationalCode { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FatherName { get; set; } = "";
    public string FullName { get; set; } = "";
    public int Age { get; set; }
    public int Gender { get; set; }
    public string GenderName { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string OprReserveDate { get; set; } = "";
    public bool HasOprReserve => !string.IsNullOrWhiteSpace(OprReserveDate);
    public int EncType { get; set; }
    public int EncStatus { get; set; }
    public string EncStatusName { get; set; } = "";
    public int ModID { get; set; }
    public int EncDepID { get; set; }
    public int WardID { get; set; }
    public string WardName { get; set; } = "";
    public int WardDepID { get; set; }
    public int RoomID { get; set; }
    public string RoomName { get; set; } = "";
    public int BedID { get; set; }
    public string BedNo { get; set; } = "";
    public string BedName { get; set; } = "";
    public string BedDisplayName { get; set; } = "";
    public int BedClassID { get; set; }
    public string BedClassName { get; set; } = "";
    public int BedStatus { get; set; }
    public string BedStatusName { get; set; } = "";
    public int AdmissionType { get; set; }
    public string AdmissionTypeName { get; set; } = "";
    public int AdmissionSource { get; set; }
    public string AdmissionSourceName { get; set; } = "";
    public string AdmissionDiagnosis { get; set; } = "";
    public string InitialDiagnosis { get; set; } = "";
    public string ICD10Code { get; set; } = "";
    public bool IsolationRequired { get; set; }
    public bool FallRisk { get; set; }
    public bool PressureUlcerRisk { get; set; }
    public bool InfectionRisk { get; set; }
    public string CompanionFullName { get; set; } = "";
    public string CompanionMobile { get; set; } = "";
    public string EmergencyContactName { get; set; } = "";
    public string EmergencyContactMobile { get; set; } = "";
    public long DepositAmount { get; set; }
    public int PageCount { get; set; }
    public int ServiceRegCount { get; set; }
    public int CashCount { get; set; }
    public int DiscountCount { get; set; }
    public long PageTotalAmount { get; set; }
    public long PageRemainAmount { get; set; }
    public long CashAmount { get; set; }
    public long DiscountAmount { get; set; }
    public int NurseTeamCount { get; set; }
    public string NurseTeamStatus { get; set; } = "";
    public string LastServiceName { get; set; } = "";
    public string LastServiceDate { get; set; } = "";
    public string LastCashDate { get; set; } = "";
    public long LastCashAmount { get; set; }
    public string LastCashPayTypeName { get; set; } = "";
    public string NurseDayName { get; set; } = "";
    public string NurseEveningName { get; set; } = "";
    public string NurseNightName { get; set; } = "";
    public int StayDays { get; set; }
}

public class InpatientWardSummary
{
    public int WardID { get; set; }
    public string WardName { get; set; } = "";
    public int DepID { get; set; }
    public int RoomCount { get; set; }
    public int BedCount { get; set; }
    public int FreeBedCount { get; set; }
    public int OccupiedBedCount { get; set; }
    public int ReservedBedCount { get; set; }
    public int BlockedBedCount { get; set; }
    public int PatientCount { get; set; }
    public int IsolationCount { get; set; }
    public int FallRiskCount { get; set; }
    public int InfectionRiskCount { get; set; }
    public decimal OccupancyPercent { get; set; }
}

public class DayCareHistoryService
{
    public int PageID { get; set; }
    public int PageCode { get; set; }
    public string PageDate { get; set; } = "";
    public int SRID { get; set; }
    public int ServiceCategory { get; set; }
    public string ServiceCategoryName { get; set; } = "";
    public int ServiceCode { get; set; }
    public string ServiceName { get; set; } = "";
    public double Num { get; set; }
    public string DrName { get; set; } = "";
    public string PersName { get; set; } = "";
    public long TotalAmount { get; set; }
    public long PatientAmount { get; set; }
    public long InsuranceAmount { get; set; }
    public long DiscountPrice { get; set; }
    public long ResultAmount { get; set; }
}

public class DayCareHistoryCash
{
    public int CashID { get; set; }
    public int PageID { get; set; }
    public string CashDate { get; set; } = "";
    public string CashTypeName { get; set; } = "";
    public string PayGroupName { get; set; } = "";
    public string PayTypeName { get; set; } = "";
    public string BankName { get; set; } = "";
    public long PayAmount { get; set; }
    public string Note { get; set; } = "";
    public string PersName { get; set; } = "";
}

public class DayCareHistoryDiscount
{
    public int DiscountID { get; set; }
    public int PageID { get; set; }
    public string Date { get; set; } = "";
    public string DiscountReferTypeName { get; set; } = "";
    public string DiscountActionTakenName { get; set; } = "";
    public string DiscountTypeName { get; set; } = "";
    public long DiscountAmount { get; set; }
    public string Note { get; set; } = "";
    public string PersName { get; set; } = "";
}

public class DayCareHistoryPage
{
    public int PageID { get; set; }
    public int PageCode { get; set; }
    public string Date { get; set; } = "";
    public int DepID { get; set; }
    public string DepName { get; set; } = "";
    public long TotalAmount { get; set; }
    public long InsuranceAmount { get; set; }
    public long PatientAmount { get; set; }
    public long PayAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long ResultAmount { get; set; }
    public long RemainAmount { get; set; }
    public bool IsReadOnly { get; set; }
    public bool IsCash { get; set; }
}
