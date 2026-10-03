using APP;
using API.APP;
using BLL.Models;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL;

public class OperationRoomDashboard
{
    private readonly ConvertDtToList _convert = new();

    public List<OperationRoomPatient> GetWorklist(string? date1, string? date2, string? searchText, int statusFilter = -1)
    {
        const string tsql = @"
SELECT
    e.EncID,
    e.PatientID,
    LTRIM(RTRIM(ISNULL(p.FirstName,N'') + N' ' + ISNULL(p.LastName,N''))) AS FullName,
    ISNULL(p.NationalCode,N'') AS NationalCode,
    ISNULL(e.Age,0) AS Age,
    ISNULL(p.Gender,0) AS Gender,
    ISNULL(g.Name,N'') AS GenderName,
    ISNULL(e.EncType,0) AS EncType,
    ISNULL(et.Name,N'') AS EncTypeName,
    ISNULL(e.EncStatus,0) AS EncStatus,
    ISNULL(es.Name,N'') AS EncStatusName,
    ISNULL(e.StartDate,N'') AS StartDate,
    ISNULL(e.EndDate,N'') AS EndDate,
    ISNULL(ep.OprReserveDate,N'') AS OprReserveDate,
    ISNULL(e.ModID,0) AS ModID,
    ISNULL(e.DepID,0) AS DepID,
    ISNULL(d.Name,N'') AS DepName,
    ISNULL(e.DrID,0) AS DrID,
    ISNULL(dr.Name,N'') AS DrName,
    ISNULL(opr.OprPageCount,0) AS OprPageCount,
    ISNULL(opr.OprDoneCount,0) AS OprDoneCount,
    ISNULL(opr.OprDrugPageCount,0) AS OprDrugPageCount,
    ISNULL(fin.TotalAmount,0) AS TotalAmount,
    ISNULL(fin.PayAmount,0) AS PayAmount,
    ISNULL(fin.RemainAmount,0) AS RemainAmount,
    CASE
        WHEN ISNULL(e.ModID,0)=3 THEN N'پذیرش مستقیم اتاق عمل'
        WHEN ISNULL(ep.OprReserveDate,N'') <> N'' THEN N'رزرو عمل از پذیرش/DayCare'
        WHEN ISNULL(opr.OprPageCount,0)>0 THEN N'دارای برگه عمل'
        ELSE N'نامشخص'
    END AS QueueSource,
    CASE
        WHEN ISNULL(opr.OprDoneCount,0)>0 THEN N'عمل ثبت شده'
        WHEN ISNULL(opr.OprPageCount,0)>0 THEN N'در حال ثبت عمل'
        WHEN ISNULL(ep.OprReserveDate,N'') <> N'' THEN N'در انتظار عمل'
        ELSE N'در انتظار بررسی'
    END AS QueueStatus
FROM dbo.Enc e
INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
LEFT JOIN dbo.EncProp ep ON ep.EncID = e.EncID
LEFT JOIN dbo.Dep d ON d.DepID = e.DepID
LEFT JOIN dbo.vDr dr ON dr.DrID = e.DrID
LEFT JOIN dbo.vADR g ON g.ADName=N'Gender' AND g.ID=p.Gender
LEFT JOIN dbo.vADR et ON et.ADName=N'EncType' AND et.ID=e.EncType
LEFT JOIN dbo.vADR es ON es.ADName=N'EncStatus' AND es.ID=e.EncStatus
OUTER APPLY
(
    SELECT
        COUNT(CASE WHEN ISNULL(pg.ModID,0)=3 THEN 1 END) AS OprPageCount,
        COUNT(CASE WHEN po.PageID IS NOT NULL THEN 1 END) AS OprDoneCount,
        COUNT(CASE WHEN ISNULL(pg.ModID,0) IN (5,28) THEN 1 END) AS OprDrugPageCount
    FROM dbo.Page pg
    LEFT JOIN dbo.PageOpr po ON po.PageID = pg.PageID
    WHERE pg.EncID = e.EncID
) opr
OUTER APPLY
(
    SELECT
        SUM(ISNULL(pg.TotalAmount,0)) AS TotalAmount,
        SUM(ISNULL(pg.PayAmount,0)) AS PayAmount,
        SUM(ISNULL(pg.RemainAmount,0)) AS RemainAmount
    FROM dbo.Page pg
    WHERE pg.EncID = e.EncID
) fin
WHERE ISNULL(e.IsCancel,0)=0
  AND ISNULL(e.EncType,0) IN (1,2)
  AND ISNULL(e.EncStatus,0) NOT IN (4,5,27,28)
  AND
  (
        ISNULL(e.ModID,0)=3
     OR ISNULL(ep.OprReserveDate,N'') <> N''
     OR ISNULL(opr.OprPageCount,0)>0
  )
  AND (@StatusFilter < 0
       OR (@StatusFilter = 0 AND ISNULL(opr.OprDoneCount,0)=0)
       OR (@StatusFilter = 1 AND ISNULL(opr.OprDoneCount,0)>0))
  AND (@Date1=N'' OR LEFT(ISNULL(NULLIF(ep.OprReserveDate,N''), e.StartDate),10) >= @Date1)
  AND (@Date2=N'' OR LEFT(ISNULL(NULLIF(ep.OprReserveDate,N''), e.StartDate),10) <= @Date2)
  AND (
        @SearchText=N''
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
      )
ORDER BY ISNULL(NULLIF(ep.OprReserveDate,N''), e.StartDate) DESC, e.EncID DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@Date1", date1 ?? string.Empty);
        com.Parameters.AddWithValue("@Date2", date2 ?? string.Empty);
        com.Parameters.AddWithValue("@SearchText", searchText ?? string.Empty);
        com.Parameters.AddWithValue("@StatusFilter", statusFilter);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<OperationRoomPatient>(dt);
    }

