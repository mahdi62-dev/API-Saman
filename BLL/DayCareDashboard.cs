using APP;
using BLL.Models;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL;

public class DayCareDashboard
{
    private readonly ConvertDtToList _convert = new();

    public List<InpatientWardPatient> GetWaitingList(int depID = 7, string? searchText = null)
    {
        return LoadPatients(searchText, 1);
    }

    public List<InpatientWardPatient> GetAdmittedList(int depID = 7, string? searchText = null)
    {
        return LoadPatients(searchText, 0);
    }

    public List<InpatientWardPatient> GetHistoryList(int depID = 7, string? searchText = null)
    {
        return LoadHistory(searchText);
    }

    private List<InpatientWardPatient> LoadPatients(string? searchText, int waiting)
    {
        var com = new SqlCommand();
        AddParam(com, "@SearchText", searchText ?? "");
        AddParam(com, "@Waiting", waiting);

        var tsql = PatientSelectSql + @"
WHERE ISNULL(e.IsCancel, 0) = 0
  AND ISNULL(e.EncStatus, 0) NOT IN (3, 4, 5, 27, 28)
  AND ISNULL(e.EncType, 0) = 1
  AND ISNULL(e.ModID, 0) = 7
  AND (
        (@Waiting = 1 AND (ei.EncID IS NULL OR ISNULL(ei.BedID, 0) = 0 OR ISNULL(ei.PreAdmissionStatus, 1) = 1))
        OR
        (@Waiting = 0 AND ISNULL(ei.BedID, 0) > 0 AND ISNULL(ei.PreAdmissionStatus, 0) >= 2)
      )
  AND (
        @SearchText = N''
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
      )
ORDER BY e.EncID DESC";

        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<InpatientWardPatient>(dt);
    }

    private List<InpatientWardPatient> LoadHistory(string? searchText)
    {
        var com = new SqlCommand();
        AddParam(com, "@SearchText", searchText ?? "");

        var tsql = PatientSelectSql + @"
WHERE ISNULL(e.IsCancel, 0) = 0
  AND ISNULL(e.EncType, 0) = 1
  AND ISNULL(e.ModID, 0) = 7
  AND (ISNULL(e.EncStatus, 0) IN (3, 4) OR ISNULL(ei.PreAdmissionStatus, 0) >= 5)
  AND (
        @SearchText = N''
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
      )
ORDER BY e.EncID DESC";

        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<InpatientWardPatient>(dt);
    }

