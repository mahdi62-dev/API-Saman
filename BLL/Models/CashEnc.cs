namespace BLL.Models;

public class CashEncPatient
{
    public int EncID { get; set; }
    public int PatientID { get; set; }
    public string FullName { get; set; } = "";
    public string NationalCode { get; set; } = "";
    public string Mobile { get; set; } = "";
    public int EncType { get; set; }
    public string EncTypeName { get; set; } = "";
    public int EncStatus { get; set; }
    public string EncStatusName { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public int DepID { get; set; }
    public string DepName { get; set; } = "";
    public string DrName { get; set; } = "";
    public long TotalAmount { get; set; }
    public long PatientAmount { get; set; }
    public long PayAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long CenterDiscountAmountA { get; set; }
    public long ResultAmount { get; set; }
    public long RemainAmount { get; set; }
    public int PageCount { get; set; }
    public long RefundableAmount { get; set; }
    public long NetCashAmount { get; set; }
    public bool DepositRequired { get; set; }
    public long DepositAmount { get; set; }
    public long DepositPaidAmount { get; set; }
    public long DepositRemainAmount { get; set; }
    public int DepositCashID { get; set; }
    public bool FinancialConfirm { get; set; }
    public int BedID { get; set; }
    public string BedName { get; set; } = "";
    public int WardID { get; set; }
    public string WardName { get; set; } = "";
}

public class CashEncPage
{
    public bool Selected { get; set; }
    public int PageID { get; set; }
    public int PageCode { get; set; }
    public int EncID { get; set; }
    public int ModID { get; set; }
    public int DepID { get; set; }
    public string DepName { get; set; } = "";
    public string Date { get; set; } = "";
    public long TotalAmount { get; set; }
    public long InsuranceAmount { get; set; }
    public long InsuranceAmount2 { get; set; }
    public long PatientAmount { get; set; }
    public long PayAmount { get; set; }
    public long DiscountAmount { get; set; }
    public long CenterDiscountAmountA { get; set; }
    public long ResultAmount { get; set; }
    public long RemainAmount { get; set; }
    public bool IsReadOnly { get; set; }
    public bool IsCash { get; set; }
    // فقط پیشنهاد پزشک است و به‌معنای تخفیف ثبت‌شده یا مبلغ مالی نیست.
    public string DiscountSuggestionCode { get; set; } = "";
}

public class CashEncReceiptGroup
{
    public Guid CashGroupID { get; set; }
    public int CashID { get; set; }
    public int EncID { get; set; }
    public int PageID { get; set; }
    public string PageCodes { get; set; } = "";
    public int PageCount { get; set; }
    public string CashDate { get; set; } = "";
    public string CashTypeName { get; set; } = "";
    public int PayGroup { get; set; }
    public string PayGroupName { get; set; } = "";
    public int PayType { get; set; }
    public string PayTypeName { get; set; } = "";
    public int Bank { get; set; }
    public string BankName { get; set; } = "";
    public long PayAmount { get; set; }
    public string PersName { get; set; } = "";
    public string Note { get; set; } = "";
    public int PrintCount { get; set; }
    public string LastPrintDate { get; set; } = "";
    public int LastPrintUserPersID { get; set; }
    public bool IsDepositReceipt => PageID == 0 || PageCodes.Contains("ودیعه");
    public bool IsRefundReceipt => PayAmount < 0 || Note.Contains("استرداد") || Note.Contains("عودت");
}