    public List<OperationRoomPage> GetOperationPages(int encID)
    {
        if (encID <= 0) return new List<OperationRoomPage>();
        const string tsql = @"
SELECT
    p.PageID,
    p.PageCode,
    p.EncID,
    p.ModID,
    p.DepID,
    ISNULL(p.Date,N'') AS Date,
    ISNULL(p.Date2,N'') AS Date2,
    ISNULL(p.Date3,N'') AS Date3,
    ISNULL(p.TotalAmount,0) AS TotalAmount,
    ISNULL(p.PatientAmount,0) AS PatientAmount,
    ISNULL(p.PayAmount,0) AS PayAmount,
    ISNULL(p.DiscountAmount,0) AS DiscountAmount,
    ISNULL(p.ResultAmount,0) AS ResultAmount,
    ISNULL(p.RemainAmount,0) AS RemainAmount,
    ISNULL(p.IsReadOnly,0) AS IsReadOnly,
    CAST(CASE WHEN po.PageID IS NULL THEN 0 ELSE 1 END AS bit) AS HasOprData
FROM dbo.Page p
LEFT JOIN dbo.PageOpr po ON po.PageID = p.PageID
WHERE p.EncID = @EncID
  AND p.ModID = 3
ORDER BY p.PageID DESC";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<OperationRoomPage>(dt);
    }

    public OperationRoomPage CreateOperationPage(int encID, int userPersID)
    {
        if (encID <= 0) return new OperationRoomPage();
        var pageBll = new Page();
        var now = new SDate().ShamsiDate();
        var page = pageBll.PageCRUD(new BLL.Models.Page
        {
            CRUD = 0,
            EncID = encID,
            ModID = 3,
            DepID = 2,
            PageService = 1,
            Date = now,
            Date2 = now,
            Date3 = now,
            UserPersID = userPersID
        });

        return GetOperationPages(encID).FirstOrDefault(x => x.PageID == page.PageID)
               ?? GetOperationPages(encID).FirstOrDefault()
               ?? new OperationRoomPage { PageID = page.PageID, EncID = encID, ModID = 3, DepID = 2, Date = now };
    }