    private const string PatientSelectSql = @"
SELECT
    e.EncID,
    ISNULL(e.PatientID, 0) AS PatientID,
    ISNULL(p.NationalCode, N'') AS NationalCode,
    ISNULL(p.FirstName, N'') AS FirstName,
    ISNULL(p.LastName, N'') AS LastName,
    ISNULL(p.FatherName, N'') AS FatherName,
    LTRIM(RTRIM(ISNULL(p.FirstName, N'') + N' ' + ISNULL(p.LastName, N''))) AS FullName,
    ISNULL(e.Age, 0) AS Age,
    ISNULL(p.Gender, 0) AS Gender,
    ISNULL(g.Name, N'') AS GenderName,
    ISNULL(ec.Mobile, N'') AS Mobile,
    ISNULL(e.StartDate, N'') AS StartDate,
    ISNULL(e.EncType, 0) AS EncType,
    ISNULL(e.EncStatus, 0) AS EncStatus,
    ISNULL(es.Name, N'') AS EncStatusName,
    ISNULL(e.ModID, 0) AS ModID,
    ISNULL(e.DepID, 0) AS EncDepID,
    ISNULL(w.WardID, 0) AS WardID,
    ISNULL(w.WardName, N'') AS WardName,
    ISNULL(w.DepID, 7) AS WardDepID,
    ISNULL(r.RoomID, 0) AS RoomID,
    ISNULL(r.RoomName, r.RoomNo) AS RoomName,
    ISNULL(ei.BedID, 0) AS BedID,
    ISNULL(b.BedNo, N'') AS BedNo,
    ISNULL(b.BedName, N'') AS BedName,
    LTRIM(RTRIM(ISNULL(b.BedNo, N'') + CASE WHEN ISNULL(b.BedName, N'') <> N'' THEN N' - ' + b.BedName ELSE N'' END)) AS BedDisplayName,
    ISNULL(b.BedClassID, ISNULL(ei.BedClass, 0)) AS BedClassID,
    ISNULL(bc.BedClassName, N'') AS BedClassName,
    ISNULL(b.BedStatus, 0) AS BedStatus,
    CASE ISNULL(b.BedStatus, 0)
        WHEN 0 THEN N'آزاد'
        WHEN 1 THEN N'اشغال'
        WHEN 2 THEN N'رزرو'
        WHEN 3 THEN N'غیرفعال'
        WHEN 4 THEN N'تعمیرات'
        WHEN 5 THEN N'پاکسازی/بلوکه'
        ELSE N''
    END AS BedStatusName,
    ISNULL(ei.AdmissionType, 0) AS AdmissionType,
    ISNULL(at.Name, N'') AS AdmissionTypeName,
    ISNULL(ei.AdmissionSource, 0) AS AdmissionSource,
    ISNULL(src.Name, N'') AS AdmissionSourceName,
    ISNULL(ei.AdmissionDiagnosis, N'') AS AdmissionDiagnosis,
    ISNULL(ei.InitialDiagnosis, N'') AS InitialDiagnosis,
    ISNULL(ei.ICD10Code, N'') AS ICD10Code,
    ISNULL(ei.IsolationRequired, 0) AS IsolationRequired,
    ISNULL(ei.FallRisk, 0) AS FallRisk,
    ISNULL(ei.PressureUlcerRisk, 0) AS PressureUlcerRisk,
    ISNULL(ei.InfectionRisk, 0) AS InfectionRisk,
    ISNULL(ei.CompanionFullName, N'') AS CompanionFullName,
    ISNULL(ei.CompanionMobile, N'') AS CompanionMobile,
    ISNULL(ei.EmergencyContactName, N'') AS EmergencyContactName,
    ISNULL(ei.EmergencyContactMobile, N'') AS EmergencyContactMobile,
    ISNULL(ei.DepositAmount, 0) AS DepositAmount,
    ISNULL(pageAgg.PageCount, 0) AS PageCount,
    ISNULL(serviceAgg.ServiceRegCount, 0) AS ServiceRegCount,
    ISNULL(cash.CashCount, 0) AS CashCount,
    ISNULL(dis.DiscountCount, 0) AS DiscountCount,
    ISNULL(pageAgg.PageTotalAmount, 0) AS PageTotalAmount,
    ISNULL(pageAgg.PageRemainAmount, 0) AS PageRemainAmount,
    ISNULL(cash.CashAmount, 0) AS CashAmount,
    CAST(0 AS INT) AS DiscountCount,
    CAST(0 AS BIGINT) AS DiscountAmount,
    ISNULL(nurseTeam.NurseTeamCount, 0) AS NurseTeamCount,
    CASE WHEN ISNULL(nurseTeam.NurseTeamCount, 0) >= 3 THEN N'کامل'
         WHEN ISNULL(nurseTeam.NurseTeamCount, 0) > 0 THEN N'ناقص'
         ELSE N'ثبت نشده' END AS NurseTeamStatus,
    ISNULL(lastService.LastServiceName, N'') AS LastServiceName,
    ISNULL(lastService.LastServiceDate, N'') AS LastServiceDate,
    ISNULL(lastCash.LastCashDate, N'') AS LastCashDate,
    ISNULL(lastCash.LastCashAmount, 0) AS LastCashAmount,
    ISNULL(lastCash.LastCashPayTypeName, N'') AS LastCashPayTypeName,
    ISNULL(nurseTeam.NurseDayName, N'') AS NurseDayName,
    ISNULL(nurseTeam.NurseEveningName, N'') AS NurseEveningName,
    ISNULL(nurseTeam.NurseNightName, N'') AS NurseNightName,
    0 AS StayDays
FROM dbo.Enc e
INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
LEFT JOIN dbo.EncInpatient ei ON ei.EncID = e.EncID
LEFT JOIN dbo.EncContact ec ON ec.EncID = e.EncID
LEFT JOIN dbo.InpBed b ON b.BedID = ISNULL(ei.BedID, 0)
LEFT JOIN dbo.InpRoom r ON r.RoomID = ISNULL(NULLIF(ei.RoomID, 0), b.RoomID)
LEFT JOIN dbo.InpWard w ON w.WardID = ISNULL(NULLIF(ei.WardID, 0), ISNULL(r.WardID, b.WardID))
LEFT JOIN dbo.InpBedClass bc ON bc.BedClassID = ISNULL(b.BedClassID, ISNULL(ei.BedClass, 0))
LEFT JOIN dbo.vADR g ON g.ADName = N'Gender' AND g.ID = p.Gender
LEFT JOIN dbo.vADR es ON es.ADName = N'EncStatus' AND es.ID = e.EncStatus
LEFT JOIN dbo.vADR at ON at.ADName = N'InpatientAdmissionType' AND at.ID = ISNULL(ei.AdmissionType, 0)
LEFT JOIN dbo.vADR src ON src.ADName = N'InpatientAdmissionSource' AND src.ID = ISNULL(ei.AdmissionSource, 0)
OUTER APPLY
(
    SELECT
        COUNT(*) AS PageCount,
        ISNULL(SUM(pg.TotalAmount), 0) AS PageTotalAmount,
        ISNULL(SUM(pg.RemainAmount), 0) AS PageRemainAmount
    FROM dbo.Page pg
    WHERE pg.EncID = e.EncID
) pageAgg
OUTER APPLY
(
    SELECT COUNT(sr.SRID) AS ServiceRegCount
    FROM dbo.Page pg
    INNER JOIN dbo.ServiceReg sr ON sr.PageID = pg.PageID
    WHERE pg.EncID = e.EncID
) serviceAgg
OUTER APPLY
(
    SELECT COUNT(*) AS CashCount, ISNULL(SUM(PayAmount), 0) AS CashAmount
    FROM dbo.Cash c
    WHERE c.EncID = e.EncID
) cash
OUTER APPLY
(
    SELECT TOP 1
        ISNULL(sro.ServiceModifierName, s.Name) AS LastServiceName,
        ISNULL(pg.Date, N'') AS LastServiceDate
    FROM dbo.Page pg
    INNER JOIN dbo.ServiceReg sr ON sr.PageID = pg.PageID
    INNER JOIN dbo.Service s ON s.ServiceID = sr.ServiceID
    LEFT JOIN dbo.vServiceRegOpr sro ON sro.SRID = sr.SRID
    WHERE pg.EncID = e.EncID
    ORDER BY pg.PageID DESC, sr.SRID DESC
) lastService
OUTER APPLY
(
    SELECT TOP 1
        ISNULL(c.CashDate, N'') AS LastCashDate,
        ISNULL(c.PayAmount, 0) AS LastCashAmount,
        ISNULL(pt.Name, N'') AS LastCashPayTypeName
    FROM dbo.Cash c
    LEFT JOIN dbo.vADR pt ON pt.ADName = N'PayType' AND pt.ID = c.PayType
    WHERE c.EncID = e.EncID
    ORDER BY c.CashID DESC
) lastCash
OUTER APPLY
(
    SELECT
        COUNT(DISTINCT CASE WHEN ISNULL(et.PersID, 0) > 0 THEN et.RoleID END) AS NurseTeamCount,
        MAX(CASE WHEN et.RoleID = 18 THEN ISNULL(pn.Name, N'') ELSE N'' END) AS NurseDayName,
        MAX(CASE WHEN et.RoleID = 28 THEN ISNULL(pn.Name, N'') ELSE N'' END) AS NurseEveningName,
        MAX(CASE WHEN et.RoleID = 19 THEN ISNULL(pn.Name, N'') ELSE N'' END) AS NurseNightName
    FROM dbo.EncTeam et
    LEFT JOIN SamanERP.dbo.vPersonnel pn ON pn.PersID = et.PersID
    WHERE et.EncID = e.EncID
      AND et.RoleID IN (18, 28, 19)
      AND ISNULL(et.PersID, 0) > 0
) nurseTeam
";

