using System.Data;
using APP;
using DAL;
using Microsoft.Data.SqlClient;

//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BLL;

public partial class Cash
{
    private readonly ConvertDRowToModel _appConvertDRowToModel = new();
    private readonly ConvertDtToList _appConvertDtToList = new();

    public Models.Cash CashCRUD(Models.Cash cash)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", cash.CRUD);
        com.Parameters.AddWithValue("@ModID", cash.ModID);
        com.Parameters.AddWithValue("@CashID", cash.CashID);
        //com.Parameters.AddWithValue("@IsEdited", cash.IsEdited);
        com.Parameters.AddWithValue("@CashType", cash.CashType);
        com.Parameters.AddWithValue("@EncID", cash.EncID);
        com.Parameters.AddWithValue("@PageID", cash.PageID);
        com.Parameters.AddWithValue("@CashDate", cash.CashDate);
        com.Parameters.AddWithValue("@PayType", cash.PayType);
        com.Parameters.AddWithValue("@PayGroup", cash.PayGroup);
        com.Parameters.AddWithValue("@TransType", cash.TransType);
        com.Parameters.AddWithValue("@PayAmount", cash.PayAmount);
        com.Parameters.AddWithValue("@Bank", cash.Bank);
        com.Parameters.AddWithValue("@BankNumber", cash.BankNumber);
        com.Parameters.AddWithValue("@BankDate", cash.BankDate);
        com.Parameters.AddWithValue("@DepID", cash.DepID);
        com.Parameters.AddWithValue("@Note", cash.Note);
        com.Parameters.AddWithValue("@DrID", cash.DrID);
        com.Parameters.AddWithValue("@Receiver", cash.Receiver);
        //com.Parameters.AddWithValue("@IsClosed", cash.IsClosed);
        com.Parameters.AddWithValue("@About", cash.About);
        com.Parameters.AddWithValue("@UserPersID", cash.UserPersID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spCash");

        DataRow dRow = null;
        if (dt.Rows.Count > 0)
            dRow = dt.Rows[0];

        return _appConvertDRowToModel.CreateItemFromRow<Models.Cash>(dRow);
    }


    public DataTable CashWaitListLoad(object CRUD, object CashType, bool IsOtherDays)
    {
        var com = new SqlCommand();

        com.Parameters.AddWithValue("@CRUD", CRUD);
        com.Parameters.AddWithValue("@CashType", CashType);
        com.Parameters.AddWithValue("@IsOtherDays", IsOtherDays);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spCashWait");
        return dt;
    }



    public void CashPageReceiptUpdate(Models.Cash cash, int userPersID)
    {
        if (cash == null || cash.CashID <= 0) return;

        const string tsql = @"
            DECLARE @Now NCHAR(16);
            SELECT @Now = SamanHIS.dbo.SCurdatetime();

            UPDATE dbo.Cash
               SET CashDate = CASE WHEN @CashDate IS NULL OR LTRIM(RTRIM(@CashDate)) = N'' THEN CashDate ELSE @CashDate END,
                   PayType = @PayType,
                   PayGroup = @PayGroup,
                   Bank = @Bank,
                   PayAmount = @PayAmount,
                   Note = @Note,
                   BankNumber = @BankNumber,
                   BankDate = @BankDate,
                   UserPersID = CASE WHEN @UserPersID > 0 THEN @UserPersID ELSE UserPersID END,
                   ActionDate = @Now
             WHERE CashID = @CashID;

            IF @PageID > 0
                EXEC dbo.spPageAmountSave @PageID = @PageID, @IsCash = 1;";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CashID", cash.CashID);
        com.Parameters.AddWithValue("@PageID", cash.PageID);
        com.Parameters.AddWithValue("@CashDate", (object?)cash.CashDate ?? DBNull.Value);
        com.Parameters.AddWithValue("@PayType", cash.PayType);
        com.Parameters.AddWithValue("@PayGroup", cash.PayGroup);
        com.Parameters.AddWithValue("@Bank", cash.Bank ?? 0);
        com.Parameters.AddWithValue("@PayAmount", cash.PayAmount);
        com.Parameters.AddWithValue("@Note", (object?)cash.Note ?? DBNull.Value);
        com.Parameters.AddWithValue("@BankNumber", (object?)cash.BankNumber ?? DBNull.Value);
        com.Parameters.AddWithValue("@BankDate", (object?)cash.BankDate ?? DBNull.Value);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

    public List<Models.Cash> CashListCRUD(Models.Cash cash)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", cash.CRUD);
        com.Parameters.AddWithValue("@FuncType", cash.FuncType);
        com.Parameters.AddWithValue("@ModID", cash.ModID);
        com.Parameters.AddWithValue("@CashID", cash.CashID);
        //com.Parameters.AddWithValue("@IsEdited", cash.IsEdited);
        com.Parameters.AddWithValue("@CashType", cash.CashType);
        com.Parameters.AddWithValue("@EncID", cash.EncID);
        com.Parameters.AddWithValue("@PageID", cash.PageID);
        com.Parameters.AddWithValue("@CashDate", cash.CashDate);
        com.Parameters.AddWithValue("@PayType", cash.PayType);
        com.Parameters.AddWithValue("@PayGroup", cash.PayGroup);
        com.Parameters.AddWithValue("@TransType", cash.TransType);
        com.Parameters.AddWithValue("@PayAmount", cash.PayAmount);
        com.Parameters.AddWithValue("@Bank", cash.Bank);
        com.Parameters.AddWithValue("@BankNumber", cash.BankNumber);
        com.Parameters.AddWithValue("@BankDate", cash.BankDate);
        com.Parameters.AddWithValue("@DepID", cash.DepID);
        com.Parameters.AddWithValue("@Note", cash.Note);
        com.Parameters.AddWithValue("@DrID", cash.DrID);
        com.Parameters.AddWithValue("@Receiver", cash.Receiver);
        //com.Parameters.AddWithValue("@IsClosed", cash.IsClosed);
        com.Parameters.AddWithValue("@About", cash.About);
        com.Parameters.AddWithValue("@UserPersID", cash.UserPersID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spCash");


        return _appConvertDtToList.ConvertDataTable<Models.Cash>(dt);
    }

    public void CashPageReceiptInfoLoad(List<Models.Cash> receipts)
    {
        if (receipts == null || receipts.Count == 0) return;

        var cashIDs = receipts
            .Where(receipt => receipt.CashID > 0)
            .Select(receipt => receipt.CashID)
            .Distinct()
            .ToList();

        if (cashIDs.Count == 0) return;

        using var com = new SqlCommand();
        var parameterNames = new List<string>(cashIDs.Count);
        for (var i = 0; i < cashIDs.Count; i++)
        {
            var parameterName = $"@CashID{i}";
            parameterNames.Add(parameterName);
            com.Parameters.Add(parameterName, SqlDbType.Int).Value = cashIDs[i];
        }

        var tsql = $@"
SELECT c.CashID,
       ISNULL(c.EncID, 0) AS EncID,
       ISNULL(d.Name, N'') AS DepName
FROM dbo.Cash c
LEFT JOIN dbo.Page p ON p.PageID = c.PageID
LEFT JOIN dbo.Dep d ON d.DepID = p.DepID
WHERE c.CashID IN ({string.Join(",", parameterNames)});";

        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        var receiptInfo = dt.AsEnumerable().ToDictionary(
            row => row.Field<int>("CashID"),
            row => new
            {
                EncID = row.Field<int>("EncID"),
                DepName = row.Field<string>("DepName") ?? string.Empty
            });

        foreach (var receipt in receipts)
        {
            if (!receiptInfo.TryGetValue(receipt.CashID, out var info)) continue;
            receipt.EncID = info.EncID;
            receipt.DepName = info.DepName;
        }
    }

