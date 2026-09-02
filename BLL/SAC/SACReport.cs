using System.Data;
using APP;
using BLL.Models.SAC;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL.SAC;

public class SACReport
{
    private readonly ConvertDtToList _convert = new();

    public void SACReportSave(object RepID, object PersID, bool? Permission, object UserPersID)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@RepID", RepID);
        com.Parameters.AddWithValue("@PersID", PersID);
        com.Parameters.AddWithValue("@Permission", Permission);
        com.Parameters.AddWithValue("@UserPersID", UserPersID);

        var dalData = new DataService();
        dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spSACUserPermissionReport");
    }

    public DataTable SACReportLoad(int PersID)
    {
        var TSQL = @"SELECT RepID 
                            FROM SamanHIS.dbo.SACUserPermissionReport
                            WHERE PersID = @PersID";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@PersID", PersID);

        var dalData = new DataService();
        return dalData.GetDataTableByText(CSet.cnStringHIS, com, TSQL);
    }

    public List<ReportPermissionItem> GetReportPermissionList(int persID)
    {
        /*
            مبنا همان UcSACReport ویندوزی است:
            TreeLoadData -> BLL.Report.Report.RepListAllLoad -> SamanReport.dbo.vReport WHERE IsRep=1 AND RepID>0

            تفاوت لازم برای Blazor:
            DxTreeView اگر ParentID در DataSource نباشد، نودهای orphan را درست نمایش نمی‌دهد.
            بنابراین گزارش‌های واقعی (IsRep=1) را به همراه شاخه‌های والدشان می‌خوانیم؛
            اگر والد در دیتابیس نبود، ParentID در C# صفر می‌شود تا درخت خالی نشود.
        */
        const string tsql = @"
;WITH ReportLeaf AS
(
    SELECT *
    FROM SamanReport.dbo.vReport
    WHERE ISNULL(IsRep, 0) = 1
      AND ISNULL(RepID, 0) > 0
), ReportTree AS
(
    SELECT r.*
    FROM ReportLeaf r

    UNION ALL

    SELECT p.*
    FROM SamanReport.dbo.vReport p
    INNER JOIN ReportTree c ON c.ParentID = p.RepID
    WHERE ISNULL(p.RepID, 0) > 0
)
SELECT DISTINCT
    r.RepID,
    ISNULL(r.Name, N'') AS Name,
    ISNULL(r.FullName, ISNULL(r.Name, N'')) AS FullName,
    ISNULL(r.ParentID, 0) AS ParentID,
    CAST(ISNULL(r.IsRep, 0) AS bit) AS IsRep,
    ISNULL(r.RepType, 0) AS RepType,
    ISNULL(r.RepCode, N'') AS RepCode,
    CAST(CASE WHEN rp.RepID IS NULL THEN 0 ELSE 1 END AS bit) AS IsAllow,
    CAST(0 AS bit) AS IsChanged
FROM ReportTree r
LEFT JOIN SamanHIS.dbo.SACUserPermissionReport rp
       ON rp.RepID = r.RepID AND rp.PersID = @PersID
ORDER BY ParentID, IsRep, RepID
OPTION (MAXRECURSION 100);";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@PersID", persID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringReport, com, tsql);
        var list = _convert.ConvertDataTable<ReportPermissionItem>(dt);

        NormalizeMissingParents(list);
        return list;
    }

    public void SaveReportPermissionList(IEnumerable<ReportPermissionItem> reportList, int persID, int userPersID)
    {
        if (persID <= 0) return;

        var list = reportList?.ToList() ?? new List<ReportPermissionItem>();
        var allowedIds = BuildAllowedReportAndParentIDs(list);

        var values = allowedIds.Count == 0
            ? ""
            : string.Join(",", allowedIds.Select(id => $"({id})"));

        var tsql = @"
DECLARE @Now NCHAR(16);
SELECT @Now = SamanHIS.dbo.SCurdatetime();

BEGIN TRAN;

DELETE FROM SamanHIS.dbo.SACUserPermissionReport
WHERE PersID = @PersID;

";

        if (!string.IsNullOrWhiteSpace(values))
        {
            tsql += $@"
INSERT INTO SamanHIS.dbo.SACUserPermissionReport(RepID, PersID, UserPersID, ActionDate, CenterID)
SELECT v.RepID, @PersID, @UserPersID, @Now, 1
FROM (VALUES {values}) v(RepID);
";
        }

        tsql += "\nCOMMIT TRAN;";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@PersID", persID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

    public void CopyReportPermission(int sourcePersID, int targetPersID, int userPersID)
    {
        if (sourcePersID <= 0 || targetPersID <= 0 || sourcePersID == targetPersID) return;

        const string tsql = @"
DECLARE @Now NCHAR(16);
SELECT @Now = SamanHIS.dbo.SCurdatetime();

BEGIN TRAN;

DELETE FROM SamanHIS.dbo.SACUserPermissionReport
WHERE PersID = @TargetPersID;

INSERT INTO SamanHIS.dbo.SACUserPermissionReport(RepID, PersID, UserPersID, ActionDate, CenterID)
SELECT RepID, @TargetPersID, @UserPersID, @Now, ISNULL(CenterID, 1)
FROM SamanHIS.dbo.SACUserPermissionReport
WHERE PersID = @SourcePersID;

COMMIT TRAN;";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@SourcePersID", sourcePersID);
        com.Parameters.AddWithValue("@TargetPersID", targetPersID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

    private static void NormalizeMissingParents(List<ReportPermissionItem> list)
    {
        var ids = list.Select(x => x.RepID).ToHashSet();
        foreach (var item in list)
        {
            if (item.ParentID > 0 && !ids.Contains(item.ParentID))
                item.ParentID = 0;
        }
    }

    private static List<int> BuildAllowedReportAndParentIDs(List<ReportPermissionItem> list)
    {
        var byId = list.ToDictionary(x => x.RepID, x => x);
        var result = new HashSet<int>();

        foreach (var item in list.Where(x => x.IsAllow && x.RepID > 0))
        {
            var current = item;
            while (current != null && current.RepID > 0 && result.Add(current.RepID))
            {
                if (current.ParentID <= 0 || !byId.TryGetValue(current.ParentID, out var parent))
                    break;

                current = parent;
            }
        }

        return result.OrderBy(x => x).ToList();
    }
}