    public string AdmitToBed(int encID, int wardID, int roomID, int bedID, int userPersID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";
        if (wardID <= 0 || roomID <= 0 || bedID <= 0) return "بخش، اتاق و تخت/صندلی DayCare الزامی است.";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        AddParam(com, "@WardID", wardID);
        AddParam(com, "@RoomID", roomID);
        AddParam(com, "@BedID", bedID);
        AddParam(com, "@UserPersID", userPersID);

        const string tsql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
DECLARE @DepID INT = 7;
DECLARE @BedClassID INT = 0;

IF NOT EXISTS (SELECT 1 FROM dbo.Enc WHERE EncID = @EncID AND ISNULL(IsCancel,0)=0 AND ISNULL(EncType,0)=1 AND ISNULL(ModID,0)=7)
BEGIN
    SELECT N'این پذیرش در لیست انتظار DayCare معتبر نیست.' AS Message;
    RETURN;
END

IF EXISTS (SELECT 1 FROM dbo.InpBed WHERE BedID = @BedID AND (ISNULL(IsActive,0)=0 OR ISNULL(BedStatus,0) <> 0))
BEGIN
    SELECT N'تخت/صندلی انتخاب‌شده آزاد نیست.' AS Message;
    RETURN;
END

SELECT TOP 1 @DepID = ISNULL(w.DepID, 7), @BedClassID = ISNULL(b.BedClassID, 0)
FROM dbo.InpBed b
INNER JOIN dbo.InpRoom r ON r.RoomID = b.RoomID
INNER JOIN dbo.InpWard w ON w.WardID = r.WardID
WHERE b.BedID = @BedID AND r.RoomID = @RoomID AND w.WardID = @WardID;

IF @@ROWCOUNT = 0
BEGIN
    SELECT N'ارتباط بخش، اتاق و تخت/صندلی معتبر نیست.' AS Message;
    RETURN;
END

IF EXISTS (SELECT 1 FROM dbo.EncInpatient WHERE EncID = @EncID)
BEGIN
    UPDATE dbo.EncInpatient
       SET WardID = @WardID,
           RoomID = @RoomID,
           BedID = @BedID,
           BedClass = @BedClassID,
           PreAdmissionStatus = 2,
           FinalAdmissionDate = @Now,
           FinalAdmissionUserPersID = @UserPersID,
           UserPersID = @UserPersID,
           ActionDate = @Now
     WHERE EncID = @EncID;
END
ELSE
BEGIN
    INSERT INTO dbo.EncInpatient
    (EncID, WardID, RoomID, BedID, BedClass, PreAdmissionStatus, FinalAdmissionDate, FinalAdmissionUserPersID, UserPersID, ActionDate, CenterID)
    VALUES
    (@EncID, @WardID, @RoomID, @BedID, @BedClassID, 2, @Now, @UserPersID, @UserPersID, @Now, 1);
END

UPDATE dbo.InpBed
   SET BedStatus = 1,
       UserPersID = @UserPersID,
       ActionDate = @Now
 WHERE BedID = @BedID;

UPDATE dbo.Enc
   SET DepID = @DepID,
       EncStatus = CASE WHEN ISNULL(EncStatus,0) IN (0,1) THEN 2 ELSE EncStatus END,
       PersID = CASE WHEN ISNULL(PersID,0)=0 THEN @UserPersID ELSE PersID END
 WHERE EncID = @EncID;

SELECT N'پذیرش بیمار در بخش مراقبت روزانه انجام شد.' AS Message;";

        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return dt.Rows.Count > 0 ? dt.Rows[0]["Message"]?.ToString() ?? "" : "";
    }