    public List<Models.Cash> CashListCRUDPortal(Models.Cash cash)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", cash.CRUD);
        com.Parameters.AddWithValue("@FuncType", cash.FuncType);
        com.Parameters.AddWithValue("@ModID", cash.ModID);
        com.Parameters.AddWithValue("@WEncID", cash.WEncID);
        com.Parameters.AddWithValue("@WProfileID", cash.WProfileID);
        com.Parameters.AddWithValue("@CashID", cash.CashID);
        com.Parameters.AddWithValue("@SchID", cash.SchID);
        com.Parameters.AddWithValue("@CashType", cash.CashType);
        com.Parameters.AddWithValue("@EncID", cash.EncID);
        com.Parameters.AddWithValue("@PageID", cash.PageID);
        com.Parameters.AddWithValue("@CashDate", cash.CashDate);
        com.Parameters.AddWithValue("@PayType", cash.PayType);
        com.Parameters.AddWithValue("@PayGroup", cash.PayGroup);
        com.Parameters.AddWithValue("@TransType", cash.TransType);
        com.Parameters.AddWithValue("@PayAmount", cash.PayAmount);
        com.Parameters.AddWithValue("@OGPayAmount", cash.OGPayAmount);
        com.Parameters.AddWithValue("@OGRefID", cash.OGRefID);
        com.Parameters.AddWithValue("@Bank", cash.Bank);
        com.Parameters.AddWithValue("@BankNumber", cash.BankNumber);
        com.Parameters.AddWithValue("@BankDate", cash.BankDate);
        com.Parameters.AddWithValue("@DepID", cash.DepID);
        com.Parameters.AddWithValue("@Note", cash.Note);
        com.Parameters.AddWithValue("@DrID", cash.DrID);
        com.Parameters.AddWithValue("@Receiver", cash.Receiver);
        //com.Parameters.AddWithValue("@IsClosed", cash.IsClosed);
        com.Parameters.AddWithValue("@About", cash.About);
        com.Parameters.AddWithValue("@UserPersID", cash.UserPersID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringPortal, com, "spCash");


        return _appConvertDtToList.ConvertDataTable<Models.Cash>(dt);
    }

    public List<Models.Cash> CashModelCRUD(Models.Cash cash)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", cash.CRUD);
        com.Parameters.AddWithValue("@FuncType", cash.FuncType);
        com.Parameters.AddWithValue("@ModID", cash.ModID);
        com.Parameters.AddWithValue("@CashID", cash.CashID);
        com.Parameters.AddWithValue("@CashType", cash.CashType);
        com.Parameters.AddWithValue("@UserPersID", cash.UserPersID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spCash");


        return _appConvertDtToList.ConvertDataTable<Models.Cash>(dt);
    }

    public List<Models.Cash> CashSearch(Models.Cash cash)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", cash.CRUD);
        com.Parameters.AddWithValue("@FuncType", cash.FuncType);
        com.Parameters.AddWithValue("@ModID", cash.ModID);
        com.Parameters.AddWithValue("@CashID", cash.CashID);
        com.Parameters.AddWithValue("@CashType", cash.CashType);
        com.Parameters.AddWithValue("@EncID", cash.EncID);
        com.Parameters.AddWithValue("@PageID", cash.PageID);
        com.Parameters.AddWithValue("@CashDate", cash.CashDate);
        com.Parameters.AddWithValue("@PayType", cash.PayType);
        com.Parameters.AddWithValue("@PayGroup", cash.PayGroup);
        com.Parameters.AddWithValue("@TransType", cash.TransType);
        com.Parameters.AddWithValue("@PayAmount", cash.PayAmount);
        com.Parameters.AddWithValue("@Bank", cash.Bank);
        com.Parameters.AddWithValue("@BankNumber", cash.BankNumber);
        com.Parameters.AddWithValue("@BankDate", cash.BankDate);
        com.Parameters.AddWithValue("@DepID", cash.DepID);
        com.Parameters.AddWithValue("@Note", cash.Note);
        com.Parameters.AddWithValue("@DrID", cash.DrID);
        com.Parameters.AddWithValue("@Receiver", cash.Receiver);
        com.Parameters.AddWithValue("@About", cash.About);
        com.Parameters.AddWithValue("@UserPersID", cash.UserPersID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spReceiptCashSearch");


        return _appConvertDtToList.ConvertDataTable<Models.Cash>(dt);
    }


    public List<Models.Cash> GetCashDataReport(string Date1, string Date2)
    {
        var tsql = @"
                SELECT *
                FROM [dbo].[vCashReport]
                  WHERE CashDate between @Date1 AND @Date2
                  Order by CashDate
                ";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@Date1", Date1);
        com.Parameters.AddWithValue("@Date2", Date2);

        var dalData = new DataService();
        var dt = dalData.GetDataTableByText(CSet.cnStringHIS, com, tsql);

        return _appConvertDtToList.ConvertDataTable<Models.Cash>(dt);
    }
}
public partial class Cash
{
    public void RecalculateEncBillSummary(int encID, int userPersID)
    {
        if (encID <= 0) return;
        try
        {
            // مسیر استاندارد دیتابیس/ویندوزی برای ساخت EncBill و سپس Summary.
            // فقط SP موجود اجرا می‌شود و هیچ فرمول مالی در سورس انجام نمی‌گردد.
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@EncID", encID);
            com.Parameters.AddWithValue("@PersID", userPersID);
            new DataService().GetDataTableBySP(CSet.cnStringHIS, com, "spDisEncCalcSave");
        }
        catch
        {
            // محاسبات مالی باید توسط پروسیجرهای دیتابیس انجام شود؛ خطای احتمالی در صفحه‌های تخصصی هم قابل پیگیری است.
        }
    }

    public List<Models.CashEncPatient> CashEncAllPatientList(string? date1, string? date2, string? searchText)
    {
        const string tsql = @"
SELECT
    e.EncID,
    e.PatientID,
    LTRIM(RTRIM(ISNULL(p.FirstName, N'') + N' ' + ISNULL(p.LastName, N''))) AS FullName,
    ISNULL(p.NationalCode, N'') AS NationalCode,
    ISNULL(ec.Mobile, N'') AS Mobile,
    ISNULL(e.EncType, 0) AS EncType,
    ISNULL(et.Name, N'') AS EncTypeName,
    ISNULL(e.EncStatus, 0) AS EncStatus,
    ISNULL(es.Name, N'') AS EncStatusName,
    ISNULL(e.StartDate, N'') AS StartDate,
    ISNULL(e.EndDate, N'') AS EndDate,
    ISNULL(e.DepID, 0) AS DepID,
    ISNULL(d.Name, N'') AS DepName,
    ISNULL(dr.Name, N'') AS DrName,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.TotalAmount,0) ELSE ISNULL(pg.TotalAmount,0) END AS TotalAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.PatientAmount,0) ELSE ISNULL(pg.PatientAmount,0) END AS PatientAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.PayAmount,0) ELSE ISNULL(ca.PayAmount,0) END AS PayAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.DiscountAmount,0) ELSE ISNULL(pg.DiscountAmount,0) END AS DiscountAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.CenterDiscountAmountA,0) ELSE 0 END AS CenterDiscountAmountA,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.ResultAmount,0) ELSE ISNULL(pg.ResultAmount,0) END AS ResultAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.RemainAmount,0) ELSE ISNULL(pg.RemainAmount,0) END AS RemainAmount,
    ISNULL(pg.PageCount, 0) AS PageCount,
    CAST(0 AS BIGINT) AS RefundableAmount,
    ISNULL(ca.PayAmount, 0) AS NetCashAmount,
    ISNULL(ei.DepositRequired, 0) AS DepositRequired,
    ISNULL(ei.DepositAmount, 0) AS DepositAmount,
    ISNULL(ei.DepositPaidAmount, 0) AS DepositPaidAmount,
    CASE WHEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) > 0 THEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) ELSE 0 END AS DepositRemainAmount,
    ISNULL(ei.DepositCashID, 0) AS DepositCashID,
    ISNULL(ei.FinancialConfirm, 0) AS FinancialConfirm,
    ISNULL(ei.BedID, 0) AS BedID,
    LTRIM(RTRIM(ISNULL(b.BedNo,N'') + N' ' + ISNULL(b.BedName,N''))) AS BedName,
    ISNULL(ei.WardID, 0) AS WardID,
    ISNULL(w.WardName, N'') AS WardName