    public OperationRoomPageOpr LoadPageOpr(int pageID)
    {
        if (pageID <= 0) return new OperationRoomPageOpr();
        const string tsql = @"
SELECT TOP 1
    2 AS CRUD,
    PageID,
    ISNULL(OprServiceID,0) AS OprServiceID,
    ISNULL(OprCategory,0) AS OprCategory,
    ISNULL(OprCategory2,0) AS OprCategory2,
    ISNULL(OprType,0) AS OprType,
    ISNULL(ADrID,0) AS ADrID,
    ISNULL(AnesType,0) AS AnesType,
    ISNULL(OprTime,0) AS OprTime,
    ISNULL(OprStartTime,N'') AS OprStartTime,
    ISNULL(OprEndTime,N'') AS OprEndTime,
    ISNULL(AnesTime,0) AS AnesTime,
    ISNULL(AnesStartTime,N'') AS AnesStartTime,
    ISNULL(AnesEndTime,N'') AS AnesEndTime,
    ISNULL(RecoveryTime,0) AS RecoveryTime,
    ISNULL(RecoveryStartTime,N'') AS RecoveryStartTime,
    ISNULL(RecoveryEndTime,N'') AS RecoveryEndTime,
    ISNULL(AndoTime,0) AS AndoTime,
    ISNULL(TotalOprK,0) AS TotalOprK,
    ISNULL(TotalAnesK,0) AS TotalAnesK,
    ISNULL(TotalOprRoomK,0) AS TotalOprRoomK,
    ISNULL(UserPersID,0) AS UserPersID
FROM dbo.PageOpr
WHERE PageID = @PageID";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@PageID", pageID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<OperationRoomPageOpr>(dt).FirstOrDefault() ?? new OperationRoomPageOpr { CRUD = 0, PageID = pageID };
    }

    public string SavePageOpr(OperationRoomPageOpr item, int userPersID)
    {
        if (item == null || item.PageID <= 0) return "برگه عمل انتخاب نشده است.";
        if (item.OprServiceID <= 0) return "خدمت اصلی عمل الزامی است.";
        if (item.OprCategory <= 0) return "گروه/دسته عمل الزامی است.";
        if (item.ADrID <= 0) return "پزشک بیهوشی الزامی است.";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", item.CRUD <= 0 ? 0 : item.CRUD);
        com.Parameters.AddWithValue("@PageID", item.PageID);
        com.Parameters.AddWithValue("@OprServiceID", item.OprServiceID);
        com.Parameters.AddWithValue("@OprCategory", item.OprCategory);
        com.Parameters.AddWithValue("@OprCategory2", item.OprCategory2);
        com.Parameters.AddWithValue("@ADrID", item.ADrID);
        com.Parameters.AddWithValue("@AnesType", item.AnesType);
        com.Parameters.AddWithValue("@OprTime", item.OprTime);
        com.Parameters.AddWithValue("@OprStartTime", string.IsNullOrWhiteSpace(item.OprStartTime) ? DBNull.Value : item.OprStartTime);
        com.Parameters.AddWithValue("@OprEndTime", string.IsNullOrWhiteSpace(item.OprEndTime) ? DBNull.Value : item.OprEndTime);
        com.Parameters.AddWithValue("@AnesTime", item.AnesTime);
        com.Parameters.AddWithValue("@AnesStartTime", string.IsNullOrWhiteSpace(item.AnesStartTime) ? DBNull.Value : item.AnesStartTime);
        com.Parameters.AddWithValue("@AnesEndTime", string.IsNullOrWhiteSpace(item.AnesEndTime) ? DBNull.Value : item.AnesEndTime);
        com.Parameters.AddWithValue("@RecoveryTime", item.RecoveryTime);
        com.Parameters.AddWithValue("@RecoveryStartTime", string.IsNullOrWhiteSpace(item.RecoveryStartTime) ? DBNull.Value : item.RecoveryStartTime);
        com.Parameters.AddWithValue("@RecoveryEndTime", string.IsNullOrWhiteSpace(item.RecoveryEndTime) ? DBNull.Value : item.RecoveryEndTime);
        com.Parameters.AddWithValue("@AndoTime", item.AndoTime);
        com.Parameters.AddWithValue("@TotalOprK", item.TotalOprK);
        com.Parameters.AddWithValue("@TotalAnesK", item.TotalAnesK);
        com.Parameters.AddWithValue("@TotalOprRoomK", item.TotalOprRoomK);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().GetDataTableBySP(CSet.cnStringHIS, com, "spPageOprSave");
        return "اطلاعات پایه عمل با موفقیت ذخیره شد.";
    }

    public List<BLL.Models.Service> GetOprServiceList()
    {
        const string tsql = @"
SELECT ServiceID, ServiceCategory, ServiceCode, Name, Price, StartDate, EndDate
FROM dbo.vServiceOpr
ORDER BY Name";
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, new SqlCommand(), tsql);
        return _convert.ConvertDataTable<BLL.Models.Service>(dt);
    }

}