    public List<InpatientWardPatient> SearchHistory(string? date1, string? date2, string? searchText = null)
    {
        var com = new SqlCommand();
        AddParam(com, "@Date1", date1 ?? "");
        AddParam(com, "@Date2", date2 ?? "");
        AddParam(com, "@SearchText", searchText ?? "");

        var tsql = PatientSelectSql + @"
WHERE ISNULL(e.IsCancel, 0) = 0
  AND ISNULL(e.EncType, 0) = 1
  AND ISNULL(e.ModID, 0) = 7
  AND (@Date1 = N'' OR LEFT(ISNULL(e.StartDate, N''), 10) >= @Date1)
  AND (@Date2 = N'' OR LEFT(ISNULL(e.StartDate, N''), 10) <= @Date2)
  AND (
        @SearchText = N''
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
        OR ISNULL(ec.Mobile, N'') LIKE N'%' + @SearchText + N'%'
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
      )
ORDER BY e.EncID DESC";

        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<InpatientWardPatient>(dt);
    }



    public string SendToDischargeQueue(int encID, int userPersID)
    {
        if (encID <= 0) return "کد پذیرش نامعتبر است.";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        AddParam(com, "@UserPersID", userPersID);

        const string tsql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
DECLARE @BedID INT = 0;

IF NOT EXISTS (SELECT 1 FROM dbo.Enc WHERE EncID = @EncID AND ISNULL(IsCancel,0)=0 AND ISNULL(EncType,0)=1 AND ISNULL(ModID,0)=7)
BEGIN
    SELECT N'این پذیرش، پذیرش فعال DayCare نیست.' AS Message;
    RETURN;
END

SELECT TOP 1 @BedID = ISNULL(BedID, 0)
FROM dbo.EncInpatient
WHERE EncID = @EncID;

-- طبق روال ترخیص قدیمی، وضعیت 3 یعنی ترخیص درمانی/ارسال به صف ترخیص و وضعیت 4 تسویه/ترخیص نهایی است.
-- در برخی دیتابیس‌های قدیمی، SPهای محاسبه صورتحساب ممکن است به ستون‌های متفاوتی وابسته باشند؛
-- بنابراین وضعیت و EndDate را قطعی ثبت می‌کنیم و محاسبات قدیمی را به صورت امن تلاش می‌کنیم تا خطای ساختاری مانع خروج بیمار نشود.
UPDATE dbo.Enc
   SET EncStatus = 3,
       EndDate = @Now,
       PersID = CASE WHEN ISNULL(PersID,0)=0 THEN @UserPersID ELSE PersID END
 WHERE EncID = @EncID;

BEGIN TRY
    EXEC dbo.spEncBillSave 0, @EncID, @UserPersID;
    EXEC dbo.spEncBillSummarySave @EncID, @UserPersID;
END TRY
BEGIN CATCH
    -- محاسبات صورتحساب در صفحه ترخیص قابل تکرار است؛ خطای آن نباید تخت DayCare را اشغال نگه دارد.
END CATCH;

IF OBJECT_ID(N'dbo.EncInpatient', N'U') IS NOT NULL
BEGIN
    UPDATE dbo.EncInpatient
       SET PreAdmissionStatus = 5,
           FinalAdmissionDate = CASE WHEN NULLIF(LTRIM(RTRIM(ISNULL(FinalAdmissionDate, N''))), N'') IS NULL THEN @Now ELSE FinalAdmissionDate END,
           UserPersID = @UserPersID,
           ActionDate = @Now
     WHERE EncID = @EncID;
END

IF ISNULL(@BedID, 0) > 0
BEGIN
    UPDATE dbo.InpBed
       SET BedStatus = 0,
           UserPersID = @UserPersID,
           ActionDate = @Now
     WHERE BedID = @BedID;
END

SELECT N'بیمار به صف ترخیص ارسال شد و تخت/صندلی آزاد گردید.' AS Message;";

        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return dt.Rows.Count > 0 ? dt.Rows[0]["Message"]?.ToString() ?? "" : "";
    }