FROM dbo.Enc e
INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
LEFT JOIN dbo.EncContact ec ON ec.EncID = e.EncID
LEFT JOIN dbo.Dep d ON d.DepID = e.DepID
LEFT JOIN dbo.vDr dr ON dr.DrID = e.DrID
LEFT JOIN dbo.EncInpatient ei ON ei.EncID = e.EncID
LEFT JOIN dbo.InpBed b ON b.BedID = ei.BedID
LEFT JOIN dbo.InpWard w ON w.WardID = ei.WardID
LEFT JOIN dbo.vADR et ON et.ADName = N'EncType' AND et.ID = e.EncType
LEFT JOIN dbo.vADR es ON es.ADName = N'EncStatus' AND es.ID = e.EncStatus
LEFT JOIN dbo.EncBillSummary bs ON bs.EncID = e.EncID
OUTER APPLY
(
    SELECT
        COUNT(*) AS PageCount,
        SUM(ISNULL(TotalAmount, 0)) AS TotalAmount,
        SUM(ISNULL(PatientAmount, 0)) AS PatientAmount,
        SUM(ISNULL(PayAmount, 0)) AS PayAmount,
        SUM(ISNULL(DiscountAmount, 0)) AS DiscountAmount,
        SUM(ISNULL(ResultAmount, 0)) AS ResultAmount,
        SUM(ISNULL(RemainAmount, 0)) AS RemainAmount
    FROM dbo.Page p2
    WHERE p2.EncID = e.EncID
) pg
OUTER APPLY
(
    SELECT ISNULL(SUM(ISNULL(c.PayAmount,0)),0) AS PayAmount,
           COUNT(*) AS CashCount
    FROM dbo.Cash c
    WHERE c.EncID = e.EncID
      AND c.CashType IN (2,3)
) ca
WHERE ISNULL(e.EncType, 0) IN (1, 2)
  AND
  (
       ISNULL(pg.PageCount,0) > 0
    OR ISNULL(ca.CashCount,0) > 0
    OR (ISNULL(e.IsCancel,0)=0
        AND ISNULL(e.EncStatus,0) NOT IN (4,5,27,28)
        AND ISNULL(ei.DepositRequired,0)=1
        AND ISNULL(ei.DepositAmount,0)>0
        AND ISNULL(ei.DepositPaidAmount,0) < ISNULL(ei.DepositAmount,0))
  )
  AND (@Date1 = N'' OR LEFT(ISNULL(NULLIF(e.EndDate,N''), e.StartDate), 10) >= @Date1 OR (ISNULL(ei.DepositRequired,0)=1 AND ISNULL(ei.DepositPaidAmount,0) < ISNULL(ei.DepositAmount,0)))
  AND (@Date2 = N'' OR LEFT(ISNULL(NULLIF(e.EndDate,N''), e.StartDate), 10) <= @Date2 OR (ISNULL(ei.DepositRequired,0)=1 AND ISNULL(ei.DepositPaidAmount,0) < ISNULL(ei.DepositAmount,0)))
  AND (
        @SearchText = N''
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
        OR ISNULL(ec.Mobile, N'') LIKE N'%' + @SearchText + N'%'
      )
ORDER BY ISNULL(NULLIF(e.EndDate,N''), e.StartDate) DESC, e.EncID DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@Date1", date1 ?? "");
        com.Parameters.AddWithValue("@Date2", date2 ?? "");
        com.Parameters.AddWithValue("@SearchText", searchText ?? "");
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.CashEncPatient>(dt);
    }

    public List<Models.CashEncPatient> CashEncPatientList(string? date1, string? date2, string? searchText, bool showSettled = false)
    {
        const string tsql = @"
SELECT
    e.EncID,
    e.PatientID,
    LTRIM(RTRIM(ISNULL(p.FirstName, N'') + N' ' + ISNULL(p.LastName, N''))) AS FullName,
    ISNULL(p.NationalCode, N'') AS NationalCode,
    ISNULL(ec.Mobile, N'') AS Mobile,
    ISNULL(e.EncType, 0) AS EncType,
    ISNULL(et.Name, N'') AS EncTypeName,
    ISNULL(e.EncStatus, 0) AS EncStatus,
    ISNULL(es.Name, N'') AS EncStatusName,
    ISNULL(e.StartDate, N'') AS StartDate,
    ISNULL(e.EndDate, N'') AS EndDate,
    ISNULL(e.DepID, 0) AS DepID,
    ISNULL(d.Name, N'') AS DepName,
    ISNULL(dr.Name, N'') AS DrName,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.TotalAmount,0) ELSE ISNULL(pg.TotalAmount,0) END AS TotalAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.PatientAmount,0) ELSE ISNULL(pg.PatientAmount,0) END AS PatientAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.PayAmount,0) ELSE ISNULL(ca.PayAmount,0) END AS PayAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.DiscountAmount,0) ELSE ISNULL(pg.DiscountAmount,0) END AS DiscountAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.CenterDiscountAmountA,0) ELSE 0 END AS CenterDiscountAmountA,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.ResultAmount,0) ELSE ISNULL(pg.ResultAmount,0) END AS ResultAmount,
    CASE WHEN ISNULL(bs.TotalAmount,0) > 0 OR ISNULL(bs.ResultAmount,0) > 0 THEN ISNULL(bs.RemainAmount,0) ELSE ISNULL(pg.RemainAmount,0) END AS RemainAmount,
    ISNULL(pg.PageCount, 0) AS PageCount,
    CAST(0 AS BIGINT) AS RefundableAmount,
    ISNULL(ca.PayAmount, 0) AS NetCashAmount,
    CAST(0 AS bit) AS DepositRequired,
    CAST(0 AS BIGINT) AS DepositAmount,
    CAST(0 AS BIGINT) AS DepositPaidAmount,
    CAST(0 AS BIGINT) AS DepositRemainAmount,
    CAST(0 AS INT) AS DepositCashID,
    CAST(0 AS bit) AS FinancialConfirm,
    CAST(0 AS INT) AS BedID,
    CAST(N'' AS NVARCHAR(200)) AS BedName,
    CAST(0 AS INT) AS WardID,
    CAST(N'' AS NVARCHAR(200)) AS WardName
