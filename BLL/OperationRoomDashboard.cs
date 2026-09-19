using APP;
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
}