        public List<DayCareHistoryPage> GetHistoryPages(int encID)
    {
        if (encID <= 0) return new List<DayCareHistoryPage>();

        const string tsql = @"
SELECT
    p.PageID,
    p.PageCode,
    ISNULL(p.Date, N'') AS Date,
    p.DepID,
    ISNULL(d.Name, N'') AS DepName,
    ISNULL(p.TotalAmount, 0) AS TotalAmount,
    ISNULL(p.InsuranceAmount, 0) AS InsuranceAmount,
    ISNULL(p.PatientAmount, 0) AS PatientAmount,
    ISNULL(p.PayAmount, 0) AS PayAmount,
    ISNULL(p.DiscountAmount, 0) AS DiscountAmount,
    ISNULL(p.ResultAmount, 0) AS ResultAmount,
    ISNULL(p.RemainAmount, 0) AS RemainAmount,
    ISNULL(p.IsReadOnly, 0) AS IsReadOnly,
    ISNULL(p.IsCash, 0) AS IsCash
FROM dbo.Page p
LEFT JOIN dbo.Dep d ON d.DepID = p.DepID
WHERE p.EncID = @EncID
ORDER BY p.Date DESC, p.PageID DESC";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<DayCareHistoryPage>(dt);
    }

    public List<DayCareHistoryService> GetHistoryServices(int encID)
    {
        if (encID <= 0) return new List<DayCareHistoryService>();

        const string tsql = @"
SELECT
    p.PageID,
    p.PageCode,
    ISNULL(p.Date, N'') AS PageDate,
    sr.SRID,
    sr.ServiceCategory,
    ISNULL(cat.Name2, cat.Name) AS ServiceCategoryName,
    ISNULL(s.ServiceCode, 0) AS ServiceCode,
    ISNULL(sro.ServiceModifierName, s.Name) AS ServiceName,
    ISNULL(sr.Num, 0) AS Num,
    ISNULL(dr.Name, N'') AS DrName,
    ISNULL(per.Name, N'') AS PersName,
    ISNULL(sr.TotalAmount, 0) AS TotalAmount,
    ISNULL(sr.PatientAmount, 0) AS PatientAmount,
    ISNULL(sr.InsuranceAmount, 0) AS InsuranceAmount,
    ISNULL(sr.DiscountPrice, 0) AS DiscountPrice,
    ISNULL(sr.ResultAmount, 0) AS ResultAmount
FROM dbo.Page p
INNER JOIN dbo.ServiceReg sr ON sr.PageID = p.PageID
INNER JOIN dbo.Service s ON s.ServiceID = sr.ServiceID
LEFT JOIN dbo.vServiceRegOpr sro ON sro.SRID = sr.SRID
LEFT JOIN dbo.vServiceCategory cat ON cat.ID = sr.ServiceCategory
LEFT JOIN dbo.vDr dr ON dr.DrID = sr.DrID
LEFT JOIN SamanERP.dbo.vPersonnel per ON per.PersID = sr.PersID
WHERE p.EncID = @EncID
ORDER BY p.Date DESC, p.PageID DESC, sr.SRID DESC";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<DayCareHistoryService>(dt);
    }