FROM dbo.Enc e
INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
LEFT JOIN dbo.EncContact ec ON ec.EncID = e.EncID
LEFT JOIN dbo.Dep d ON d.DepID = e.DepID
LEFT JOIN dbo.vDr dr ON dr.DrID = e.DrID
LEFT JOIN dbo.vADR et ON et.ADName = N'EncType' AND et.ID = e.EncType
LEFT JOIN dbo.vADR es ON es.ADName = N'EncStatus' AND es.ID = e.EncStatus
LEFT JOIN dbo.EncBillSummary bs ON bs.EncID = e.EncID
OUTER APPLY
(
    SELECT
        COUNT(*) AS PageCount,
        SUM(ISNULL(TotalAmount, 0)) AS TotalAmount,
        SUM(ISNULL(PatientAmount, 0)) AS PatientAmount,
        SUM(ISNULL(PayAmount, 0)) AS PayAmount,
        SUM(ISNULL(DiscountAmount, 0)) AS DiscountAmount,
        SUM(ISNULL(ResultAmount, 0)) AS ResultAmount,
        SUM(ISNULL(RemainAmount, 0)) AS RemainAmount
    FROM dbo.Page p2
    WHERE p2.EncID = e.EncID
) pg
OUTER APPLY
(
    SELECT ISNULL(SUM(ISNULL(c.PayAmount,0)),0) AS PayAmount
    FROM dbo.Cash c
    WHERE c.EncID = e.EncID
      AND c.CashType IN (2,3)
) ca
WHERE ISNULL(e.IsCancel, 0) = 0
  AND ISNULL(e.EncStatus, 0) NOT IN (5, 27, 28)
  AND (@ShowSettled = 1 OR ISNULL(e.EncStatus, 0) <> 4)
  AND ISNULL(e.EncType, 0) IN (1, 2)
  AND (@ShowSettled = 1 OR ISNULL(bs.RemainAmount, ISNULL(pg.RemainAmount, 0)) > 0)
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
        com.Parameters.AddWithValue("@Date1", date1 ?? "");
        com.Parameters.AddWithValue("@Date2", date2 ?? "");
        com.Parameters.AddWithValue("@SearchText", searchText ?? "");
        com.Parameters.AddWithValue("@ShowSettled", showSettled);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.CashEncPatient>(dt);
    }

    public List<Models.CashEncPage> CashEncPageList(int encID)
    {
        const string tsql = @"
SELECT
    CAST(CASE WHEN ISNULL(p.RemainAmount,0) > 0 THEN 1 ELSE 0 END AS bit) AS Selected,
    p.PageID,
    p.PageCode,
    p.EncID,
    p.ModID,
    p.DepID,
    ISNULL(d.Name, N'') AS DepName,
    ISNULL(p.Date, N'') AS Date,
    ISNULL(p.TotalAmount, 0) AS TotalAmount,
    ISNULL(p.InsuranceAmount, 0) AS InsuranceAmount,
    ISNULL(p.InsuranceAmount2, 0) AS InsuranceAmount2,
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
ORDER BY p.Date, p.PageID";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.CashEncPage>(dt);
    }

    public List<Models.Cash> CashEncReceiptList(int encID)
    {
        if (encID <= 0) return new List<Models.Cash>();

        const string tsql = @"
SELECT
    ROW_NUMBER() OVER (ORDER BY CashID DESC) AS RecNo,
    CashID, EncID, PageID, CashDate, CashTypeName, PayGroup, PayGroupName, PayType, PayTypeName, Bank, BankName,
    PayAmount, PersName, DrID, DrName, Note, Receiver, BankNumber, BankDate, CashType, About, AboutName, ActionDate
FROM dbo.vCash
WHERE EncID = @EncID
ORDER BY CashID DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.Cash>(dt);
    }

    private static void EnsureCashEncColumns()
    {
        const string sql = @"
IF OBJECT_ID(N'dbo.Cash', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Cash', N'CashGroupID') IS NULL
    ALTER TABLE dbo.Cash ADD CashGroupID UNIQUEIDENTIFIER NULL;

IF OBJECT_ID(N'dbo.Cash', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Cash', N'PrintCount') IS NULL
    ALTER TABLE dbo.Cash ADD PrintCount INT NOT NULL CONSTRAINT DF_Cash_PrintCount_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.Cash', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Cash', N'LastPrintDate') IS NULL
    ALTER TABLE dbo.Cash ADD LastPrintDate NCHAR(16) NULL;

IF OBJECT_ID(N'dbo.Cash', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Cash', N'LastPrintUserPersID') IS NULL
    ALTER TABLE dbo.Cash ADD LastPrintUserPersID INT NOT NULL CONSTRAINT DF_Cash_LastPrintUserPersID_Auto DEFAULT(0);

IF OBJECT_ID(N'dbo.Cash', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Cash', N'CashGroupID') IS NOT NULL
    UPDATE dbo.Cash SET CashGroupID = NEWID() WHERE CashGroupID IS NULL;";

        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, new SqlCommand(), sql);
    }

    private static void SetCashGroupID(int cashID, Guid cashGroupID)
    {
        if (cashID <= 0 || cashGroupID == Guid.Empty) return;
        EnsureCashEncColumns();
        const string sql = @"UPDATE dbo.Cash SET CashGroupID = @CashGroupID WHERE CashID = @CashID";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CashID", cashID);
        com.Parameters.AddWithValue("@CashGroupID", cashGroupID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, sql);
    }

    private static void RecalculatePageAfterCashPayment(int pageID)
    {
        if (pageID <= 0) return;

        const string tsql = @"EXEC dbo.spPageAmountSave @PageID = @PageID, @IsCash = 1;";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@PageID", pageID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

    public List<Models.CashEncPatient> CashEncDepositRequestList(string? date1, string? date2, string? searchText, bool showPaid = false)
    {
        const string tsql = @"
SELECT
    e.EncID,
    e.PatientID,
    LTRIM(RTRIM(ISNULL(p.FirstName, N'') + N' ' + ISNULL(p.LastName, N''))) AS FullName,
    ISNULL(p.NationalCode, N'') AS NationalCode,
    ISNULL(ec.Mobile, N'') AS Mobile,
    ISNULL(e.EncType, 0) AS EncType,
    ISNULL(et.Name, N'') AS EncTypeName,
    ISNULL(e.EncStatus, 0) AS EncStatus,
    ISNULL(es.Name, N'') AS EncStatusName,
    ISNULL(e.StartDate, N'') AS StartDate,
    ISNULL(e.EndDate, N'') AS EndDate,
    ISNULL(e.DepID, 0) AS DepID,
    ISNULL(d.Name, N'') AS DepName,
    ISNULL(dr.Name, N'') AS DrName,
    CAST(0 AS BIGINT) AS TotalAmount,
    CAST(0 AS BIGINT) AS PatientAmount,
    ISNULL(ei.DepositPaidAmount, 0) AS PayAmount,
    CAST(0 AS BIGINT) AS DiscountAmount,
    ISNULL(ei.DepositAmount, 0) AS ResultAmount,
    CASE WHEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) > 0 THEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) ELSE 0 END AS RemainAmount,
    CAST(0 AS INT) AS PageCount,
    ISNULL(ei.DepositRequired, 0) AS DepositRequired,
    ISNULL(ei.DepositAmount, 0) AS DepositAmount,
    ISNULL(ei.DepositPaidAmount, 0) AS DepositPaidAmount,
    CASE WHEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) > 0 THEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) ELSE 0 END AS DepositRemainAmount,
    ISNULL(ei.DepositCashID, 0) AS DepositCashID,
    ISNULL(ei.FinancialConfirm, 0) AS FinancialConfirm,
    ISNULL(ei.BedID, 0) AS BedID,
    LTRIM(RTRIM(ISNULL(b.BedNo,N'') + N' ' + ISNULL(b.BedName,N''))) AS BedName,
    ISNULL(ei.WardID, 0) AS WardID,
    ISNULL(w.WardName, N'') AS WardName
