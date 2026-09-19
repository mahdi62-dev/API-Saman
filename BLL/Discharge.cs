using APP;
using BLL.Models;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL;

public class Discharge
{
    private readonly ConvertDtToList _convert = new();

    public List<DischargePatient> SearchPatients(string? date1, string? date2, string? searchText, int statusFilter = 3, int encTypeFilter = -1)
    {
        const string tsql = @"
SELECT
    e.EncID,
    e.PatientID,
    LTRIM(RTRIM(ISNULL(p.FirstName, N'') + N' ' + ISNULL(p.LastName, N''))) AS FullName,
    ISNULL(p.FirstName, N'') AS FirstName,
    ISNULL(p.LastName, N'') AS LastName,
    ISNULL(p.FatherName, N'') AS FatherName,
    ISNULL(p.NationalCode, N'') AS NationalCode,
    ISNULL(ec.Mobile, N'') AS Mobile,
    ISNULL(e.Age, 0) AS Age,
    ISNULL(p.Gender, 0) AS Gender,
    ISNULL(g.Name, N'') AS GenderName,
    ISNULL(e.EncType, 0) AS EncType,
    ISNULL(et.Name, N'') AS EncTypeName,
    ISNULL(e.EncStatus, 0) AS EncStatus,
    ISNULL(es.Name, N'') AS EncStatusName,
    ISNULL(e.StartDate, N'') AS StartDate,
    ISNULL(e.EndDate, N'') AS EndDate,
    ISNULL(e.ModID, 0) AS ModID,
    ISNULL(e.DepID, 0) AS DepID,
    ISNULL(d.Name, N'') AS DepName,
    ISNULL(e.DrID, 0) AS DrID,
    ISNULL(dr.Name, N'') AS DrName,
    ISNULL(cc.Name, N'') AS ChiefComplaintName,
    ISNULL(bs.TotalAmount, ISNULL(pg.TotalAmount, 0)) AS TotalAmount,
    ISNULL(bs.PatientAmount, ISNULL(pg.PatientAmount, 0)) AS PatientAmount,
    ISNULL(bs.PayAmount, ISNULL(pg.PayAmount, 0)) AS PayAmount,
    ISNULL(bs.DiscountAmount, 0) AS DiscountAmount,
    ISNULL(bs.ResultAmount, ISNULL(pg.ResultAmount, 0)) AS ResultAmount,
    ISNULL(bs.RemainAmount, ISNULL(pg.RemainAmount, 0)) AS RemainAmount,
    ISNULL(pg.PageCount, 0) AS PageCount,
    ISNULL(pg.ServiceCount, 0) AS ServiceCount,
    ISNULL(ca.CashCount, 0) AS CashCount
FROM dbo.Enc e
INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
LEFT JOIN dbo.EncContact ec ON ec.EncID = e.EncID
LEFT JOIN dbo.Dep d ON d.DepID = e.DepID
LEFT JOIN dbo.vDr dr ON dr.DrID = e.DrID
LEFT JOIN dbo.vADR g ON g.ADName = N'Gender' AND g.ID = p.Gender
LEFT JOIN dbo.vADR et ON et.ADName = N'EncType' AND et.ID = e.EncType
LEFT JOIN dbo.vADR es ON es.ADName = N'EncStatus' AND es.ID = e.EncStatus
LEFT JOIN dbo.vADR cc ON cc.ADName = N'ChiefComplaint' AND cc.ID = e.ChiefComplaint
LEFT JOIN dbo.EncBillSummary bs ON bs.EncID = e.EncID
OUTER APPLY
(
    SELECT
        COUNT(DISTINCT p2.PageID) AS PageCount,
        COUNT(sr.SRID) AS ServiceCount,
        ISNULL(SUM(DISTINCT p2.TotalAmount), 0) AS TotalAmount,
        ISNULL(SUM(DISTINCT p2.PatientAmount), 0) AS PatientAmount,
        ISNULL(SUM(DISTINCT p2.PayAmount), 0) AS PayAmount,
        ISNULL(SUM(DISTINCT p2.ResultAmount), 0) AS ResultAmount,
        ISNULL(SUM(DISTINCT p2.RemainAmount), 0) AS RemainAmount
    FROM dbo.Page p2
    LEFT JOIN dbo.ServiceReg sr ON sr.PageID = p2.PageID
    WHERE p2.EncID = e.EncID
) pg
OUTER APPLY
(
    SELECT COUNT(*) AS CashCount
    FROM dbo.Cash c
    WHERE c.EncID = e.EncID
) ca
WHERE ISNULL(e.IsCancel, 0) = 0
  AND (@StatusFilter < 0 OR ISNULL(e.EncStatus, 0) = @StatusFilter)
  AND (@EncTypeFilter < 0 OR ISNULL(e.EncType, 0) = @EncTypeFilter)
  AND (@Date1 = N'' OR LEFT(ISNULL(e.EndDate, e.StartDate), 10) >= @Date1)
  AND (@Date2 = N'' OR LEFT(ISNULL(e.EndDate, e.StartDate), 10) <= @Date2)
  AND (
        @SearchText = N''
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
        OR ISNULL(ec.Mobile, N'') LIKE N'%' + @SearchText + N'%'
      )
ORDER BY ISNULL(e.EndDate, e.StartDate) DESC, e.EncID DESC";

        var com = new SqlCommand();
        AddParam(com, "@Date1", date1 ?? "");
        AddParam(com, "@Date2", date2 ?? "");
        AddParam(com, "@SearchText", searchText ?? "");
        AddParam(com, "@StatusFilter", statusFilter);
        AddParam(com, "@EncTypeFilter", encTypeFilter);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<DischargePatient>(dt);
    }