    public List<DayCareHistoryCash> GetHistoryCash(int encID)
    {
        if (encID <= 0) return new List<DayCareHistoryCash>();

        const string tsql = @"
SELECT
    CashID,
    PageID,
    ISNULL(CashDate, N'') AS CashDate,
    ISNULL(CashTypeName, N'') AS CashTypeName,
    ISNULL(PayGroupName, N'') AS PayGroupName,
    ISNULL(PayTypeName, N'') AS PayTypeName,
    ISNULL(BankName, N'') AS BankName,
    ISNULL(PayAmount, 0) AS PayAmount,
    ISNULL(Note, N'') AS Note,
    ISNULL(PersName, N'') AS PersName
FROM dbo.vCash
WHERE EncID = @EncID
ORDER BY CashDate DESC, CashID DESC";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<DayCareHistoryCash>(dt);
    }

    public List<DayCareHistoryDiscount> GetHistoryDiscounts(int encID)
    {
        if (encID <= 0) return new List<DayCareHistoryDiscount>();

        const string tsql = @"
SELECT
    DiscountID,
    PageID,
    ISNULL(Date, N'') AS Date,
    ISNULL(DiscountReferTypeName, N'') AS DiscountReferTypeName,
    ISNULL(DiscountActionTakenName, N'') AS DiscountActionTakenName,
    ISNULL(DiscountTypeName, N'') AS DiscountTypeName,
    ISNULL(DiscountAmount, 0) AS DiscountAmount,
    ISNULL(Note, N'') AS Note,
    ISNULL(PersName, N'') AS PersName
FROM dbo.vDiscount
WHERE EncID = @EncID
  AND ISNULL(IsDisable, 0) = 0
ORDER BY Date DESC, DiscountID DESC";

        var com = new SqlCommand();
        AddParam(com, "@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<DayCareHistoryDiscount>(dt);
    }

        private static void AddParam(SqlCommand com, string name, object? value)
    {
        com.Parameters.AddWithValue(name, value ?? DBNull.Value);
    }
}