FROM dbo.EncInpatient ei
INNER JOIN dbo.Enc e ON e.EncID = ei.EncID
INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
LEFT JOIN dbo.EncContact ec ON ec.EncID = e.EncID
LEFT JOIN dbo.Dep d ON d.DepID = e.DepID
LEFT JOIN dbo.vDr dr ON dr.DrID = e.DrID
LEFT JOIN dbo.InpBed b ON b.BedID = ei.BedID
LEFT JOIN dbo.InpWard w ON w.WardID = ei.WardID
LEFT JOIN dbo.vADR et ON et.ADName = N'EncType' AND et.ID = e.EncType
LEFT JOIN dbo.vADR es ON es.ADName = N'EncStatus' AND es.ID = e.EncStatus
WHERE ISNULL(e.IsCancel, 0) = 0
  AND ISNULL(e.EncStatus, 0) NOT IN (4, 5, 27, 28)
  AND ISNULL(e.EncType, 0) IN (1, 2)
  AND ISNULL(ei.DepositRequired, 0) = 1
  AND ISNULL(ei.DepositAmount, 0) > 0
  AND (@ShowPaid = 1 OR ISNULL(ei.DepositPaidAmount, 0) < ISNULL(ei.DepositAmount, 0))
  AND (@ShowPaid = 0 OR @Date1 = N'' OR LEFT(ISNULL(NULLIF(ei.BedReservationDate, N''), e.StartDate), 10) >= @Date1)
  AND (@ShowPaid = 0 OR @Date2 = N'' OR LEFT(ISNULL(NULLIF(ei.BedReservationDate, N''), e.StartDate), 10) <= @Date2)
  AND (
        @SearchText = N''
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
        OR ISNULL(ec.Mobile, N'') LIKE N'%' + @SearchText + N'%'
      )