    public DischargeSummary GetSummary(int encID)
    {
        if (encID <= 0) return new DischargeSummary();

        try
        {
            const string sql = @"SELECT * FROM dbo.vEncBillSummary WHERE EncID = @EncID";
            var com = new SqlCommand();
            AddParam(com, "@EncID", encID);
            var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, sql);
            var item = _convert.ConvertDataTable<DischargeSummary>(dt).FirstOrDefault();
            if (item != null) return item;
        }
        catch
        {
            // fallback پایین اجرا می‌شود.
        }

        const string fallback = @"
SELECT
    @EncID AS EncID,
    ISNULL(SUM(TotalAmount), 0) AS TotalAmount,
    ISNULL(SUM(InsuranceAmount), 0) AS InsuranceAmount,
    ISNULL(SUM(PayAmount), 0) AS PayAmount,
    CAST(0 AS BIGINT) AS CenterDiscountAmount,
    CAST(0 AS BIGINT) AS SDrDiscountAmount,
    CAST(0 AS BIGINT) AS ADrDiscountAmount,
    CAST(0 AS BIGINT) AS DiscountAmount,
    ISNULL(SUM(OICAmount), 0) AS OICAmount,
    ISNULL(SUM(PatientAmount), 0) AS PatientAmount,
    ISNULL(SUM(ResultAmount), 0) AS ResultAmount,
    ISNULL(SUM(RemainAmount), 0) AS RemainAmount,
    CAST(0 AS BIGINT) AS SDrAmount,
    CAST(0 AS BIGINT) AS ADrAmount,
    CAST(0 AS BIGINT) AS CenterAmount,
    CAST(0 AS BIGINT) AS SDrAcceptAmount,
    CAST(0 AS BIGINT) AS SDrFeeAmount,
    CAST(0 AS BIGINT) AS CenterDiscountAmountA
FROM dbo.Page
WHERE EncID = @EncID";

