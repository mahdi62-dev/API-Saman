namespace BLL.Models;

public class DischargePatient
{
    public int EncID { get; set; }
    public int PatientID { get; set; }
    public string FullName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FatherName { get; set; } = "";
    public string NationalCode { get; set; } = "";
    public string Mobile { get; set; } = "";
    public int Age { get; set; }
    public int Gender { get; set; }
    public string GenderName { get; set; } = "";
    public int EncType { get; set; }
    public string EncTypeName { get; set; } = "";
    public int EncStatus { get; set; }
    public string EncStatusName { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public int ModID { get; set; }
    public int DepID { get; set; }
    public string DepName { get; set; } = "";
    public int DrID { get; set; }
    public string DrName { get; set; } = "";
    public string ChiefComplaintName { get; set; } = "";
    public long TotalAmount { get; set; }
    public long PatientAmount { get; set; }
    public long PayAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long ResultAmount { get; set; }
    public long RemainAmount { get; set; }
    public int PageCount { get; set; }
    public int ServiceCount { get; set; }
    public int CashCount { get; set; }
}

public class DischargeSummary
{
    public int EncID { get; set; }
    public long TotalAmount { get; set; }
    public long InsuranceAmount { get; set; }
    public long PayAmount { get; set; }
    public long CenterDiscountAmount { get; set; }
    public long SDrDiscountAmount { get; set; }
    public long ADrDiscountAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long OICAmount { get; set; }
    public long PatientAmount { get; set; }
    public long ResultAmount { get; set; }
    public long RemainAmount { get; set; }
    public long SDrAmount { get; set; }
    public long ADrAmount { get; set; }
    public long CenterAmount { get; set; }
    public long SDrAcceptAmount { get; set; }
    public long SDrFeeAmount { get; set; }
    public long CenterDiscountAmountA { get; set; }
}

public class DischargeService
{
    public int SRID { get; set; }
    public int PageID { get; set; }
    public int ServiceCategory { get; set; }
    public string ServiceCategoryName { get; set; } = "";
    public int ServiceCode { get; set; }
    public string ServiceName { get; set; } = "";
    public double Num { get; set; }
    public string DepName { get; set; } = "";
    public string DrName { get; set; } = "";
    public long TotalAmount { get; set; }
    public long PatientAmount { get; set; }
    public long DiscountPrice { get; set; }
    public long ResultAmount { get; set; }
    public int ServiceStatus { get; set; }
}

public class DischargeBillDetail
{
    public int EncBillID { get; set; }
    public int EncID { get; set; }
    public int ServiceCategory { get; set; }
    public string ServiceCategoryName { get; set; } = "";
    public int DepID { get; set; }
    public string DepName { get; set; } = "";
    public int DrID { get; set; }
    public string DrName { get; set; } = "";
    public int ServiceNum { get; set; }
    public long TotalAmount { get; set; }
    public long ProAmount { get; set; }
    public long TechAmount { get; set; }
    public long PatientAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long ResultAmount { get; set; }
    public int AcceptCostCategory { get; set; }
    public string AcceptCostCategoryName { get; set; } = "";
}

public class DischargeCash
{
    public int CashID { get; set; }
    public int EncID { get; set; }
    public int PageID { get; set; }
    public string CashDate { get; set; } = "";
    public string CashTypeName { get; set; } = "";
    public string PayGroupName { get; set; } = "";
    public string PayTypeName { get; set; } = "";
    public string BankName { get; set; } = "";
    public long PayAmount { get; set; }
    public string PersName { get; set; } = "";
    public string Note { get; set; } = "";
}