ORDER BY ISNULL(ei.BedReservationDate, e.StartDate) DESC, e.EncID DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@Date1", date1 ?? "");
        com.Parameters.AddWithValue("@Date2", date2 ?? "");
        com.Parameters.AddWithValue("@SearchText", searchText ?? "");
        com.Parameters.AddWithValue("@ShowPaid", showPaid);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.CashEncPatient>(dt);
    }

    public string CashEncDepositSave(int encID, Models.Cash cash, int userPersID)
    {
        EnsureCashEncColumns();
        if (encID <= 0) return "کد پذیرش نامعتبر است.";
        if (cash == null) return "اطلاعات پرداخت ودیعه نامعتبر است.";
        if (cash.PayAmount <= 0) return "مبلغ ودیعه باید بزرگتر از صفر باشد.";
        if (cash.PayType <= 0 || cash.PayGroup <= 0 || (cash.Bank ?? 0) <= 0)
            return "گروه، نحوه پرداخت و بانک الزامی است.";

        var requests = CashEncDepositRequestList(null, null, encID.ToString(), true).Where(x => x.EncID == encID).ToList();
        var req = requests.FirstOrDefault();
        if (req == null || !req.DepositRequired || req.DepositAmount <= 0)
            return "درخواست ودیعه فعالی برای این پذیرش پیدا نشد.";
        if (req.DepositRemainAmount <= 0)
            return "ودیعه این پذیرش قبلاً کامل پرداخت شده است.";
        if (cash.PayAmount > req.DepositRemainAmount)
            return $"مبلغ پرداخت از مانده ودیعه بیشتر است. مانده ودیعه: {req.DepositRemainAmount:N0}";

        var row = new Models.Cash
        {
            CRUD = 0,
            CashType = 2,
            EncID = encID,
            PageID = 0,
            CashDate = cash.CashDate,
            PayType = cash.PayType,
            PayGroup = cash.PayGroup,
            TransType = 1,
            PayAmount = cash.PayAmount,
            Bank = cash.Bank,
            BankNumber = cash.BankNumber,
            BankDate = cash.BankDate,
            ModID = 2,
            DepID = req.DepID > 0 ? req.DepID : 7,
            Note = string.IsNullOrWhiteSpace(cash.Note) ? "دریافت ودیعه بستری/DayCare" : cash.Note,
            DrID = 0,
            Receiver = cash.Receiver,
            About = cash.About ?? 0,
            UserPersID = userPersID
        };

        var savedCash = CashCRUD(row);
        if (savedCash == null || savedCash.CashID <= 0)
            return "خطا در ثبت قبض ودیعه؛ شماره قبض از صندوق برنگشت.";

        SetCashGroupID(savedCash.CashID, Guid.NewGuid());
        var result = new EncInpatient().RegisterDepositPayment(encID, cash.PayAmount, savedCash.CashID, userPersID);
        return string.IsNullOrWhiteSpace(result) ? "ودیعه بیمار با موفقیت در صندوق ثبت شد." : result;
    }

    public List<Models.CashEncPatient> CashEncRefundPatientList(string? date1, string? date2, string? searchText, bool showAll = false)
    {
        const string tsql = @"
SELECT *
FROM
(
    SELECT
        e.EncID,
        e.PatientID,
        LTRIM(RTRIM(ISNULL(p.FirstName, N'') + N' ' + ISNULL(p.LastName, N''))) AS FullName,
        ISNULL(p.NationalCode, N'') AS NationalCode,
        ISNULL(ec.Mobile, N'') AS Mobile,
        ISNULL(e.EncType, 0) AS EncType,
        ISNULL(et.Name, N'') AS EncTypeName,
        ISNULL(e.EncStatus, 0) AS EncStatus,
        ISNULL(es.Name, N'') AS EncStatusName,
        ISNULL(e.StartDate, N'') AS StartDate,
        ISNULL(e.EndDate, N'') AS EndDate,
        ISNULL(e.DepID, 0) AS DepID,
        ISNULL(d.Name, N'') AS DepName,
        ISNULL(dr.Name, N'') AS DrName,
        ISNULL(pg.TotalAmount, 0) AS TotalAmount,
        ISNULL(pg.PatientAmount, 0) AS PatientAmount,
        ISNULL(ca.NetCashAmount, 0) AS PayAmount,
        ISNULL(pg.DiscountAmount, 0) AS DiscountAmount,
        CASE WHEN ISNULL(e.IsCancel,0)=1 OR ISNULL(e.EncStatus,0)=5 THEN 0 ELSE ISNULL(pg.ResultAmount, 0) END AS ResultAmount,
        CAST(0 AS BIGINT) AS RemainAmount,
        ISNULL(pg.PageCount, 0) AS PageCount,
        CASE
            WHEN ISNULL(ca.NetCashAmount,0) - CASE WHEN ISNULL(e.IsCancel,0)=1 OR ISNULL(e.EncStatus,0)=5 THEN 0 ELSE ISNULL(pg.ResultAmount,0) END > 0
            THEN ISNULL(ca.NetCashAmount,0) - CASE WHEN ISNULL(e.IsCancel,0)=1 OR ISNULL(e.EncStatus,0)=5 THEN 0 ELSE ISNULL(pg.ResultAmount,0) END
            ELSE 0
        END AS RefundableAmount,
        ISNULL(ca.NetCashAmount, 0) AS NetCashAmount,
        ISNULL(ei.DepositRequired, 0) AS DepositRequired,
        ISNULL(ei.DepositAmount, 0) AS DepositAmount,
        ISNULL(ei.DepositPaidAmount, 0) AS DepositPaidAmount,
        CASE WHEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) > 0 THEN ISNULL(ei.DepositAmount,0) - ISNULL(ei.DepositPaidAmount,0) ELSE 0 END AS DepositRemainAmount,
        ISNULL(ei.DepositCashID, 0) AS DepositCashID,
        ISNULL(ei.FinancialConfirm, 0) AS FinancialConfirm,
        ISNULL(ei.BedID, 0) AS BedID,
        LTRIM(RTRIM(ISNULL(b.BedNo,N'') + N' ' + ISNULL(b.BedName,N''))) AS BedName,
        ISNULL(ei.WardID, 0) AS WardID,
        ISNULL(w.WardName, N'') AS WardName
    FROM dbo.Enc e
    INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
    LEFT JOIN dbo.EncContact ec ON ec.EncID = e.EncID
    LEFT JOIN dbo.Dep d ON d.DepID = e.DepID
    LEFT JOIN dbo.vDr dr ON dr.DrID = e.DrID
    LEFT JOIN dbo.EncInpatient ei ON ei.EncID = e.EncID
    LEFT JOIN dbo.InpBed b ON b.BedID = ei.BedID
    LEFT JOIN dbo.InpWard w ON w.WardID = ei.WardID
    LEFT JOIN dbo.vADR et ON et.ADName = N'EncType' AND et.ID = e.EncType
    LEFT JOIN dbo.vADR es ON es.ADName = N'EncStatus' AND es.ID = e.EncStatus
    OUTER APPLY
    (
        SELECT COUNT(*) AS PageCount,
               SUM(ISNULL(TotalAmount, 0)) AS TotalAmount,
               SUM(ISNULL(PatientAmount, 0)) AS PatientAmount,
               SUM(ISNULL(DiscountAmount, 0)) AS DiscountAmount,
               SUM(ISNULL(ResultAmount, 0)) AS ResultAmount
        FROM dbo.Page p2
        WHERE p2.EncID = e.EncID
    ) pg
    OUTER APPLY
    (
        SELECT SUM(ISNULL(PayAmount, 0)) AS NetCashAmount
        FROM dbo.Cash c
        WHERE c.EncID = e.EncID
    ) ca
    WHERE ISNULL(e.EncType, 0) IN (1, 2)
      AND ISNULL(ca.NetCashAmount, 0) > 0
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
) x
WHERE @ShowAll = 1 OR x.RefundableAmount > 0
ORDER BY x.RefundableAmount DESC, x.EncID DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@Date1", date1 ?? "");
        com.Parameters.AddWithValue("@Date2", date2 ?? "");
        com.Parameters.AddWithValue("@SearchText", searchText ?? "");
        com.Parameters.AddWithValue("@ShowAll", showAll);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.CashEncPatient>(dt);
    }

    public string CashEncRefundSave(int encID, Models.Cash cash, int userPersID)
    {
        EnsureCashEncColumns();
        if (encID <= 0) return "کد پذیرش نامعتبر است.";
        if (cash == null) return "اطلاعات استرداد نامعتبر است.";
        if (cash.PayAmount <= 0) return "مبلغ استرداد باید بزرگتر از صفر باشد.";
        if (cash.PayType <= 0 || cash.PayGroup <= 0 || (cash.Bank ?? 0) <= 0)
            return "گروه، نحوه پرداخت و بانک/صندوق الزامی است.";
        if (string.IsNullOrWhiteSpace(cash.Note)) return "ثبت علت/توضیحات استرداد الزامی است.";

        var patient = CashEncRefundPatientList(null, null, encID.ToString(), true).FirstOrDefault(x => x.EncID == encID);
        if (patient == null || patient.RefundableAmount <= 0) return "مبلغ قابل استرداد برای این پذیرش وجود ندارد.";
        if (cash.PayAmount > patient.RefundableAmount) return $"مبلغ استرداد از سقف مجاز بیشتر است. قابل استرداد: {patient.RefundableAmount:N0}";

        var remain = cash.PayAmount;
        var created = 0;
        var groupID = Guid.NewGuid();

        const string bucketSql = @"
SELECT c.CashType, c.PageID, MAX(ISNULL(c.DepID,0)) AS DepID, SUM(ISNULL(c.PayAmount,0)) AS NetAmount,
       MAX(ISNULL(p.ResultAmount,0)) AS PageResultAmount
FROM dbo.Cash c
LEFT JOIN dbo.Page p ON p.PageID = c.PageID
WHERE c.EncID = @EncID
GROUP BY c.CashType, c.PageID
HAVING SUM(ISNULL(c.PayAmount,0)) > 0
ORDER BY CASE WHEN c.CashType = 2 OR ISNULL(c.PageID,0)=0 THEN 0 ELSE 1 END, c.PageID";
        var bucketCom = new SqlCommand();
        bucketCom.Parameters.AddWithValue("@EncID", encID);
        var buckets = new DataService().GetDataTableByText(CSet.cnStringHIS, bucketCom, bucketSql);

        foreach (System.Data.DataRow b in buckets.Rows)
        {
            if (remain <= 0) break;
            var cashType = Convert.ToInt32(b["CashType"]);
            var pageID = Convert.ToInt32(b["PageID"]);
            var depID = Convert.ToInt32(b["DepID"]);
            var netAmount = Convert.ToInt64(b["NetAmount"]);
            var pageResult = Convert.ToInt64(b["PageResultAmount"]);
            var available = cashType == 2 || pageID == 0 || patient.EncStatus == 5
                ? netAmount
                : Math.Max(0, netAmount - pageResult);
            if (available <= 0) continue;

            var refundPart = Math.Min(available, remain);
            var row = new Models.Cash
            {
                CRUD = 0,
                CashType = cashType == 2 || pageID == 0 ? 2 : 3,
                EncID = encID,
                PageID = pageID,
                CashDate = cash.CashDate,
                PayType = cash.PayType,
                PayGroup = cash.PayGroup,
                TransType = 2,
                PayAmount = -1 * refundPart,
                Bank = cash.Bank,
                BankNumber = cash.BankNumber,
                BankDate = cash.BankDate,
                ModID = 2,
                DepID = depID > 0 ? depID : patient.DepID,
                Note = "استرداد/عودت وجه - " + cash.Note,
                DrID = 0,
                Receiver = cash.Receiver,
                About = cash.About ?? 0,
                UserPersID = userPersID
            };

            var saved = CashCRUD(row);
            if (saved != null && saved.CashID > 0)
            {
                SetCashGroupID(saved.CashID, groupID);
                if (pageID > 0) RecalculatePageAfterCashPayment(pageID);
                created++;
                remain -= refundPart;
            }
        }

        if (remain > 0) return $"همه مبلغ استرداد ثبت نشد. مبلغ باقی‌مانده: {remain:N0}";

        try
        {
            const string depSql = @"
IF OBJECT_ID(N'dbo.EncInpatient', N'U') IS NOT NULL
BEGIN
    DECLARE @NetDeposit BIGINT = 0;
    SELECT @NetDeposit = ISNULL(SUM(ISNULL(PayAmount,0)),0)
    FROM dbo.Cash
    WHERE EncID = @EncID AND CashType = 2;

    UPDATE dbo.EncInpatient
       SET DepositPaidAmount = CASE WHEN @NetDeposit > 0 THEN @NetDeposit ELSE 0 END,
           FinancialConfirm = CASE WHEN @NetDeposit >= ISNULL(DepositAmount,0) AND ISNULL(DepositAmount,0)>0 THEN 1 ELSE 0 END,
           FinancialConfirmDate = CASE WHEN @NetDeposit >= ISNULL(DepositAmount,0) AND ISNULL(DepositAmount,0)>0 THEN FinancialConfirmDate ELSE NULL END,
           FinancialConfirmUserPersID = CASE WHEN @NetDeposit >= ISNULL(DepositAmount,0) AND ISNULL(DepositAmount,0)>0 THEN FinancialConfirmUserPersID ELSE 0 END
     WHERE EncID = @EncID;
END";
            var depCom = new SqlCommand();
            depCom.Parameters.AddWithValue("@EncID", encID);
            new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, depCom, depSql);
        }
        catch { }

        try
        {
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@EncID", encID);
            com.Parameters.AddWithValue("@SDrAcceptAmount", 0);
            com.Parameters.AddWithValue("@PersID", userPersID);
            new DataService().GetDataTableBySP(CSet.cnStringHIS, com, "spEncBillSummarySave");
        }
        catch { }

        return created > 0 ? "استرداد/عودت وجه با موفقیت ثبت شد." : "قبض استرداد ثبت نشد.";
    }

    public List<Models.CashEncReceiptGroup> CashEncReceiptGroupList(int encID)
    {
        if (encID <= 0) return new List<Models.CashEncReceiptGroup>();
        EnsureCashEncColumns();

        const string tsql = @"
SELECT
    ISNULL(c.CashGroupID, CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER)) AS CashGroupID,
    MIN(c.CashID) AS CashID,
    MAX(c.EncID) AS EncID,
    MIN(c.PageID) AS PageID,
    STRING_AGG(CONVERT(NVARCHAR(MAX), CASE WHEN ISNULL(c.PageID,0) = 0 OR ISNULL(c.CashType,0) = 2 THEN N'ودیعه' ELSE CONVERT(NVARCHAR(30), ISNULL(p.PageCode, c.PageID)) END), N'، ') AS PageCodes,
    COUNT(DISTINCT CASE WHEN ISNULL(c.PageID,0) > 0 THEN c.PageID END) AS PageCount,
    MAX(ISNULL(c.CashDate, N'')) AS CashDate,
    MAX(ISNULL(ct.Name, N'')) AS CashTypeName,
    MAX(ISNULL(c.PayGroup, 0)) AS PayGroup,
    MAX(ISNULL(pg.Name, N'')) AS PayGroupName,
    MAX(ISNULL(c.PayType, 0)) AS PayType,
    MAX(ISNULL(pt.Name, N'')) AS PayTypeName,
    MAX(ISNULL(c.Bank, 0)) AS Bank,
    MAX(ISNULL(bk.Name, N'')) AS BankName,
    SUM(ISNULL(c.PayAmount, 0)) AS PayAmount,
    MAX(ISNULL(per.Name, N'')) AS PersName,
    MAX(ISNULL(c.Note, N'')) AS Note,
    MAX(ISNULL(c.PrintCount, 0)) AS PrintCount,
    MAX(ISNULL(c.LastPrintDate, N'')) AS LastPrintDate,
    MAX(ISNULL(c.LastPrintUserPersID, 0)) AS LastPrintUserPersID