        var fcom = new SqlCommand();
        AddParam(fcom, "@EncID", encID);
        var fdt = new DataService().GetDataTableByText(CSet.cnStringHIS, fcom, fallback);
        return _convert.ConvertDataTable<DischargeSummary>(fdt).FirstOrDefault() ?? new DischargeSummary { EncID = encID };
    }

    public List<DischargeService> GetServices(int encID)
    {
        if (encID <= 0) return new List<DischargeService>();

        const string sql = @"
SELECT
    ISNULL(sr.SRID, 0) AS SRID,
    ISNULL(sr.PageID, 0) AS PageID,
    ISNULL(sr.ServiceCategory, 0) AS ServiceCategory,
    ISNULL(sr.ServiceCategoryName, N'') AS ServiceCategoryName,
    ISNULL(sr.ServiceCode, 0) AS ServiceCode,
    ISNULL(sr.ServiceName, N'') AS ServiceName,
    ISNULL(sr.Num, 0) AS Num,
    ISNULL(sr.DepName, N'') AS DepName,
    ISNULL(sr.DrName, N'') AS DrName,
    ISNULL(sr.TotalAmount, 0) AS TotalAmount,
    ISNULL(sr.PatientAmount, 0) AS PatientAmount,
    ISNULL(sr.DiscountPrice, 0) AS DiscountPrice,
    ISNULL(sr.ResultAmount, 0) AS ResultAmount,
    CASE WHEN ot.ServiceCode IS NULL THEN 0 ELSE 1 END AS ServiceStatus
FROM dbo.vServiceRegFull sr
LEFT JOIN dbo.OprType ot ON ot.ServiceCode = sr.ServiceCode
WHERE sr.EncID = @EncID
ORDER BY sr.PageID DESC, sr.SRID DESC";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, sql);
        return _convert.ConvertDataTable<DischargeService>(dt);
    }

    public List<DischargeBillDetail> GetBillDetails(int encID)
    {
        if (encID <= 0) return new List<DischargeBillDetail>();

        try
        {
            const string sql = @"SELECT * FROM dbo.vEncBillFull WHERE EncID = @EncID ORDER BY ServiceCategoryName, DepName, DrName";
            var com = new SqlCommand();
            AddParam(com, "@EncID", encID);
            var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, sql);
            return _convert.ConvertDataTable<DischargeBillDetail>(dt);
        }
        catch
        {
            return new List<DischargeBillDetail>();
        }
    }

    public List<DischargeCash> GetCash(int encID)
    {
        if (encID <= 0) return new List<DischargeCash>();

        const string sql = @"
SELECT
    CashID, EncID, PageID,
    ISNULL(CashDate, N'') AS CashDate,
    ISNULL(CashTypeName, N'') AS CashTypeName,
    ISNULL(PayGroupName, N'') AS PayGroupName,
    ISNULL(PayTypeName, N'') AS PayTypeName,
    ISNULL(BankName, N'') AS BankName,
    ISNULL(PayAmount, 0) AS PayAmount,
    ISNULL(PersName, N'') AS PersName,
    ISNULL(Note, N'') AS Note
FROM dbo.vCash
WHERE EncID = @EncID
ORDER BY CashDate DESC, CashID DESC";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, sql);
        return _convert.ConvertDataTable<DischargeCash>(dt);
    }

    private void EnsureBillingColumns()
    {
        const string sql = @"
IF OBJECT_ID(N'dbo.ServiceReg', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.ServiceReg', N'DiscountAmount') IS NULL
    ALTER TABLE dbo.ServiceReg ADD DiscountAmount BIGINT NOT NULL CONSTRAINT DF_ServiceReg_DiscountAmount_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.ServiceReg', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.ServiceReg', N'DiscountAmount') IS NOT NULL AND COL_LENGTH(N'dbo.ServiceReg', N'DiscountPrice') IS NOT NULL
BEGIN
    UPDATE dbo.ServiceReg
       SET DiscountAmount = ISNULL(DiscountPrice, 0)
     WHERE ISNULL(DiscountAmount, 0) <> ISNULL(DiscountPrice, 0);
END

IF OBJECT_ID(N'dbo.EncBill', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.EncBill', N'DiscountAmount') IS NULL
    ALTER TABLE dbo.EncBill ADD DiscountAmount BIGINT NOT NULL CONSTRAINT DF_EncBill_DiscountAmount_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.EncBill', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.EncBill', N'AcceptCostCategory') IS NULL
    ALTER TABLE dbo.EncBill ADD AcceptCostCategory INT NOT NULL CONSTRAINT DF_EncBill_AcceptCostCategory_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.EncBillSummary', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.EncBillSummary', N'DiscountAmount') IS NULL
    ALTER TABLE dbo.EncBillSummary ADD DiscountAmount BIGINT NOT NULL CONSTRAINT DF_EncBillSummary_DiscountAmount_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.EncBillSummary', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.EncBillSummary', N'CenterDiscountAmount') IS NULL
    ALTER TABLE dbo.EncBillSummary ADD CenterDiscountAmount BIGINT NOT NULL CONSTRAINT DF_EncBillSummary_CenterDiscountAmount_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.EncBillSummary', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.EncBillSummary', N'SDrDiscountAmount') IS NULL
    ALTER TABLE dbo.EncBillSummary ADD SDrDiscountAmount BIGINT NOT NULL CONSTRAINT DF_EncBillSummary_SDrDiscountAmount_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.EncBillSummary', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.EncBillSummary', N'ADrDiscountAmount') IS NULL
    ALTER TABLE dbo.EncBillSummary ADD ADrDiscountAmount BIGINT NOT NULL CONSTRAINT DF_EncBillSummary_ADrDiscountAmount_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.EncBillSummary', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.EncBillSummary', N'CenterDiscountAmountA') IS NULL
    ALTER TABLE dbo.EncBillSummary ADD CenterDiscountAmountA BIGINT NOT NULL CONSTRAINT DF_EncBillSummary_CenterDiscountAmountA_Auto DEFAULT(0);";

        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, new SqlCommand(), sql);
    }

    public string Calculate(int encID, int userPersID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";
        try
        {
            EnsureBillingColumns();
            var com = new SqlCommand();
            AddParam(com, "@EncID", encID);
            AddParam(com, "@PersID", userPersID);
            new DataService().GetDataTableBySP(CSet.cnStringHIS, com, "spDisEncCalcSave");
            return "محاسبه صورتحساب با موفقیت انجام شد.";
        }
        catch (Exception ex)
        {
            return "خطا در محاسبه صورتحساب: " + ex.Message;
        }
    }

    public string FinalizeDischarge(int encID, int userPersID, bool allowWithDebt = false)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";

        // قبل از ترخیص نهایی، صورتحساب را دوباره محاسبه می‌کنیم تا مانده قدیمی/کش‌شده مبنای تصمیم نباشد.
        var calcResult = Calculate(encID, userPersID);
        if (calcResult.StartsWith("خطا"))
            return calcResult;

        var finalRemain = GetAuthoritativeRemainAmount(encID);
        if (!allowWithDebt && finalRemain > 0)
            return $"امکان ترخیص نهایی وجود ندارد؛ مانده بیمار {finalRemain:N0} است. ابتدا تسویه کامل صندوق انجام شود.";

        try
        {
            var com = new SqlCommand();
            AddParam(com, "@EncID", encID);
            AddParam(com, "@EncStatus", 4);
            AddParam(com, "@PersID", userPersID);
            new DataService().GetDataTableBySP(CSet.cnStringHIS, com, "spDisEncSave");
        }
        catch
        {
            const string sql = @"UPDATE dbo.Enc SET EncStatus = 4 WHERE EncID = @EncID";
            var com2 = new SqlCommand();
            AddParam(com2, "@EncID", encID);
            new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com2, sql);
        }

        return "ترخیص نهایی بیمار با موفقیت انجام شد.";
    }

    private long GetAuthoritativeRemainAmount(int encID)
    {
        if (encID <= 0) return 0;

        // اولویت با EncBillSummary بعد از اجرای Calculate است؛ این مسیر در ویندوزی هم مبنای ترخیص است
        // و ودیعه/پرداخت‌های CashType 2,3 را در مانده نهایی لحاظ می‌کند.
        const string sql = @"
DECLARE @RemainAmount BIGINT = NULL;

IF OBJECT_ID(N'dbo.EncBillSummary', N'U') IS NOT NULL
BEGIN
    SELECT TOP 1 @RemainAmount = ISNULL(RemainAmount, 0)
    FROM dbo.EncBillSummary
    WHERE EncID = @EncID;
END

IF @RemainAmount IS NULL
BEGIN
    SELECT @RemainAmount = ISNULL(SUM(ISNULL(RemainAmount, 0)), 0)
    FROM dbo.Page
    WHERE EncID = @EncID;
END

SELECT CASE WHEN ISNULL(@RemainAmount,0) > 0 THEN @RemainAmount ELSE 0 END AS RemainAmount;";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, sql);
        if (dt.Rows.Count == 0) return 0;
        return Convert.ToInt64(dt.Rows[0]["RemainAmount"]);
    }

    private string CheckReturnBedAvailability(int encID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";

        const string tsql = @"
DECLARE @BedID INT = 0,
        @RoomName NVARCHAR(200) = N'',
        @WardName NVARCHAR(200) = N'',
        @BedDisplay NVARCHAR(200) = N'',
        @BedStatus INT = 0,
        @IsActive BIT = 1;

SELECT TOP 1
    @BedID = ISNULL(ei.BedID, 0),
    @WardName = ISNULL(w.WardName, N''),
    @RoomName = ISNULL(r.RoomName, r.RoomNo),
    @BedDisplay = LTRIM(RTRIM(ISNULL(b.BedNo, N'') + CASE WHEN ISNULL(b.BedName, N'') <> N'' THEN N' - ' + b.BedName ELSE N'' END)),
    @BedStatus = ISNULL(b.BedStatus, 0),
    @IsActive = ISNULL(b.IsActive, 1)
FROM dbo.EncInpatient ei
LEFT JOIN dbo.InpBed b ON b.BedID = ei.BedID
LEFT JOIN dbo.InpRoom r ON r.RoomID = ISNULL(NULLIF(ei.RoomID, 0), b.RoomID)
LEFT JOIN dbo.InpWard w ON w.WardID = ISNULL(NULLIF(ei.WardID, 0), ISNULL(r.WardID, b.WardID))
WHERE ei.EncID = @EncID;

IF ISNULL(@BedID, 0) = 0
BEGIN
    SELECT CAST(N'' AS NVARCHAR(MAX)) AS Message;
    RETURN;
END

IF ISNULL(@IsActive, 0) = 0 OR ISNULL(@BedStatus, 0) <> 0
BEGIN
    SELECT N'امکان بازگشت بیمار به بخش وجود ندارد. تخت/صندلی قبلی بیمار در حال حاضر آزاد نیست یا غیرفعال شده است.' + CHAR(10) +
           N'بخش: ' + ISNULL(@WardName, N'') + CHAR(10) +
           N'اتاق: ' + ISNULL(@RoomName, N'') + CHAR(10) +
           N'تخت/صندلی: ' + ISNULL(@BedDisplay, N'') + CHAR(10) +
           N'ابتدا بخش باید تخت/صندلی قبلی بیمار را آزاد کند یا وضعیت آن را اصلاح نماید.' AS Message;
    RETURN;
END

SELECT CAST(N'' AS NVARCHAR(MAX)) AS Message;";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return dt.Rows.Count > 0 ? dt.Rows[0]["Message"]?.ToString() ?? string.Empty : string.Empty;
    }

    private void ReOccupyReturnBed(int encID, int userPersID)
    {
        if (encID <= 0) return;

        const string tsql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
DECLARE @BedID INT = 0;

SELECT TOP 1 @BedID = ISNULL(BedID, 0)
FROM dbo.EncInpatient
WHERE EncID = @EncID;

IF ISNULL(@BedID, 0) > 0
BEGIN
    UPDATE dbo.InpBed
       SET BedStatus = 1,
           UserPersID = @UserPersID,
           ActionDate = @Now
     WHERE BedID = @BedID;

    UPDATE dbo.EncInpatient
       SET PreAdmissionStatus = 2,
           UserPersID = @UserPersID,
           ActionDate = @Now
     WHERE EncID = @EncID;
END";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        AddParam(com, "@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

    public string ReturnFromDischarge(int encID, int userPersID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";

        var bedMessage = CheckReturnBedAvailability(encID);
        if (!string.IsNullOrWhiteSpace(bedMessage))
            return bedMessage;

        try
        {
            var com = new SqlCommand();
            AddParam(com, "@EncID", encID);
            AddParam(com, "@EncStatus", 2);
            AddParam(com, "@PersID", userPersID);
            new DataService().GetDataTableBySP(CSet.cnStringHIS, com, "spDisEncSave");
        }
        catch
        {
            const string sql = @"UPDATE dbo.Enc SET EncStatus = 2 WHERE EncID = @EncID";
            var com2 = new SqlCommand();
            AddParam(com2, "@EncID", encID);
            new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com2, sql);
        }

        try
        {
            ReOccupyReturnBed(encID, userPersID);
        }
        catch
        {
            // برگشت وضعیت بیمار نباید به خطای sync تخت وابسته شود؛ اما در حالت عادی قبل از برگشت کنترل آزاد بودن انجام شده است.
        }

        return "بیمار از صف ترخیص برگشت داده شد و تخت/صندلی قبلی مجدداً اشغال شد.";
    }

    public string ChangeEndDate(int encID, string endDate, int userPersID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";
        if (string.IsNullOrWhiteSpace(endDate)) return "تاریخ ترخیص نامعتبر است.";

        const string sql = @"
DECLARE @StartDate NCHAR(16);
SELECT @StartDate = StartDate FROM dbo.Enc WHERE EncID = @EncID;

IF @StartDate IS NOT NULL AND @EndDate < @StartDate
BEGIN
    SELECT N'تاریخ ترخیص نمی‌تواند از تاریخ پذیرش کوچکتر باشد.' AS Message;
    RETURN;
END

UPDATE dbo.Enc
   SET EndDate = @EndDate,
       PersID = CASE WHEN ISNULL(PersID,0)=0 THEN @UserPersID ELSE PersID END
 WHERE EncID = @EncID;

SELECT N'تاریخ ترخیص با موفقیت تغییر کرد.' AS Message;";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        AddParam(com, "@EndDate", endDate);
        AddParam(com, "@UserPersID", userPersID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, sql);
        return dt.Rows.Count > 0 ? dt.Rows[0]["Message"]?.ToString() ?? "" : "";
    }



    public string CheckDrugSupplyForPrint(int encID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";

        const string sql = @"
DECLARE @DrugCount INT = 0;
SELECT @DrugCount = COUNT(*)
FROM dbo.vServiceRegFull
WHERE EncID = @EncID
  AND ServiceCategory IN (41,42,51,52);

IF @DrugCount > 0
BEGIN
    SELECT CAST(N'' AS NVARCHAR(MAX)) AS Message;
    RETURN;
END

DECLARE @AllServiceCount INT = 0;
SELECT @AllServiceCount = COUNT(*)
FROM dbo.vServiceRegFull
WHERE EncID = @EncID;

DECLARE @Categories NVARCHAR(MAX) = N'';
SELECT @Categories = STRING_AGG(CONVERT(NVARCHAR(MAX), ServiceCategoryName + N'(' + CONVERT(NVARCHAR(20), ServiceCategory) + N')=' + CONVERT(NVARCHAR(20), Cnt)), N'، ')
FROM
(
    SELECT ServiceCategory, MAX(ServiceCategoryName) AS ServiceCategoryName, COUNT(*) AS Cnt
    FROM dbo.vServiceRegFull
    WHERE EncID = @EncID
    GROUP BY ServiceCategory
) x;

SELECT
    CASE
        WHEN @AllServiceCount = 0 THEN N'برای این بیمار هیچ خدمت/دارو/لوازمی در vServiceRegFull ثبت نشده است؛ گزارش دارو و لوازم خالی خواهد بود.'
        ELSE N'برای این بیمار دارو یا لوازم در گروه‌های مورد انتظار گزارش ثبت نشده است. گزارش دارو و لوازم فقط ServiceCategoryهای 41،42،51،52 را چاپ می‌کند. گروه‌های ثبت‌شده برای بیمار: ' + ISNULL(@Categories, N'-')
    END AS Message;";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, sql);
        return dt.Rows.Count > 0 ? dt.Rows[0]["Message"]?.ToString() ?? string.Empty : string.Empty;
    }

    public string SaveBillDiscounts(IEnumerable<DischargeBillDetail> billDetails, int encID, int userPersID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";
        var rows = billDetails?.Where(x => x.EncBillID > 0).ToList() ?? new List<DischargeBillDetail>();
        if (rows.Count == 0) return "ردیفی برای ذخیره تخفیف صورتحساب وجود ندارد.";

        try
        {
            EnsureBillingColumns();
            const string updateSql = @"
UPDATE dbo.EncBill
   SET DiscountAmount = @DiscountAmount,
       AcceptCostCategory = @AcceptCostCategory
 WHERE EncBillID = @EncBillID;";

            var dal = new DataService();
            foreach (var row in rows)
            {
                var com = new SqlCommand();
                AddParam(com, "@EncBillID", row.EncBillID);
                AddParam(com, "@DiscountAmount", row.DiscountAmount);
                AddParam(com, "@AcceptCostCategory", row.AcceptCostCategory);
                dal.ExecuteNonQueryByText(CSet.cnStringHIS, com, updateSql);
            }

            var sumCom = new SqlCommand();
            AddParam(sumCom, "@EncID", encID);
            AddParam(sumCom, "@SDrAcceptAmount", GetSummary(encID).SDrAcceptAmount);
            AddParam(sumCom, "@PersID", userPersID);
            dal.GetDataTableBySP(CSet.cnStringHIS, sumCom, "spEncBillSummarySave");

            return "تخفیف‌های صورتحساب با موفقیت ذخیره شد.";
        }
        catch (Exception ex)
        {
            return "خطا در ذخیره تخفیف‌های صورتحساب: " + ex.Message;
        }
    }

    public string CancelAdmission(int encID, int userPersID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";

        const string checkSql = @"SELECT ISNULL(SUM(PayAmount), 0) AS PayAmount FROM dbo.Cash WHERE EncID = @EncID";
        var checkCom = new SqlCommand();
        AddParam(checkCom, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, checkCom, checkSql);
        var payAmount = dt.Rows.Count > 0 ? Convert.ToInt64(dt.Rows[0]["PayAmount"]) : 0;
        if (payAmount > 0)
            return "برای کنسلی بیمار، ابتدا باید وضعیت پرداخت/عودت در صندوق مشخص شود. بیمار دارای پرداخت ثبت‌شده است.";

        const string sql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
DECLARE @BedID INT = 0;
SELECT TOP 1 @BedID = ISNULL(BedID, 0) FROM dbo.EncInpatient WHERE EncID = @EncID;

UPDATE dbo.Enc
   SET EncStatus = 5,
       IsCancel = 1,
       PersID = CASE WHEN ISNULL(PersID,0)=0 THEN @UserPersID ELSE PersID END
 WHERE EncID = @EncID;

IF @BedID > 0
    UPDATE dbo.InpBed SET BedStatus = 0, UserPersID = @UserPersID, ActionDate = @Now WHERE BedID = @BedID;

IF OBJECT_ID(N'dbo.EncInpatient', N'U') IS NOT NULL
    UPDATE dbo.EncInpatient SET PreAdmissionStatus = 6, UserPersID=@UserPersID, ActionDate=@Now WHERE EncID=@EncID;";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        AddParam(com, "@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, sql);
        return "بیمار با موفقیت کنسل شد.";
    }


        private static void AddParam(SqlCommand com, string name, object? value)
    {
        com.Parameters.AddWithValue(name, value ?? DBNull.Value);
    }
}