FROM dbo.Cash c
LEFT JOIN dbo.Page p ON p.PageID = c.PageID
LEFT JOIN dbo.vADR ct ON ct.ADName = N'CashType' AND ct.ID = c.CashType
LEFT JOIN dbo.vADR pg ON pg.ADName = N'PayGroup' AND pg.ID = c.PayGroup
LEFT JOIN dbo.vADR pt ON pt.ADName = N'PayType' AND pt.ID = c.PayType
LEFT JOIN dbo.vADR bk ON bk.ADName = N'Bank' AND bk.ID = c.Bank
LEFT JOIN dbo.vPersonnel per ON per.PersID = c.UserPersID
WHERE c.EncID = @EncID
GROUP BY ISNULL(c.CashGroupID, CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER))
ORDER BY MIN(c.CashID) DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.CashEncReceiptGroup>(dt);
    }

    public string CashEncReceiptGroupUpdate(Models.CashEncReceiptGroup receipt, int userPersID, bool isAdmin)
    {
        if (!isAdmin) return "ویرایش قبض‌های صندوق بستری/DayCare فقط برای Admin مجاز است.";
        if (receipt == null || receipt.CashGroupID == Guid.Empty) return "شناسه قبض نامعتبر است.";
        if (receipt.PayGroup <= 0 || receipt.PayType <= 0 || receipt.Bank <= 0) return "گروه، نحوه پرداخت و بانک الزامی است.";
        if (receipt.PayAmount == 0) return "مبلغ قبض معتبر نیست.";

        EnsureCashEncColumns();

        const string infoSql = @"
SELECT COUNT(*) AS CashCount,
       COUNT(DISTINCT PageID) AS PageCount,
       MIN(CashID) AS CashID,
       MIN(EncID) AS EncID,
       MIN(PageID) AS PageID,
       SUM(ISNULL(PayAmount,0)) AS OldAmount
FROM dbo.Cash
WHERE CashGroupID = @CashGroupID";
        var infoCom = new SqlCommand();
        infoCom.Parameters.AddWithValue("@CashGroupID", receipt.CashGroupID);
        var info = new DataService().GetDataTableByText(CSet.cnStringHIS, infoCom, infoSql);
        if (info.Rows.Count == 0 || Convert.ToInt32(info.Rows[0]["CashCount"]) == 0) return "قبض مورد نظر پیدا نشد.";

        var cashCount = Convert.ToInt32(info.Rows[0]["CashCount"]);
        var encID = Convert.ToInt32(info.Rows[0]["EncID"]);
        var pageID = Convert.ToInt32(info.Rows[0]["PageID"]);
        var oldAmount = Convert.ToInt64(info.Rows[0]["OldAmount"]);
        var amountChanged = oldAmount != receipt.PayAmount;
        if (amountChanged && cashCount > 1)
            return "ویرایش مبلغ قبض‌های تجمیعی/چندردیفه مجاز نیست؛ برای اصلاح مبلغ از ثبت اصلاحی/استرداد استفاده کنید.";

        const string sql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();

UPDATE dbo.Cash
   SET CashDate = CASE WHEN @CashDate IS NULL OR LTRIM(RTRIM(@CashDate)) = N'' THEN CashDate ELSE @CashDate END,
       PayGroup = @PayGroup,
       PayType = @PayType,
       Bank = @Bank,
       Note = @Note,
       UserPersID = CASE WHEN @UserPersID > 0 THEN @UserPersID ELSE UserPersID END,
       ActionDate = @Now
 WHERE CashGroupID = @CashGroupID;

IF @AmountChanged = 1
BEGIN
    UPDATE dbo.Cash
       SET PayAmount = @PayAmount,
           ActionDate = @Now,
           UserPersID = CASE WHEN @UserPersID > 0 THEN @UserPersID ELSE UserPersID END
     WHERE CashGroupID = @CashGroupID;
END";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CashGroupID", receipt.CashGroupID);
        com.Parameters.AddWithValue("@CashDate", (object?)receipt.CashDate ?? DBNull.Value);
        com.Parameters.AddWithValue("@PayGroup", receipt.PayGroup);
        com.Parameters.AddWithValue("@PayType", receipt.PayType);
        com.Parameters.AddWithValue("@Bank", receipt.Bank);
        com.Parameters.AddWithValue("@Note", (object?)receipt.Note ?? DBNull.Value);
        com.Parameters.AddWithValue("@PayAmount", receipt.PayAmount);
        com.Parameters.AddWithValue("@AmountChanged", amountChanged);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, sql);

        if (pageID > 0) RecalculatePageAfterCashPayment(pageID);

        try
        {
            const string depSql = @"
IF OBJECT_ID(N'dbo.EncInpatient', N'U') IS NOT NULL
BEGIN
    DECLARE @NetDeposit BIGINT = 0;
    SELECT @NetDeposit = ISNULL(SUM(ISNULL(PayAmount,0)),0)
    FROM dbo.Cash
    WHERE EncID = @EncID AND CashType = 2;

    UPDATE dbo.EncInpatient
       SET DepositPaidAmount = CASE WHEN @NetDeposit > 0 THEN @NetDeposit ELSE 0 END,
           FinancialConfirm = CASE WHEN @NetDeposit >= ISNULL(DepositAmount,0) AND ISNULL(DepositAmount,0)>0 THEN 1 ELSE 0 END,
           FinancialConfirmDate = CASE WHEN @NetDeposit >= ISNULL(DepositAmount,0) AND ISNULL(DepositAmount,0)>0 THEN ISNULL(FinancialConfirmDate, dbo.SCurdatetime()) ELSE NULL END,
           FinancialConfirmUserPersID = CASE WHEN @NetDeposit >= ISNULL(DepositAmount,0) AND ISNULL(DepositAmount,0)>0 THEN @UserPersID ELSE 0 END
     WHERE EncID = @EncID;
END";
            var depCom = new SqlCommand();
            depCom.Parameters.AddWithValue("@EncID", encID);
            depCom.Parameters.AddWithValue("@UserPersID", userPersID);
            new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, depCom, depSql);
        }
        catch { }

        try
        {
            var sumCom = new SqlCommand();
            sumCom.Parameters.AddWithValue("@EncID", encID);
            sumCom.Parameters.AddWithValue("@SDrAcceptAmount", 0);
            sumCom.Parameters.AddWithValue("@PersID", userPersID);
            new DataService().GetDataTableBySP(CSet.cnStringHIS, sumCom, "spEncBillSummarySave");
        }
        catch { }

        return "اطلاعات قبض با موفقیت ویرایش شد.";
    }

    public string CashEncRegisterPrint(Guid cashGroupID, int userPersID, bool isAdmin)
    {
        if (cashGroupID == Guid.Empty) return "شناسه قبض نامعتبر است.";
        EnsureCashEncColumns();

        const string checkSql = @"SELECT ISNULL(MAX(PrintCount),0) AS PrintCount FROM dbo.Cash WHERE CashGroupID = @CashGroupID";
        var checkCom = new SqlCommand();
        checkCom.Parameters.AddWithValue("@CashGroupID", cashGroupID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, checkCom, checkSql);
        var printCount = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["PrintCount"]) : 0;
        if (printCount > 0 && !isAdmin)
            return "این قبض قبلاً چاپ شده است؛ چاپ مجدد فقط برای Admin مجاز است.";

        const string sql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
UPDATE dbo.Cash
   SET PrintCount = ISNULL(PrintCount,0) + 1,
       LastPrintDate = @Now,
       LastPrintUserPersID = @UserPersID
 WHERE CashGroupID = @CashGroupID";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CashGroupID", cashGroupID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, sql);
        return "";
    }

    public string CashEncPaymentSave(int encID, IEnumerable<int> pageIDs, Models.Cash cash, int userPersID)
    {
        EnsureCashEncColumns();
        if (encID <= 0) return "کد پذیرش نامعتبر است.";
        if (cash == null) return "اطلاعات پرداخت نامعتبر است.";
        if (cash.PayAmount <= 0) return "مبلغ پرداخت باید بزرگتر از صفر باشد.";
        if (cash.PayType <= 0 || cash.PayGroup <= 0 || (cash.Bank ?? 0) <= 0)
            return "گروه، نحوه پرداخت و بانک الزامی است.";

        var selectedIDs = pageIDs?.Distinct().ToHashSet() ?? new HashSet<int>();
        var pages = CashEncPageList(encID)
            .Where(p => p.RemainAmount > 0 && (selectedIDs.Count == 0 || selectedIDs.Contains(p.PageID)))
            .OrderBy(p => p.Date)
            .ThenBy(p => p.PageID)
            .ToList();

        if (pages.Count == 0) return "برگه مانده‌دار برای ثبت پرداخت انتخاب نشده است.";

        var selectedRemain = pages.Sum(p => p.RemainAmount);
        if (selectedRemain <= 0)
            return "مانده قابل دریافت برای برگه‌های انتخاب‌شده صفر است.";
        if (cash.PayAmount > selectedRemain)
            return $"مبلغ پرداخت از مانده برگه‌های انتخاب‌شده بیشتر است. مانده قابل دریافت: {selectedRemain:N0}";

        var allRemainPageIDs = CashEncPageList(encID).Where(p => p.RemainAmount > 0).Select(p => p.PageID).ToHashSet();
        var isAllRemainPagesSelected = allRemainPageIDs.Count > 0 && pages.Select(p => p.PageID).ToHashSet().SetEquals(allRemainPageIDs);
        var groupIDForAll = isAllRemainPagesSelected ? Guid.NewGuid() : Guid.Empty;

        var remainToDistribute = cash.PayAmount;
        foreach (var page in pages)
        {
            if (remainToDistribute <= 0) break;
            var pay = Math.Min(page.RemainAmount, remainToDistribute);
            var row = new Models.Cash
            {
                CRUD = 0,
                CashType = 3, // ترخیص/بستری
                EncID = encID,
                PageID = page.PageID,
                CashDate = cash.CashDate,
                PayType = cash.PayType,
                PayGroup = cash.PayGroup,
                TransType = 1,
                PayAmount = pay,
                Bank = cash.Bank,
                BankNumber = cash.BankNumber,
                BankDate = cash.BankDate,
                ModID = 2,
                DepID = page.DepID,
                Note = cash.Note,
                DrID = 0,
                Receiver = cash.Receiver,
                About = cash.About ?? 0,
                UserPersID = userPersID
            };

            var savedCash = CashCRUD(row);
            if (savedCash == null || savedCash.CashID <= 0)
                return "خطا در ثبت پرداخت صندوق؛ شماره قبض از صندوق برنگشت و چاپ قبض انجام نشد.";

            var cashGroupID = isAllRemainPagesSelected ? groupIDForAll : Guid.NewGuid();
            SetCashGroupID(savedCash.CashID, cashGroupID);
            RecalculatePageAfterCashPayment(page.PageID);
            remainToDistribute -= pay;
        }

        try
        {
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@EncID", encID);
            com.Parameters.AddWithValue("@SDrAcceptAmount", 0);
            com.Parameters.AddWithValue("@PersID", userPersID);
            new DataService().GetDataTableBySP(CSet.cnStringHIS, com, "spEncBillSummarySave");
        }
        catch
        {
            // محاسبه خلاصه ترخیص در صفحه ترخیص نیز قابل تکرار است.
        }

        return "پرداخت صندوق بستری با موفقیت ثبت شد.";
    }
}
