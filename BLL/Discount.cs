using APP;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL;

public class Discount
{
    private readonly ConvertDtToList _appConvertDtToList = new();
    private ConvertDRowToModel _appConvertDRowToModel = new();

    public List<Models.Discount> DiscountCRUD(Models.Discount discount)
    {
        var com = new SqlCommand();

        com.Parameters.AddWithValue("@CRUD", discount.CRUD);
        com.Parameters.AddWithValue("@ModID", discount.ModID);
        com.Parameters.AddWithValue("@DiscountID", discount.DiscountID);
        com.Parameters.AddWithValue("@EncID", discount.EncID);
        com.Parameters.AddWithValue("@PageID", discount.PageID);
        com.Parameters.AddWithValue("@IsDisable", discount.IsDisable);
        com.Parameters.AddWithValue("@DiscountEncType", discount.DiscountEncType);
        com.Parameters.AddWithValue("@DiscountReferType", discount.DiscountReferType);
        com.Parameters.AddWithValue("@DiscountActionTaken", discount.DiscountActionTaken);
        com.Parameters.AddWithValue("@DiscountType", discount.DiscountType);
        com.Parameters.AddWithValue("@DepID", discount.DepID);
        com.Parameters.AddWithValue("@Date", discount.Date);
        com.Parameters.AddWithValue("@DiscountAmount", discount.DiscountAmount);
        com.Parameters.AddWithValue("@Note", discount.Note);
        com.Parameters.AddWithValue("@UserPersID", discount.UserPersID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spDiscount");
        return _appConvertDtToList.ConvertDataTable<Models.Discount>(dt);
    }

    public void DiscountPageRowUpdate(Models.Discount discount, int userPersID)
    {
        if (discount == null || discount.DiscountID <= 0) return;

        const string tsql = @"
            DECLARE @Now NCHAR(16);
            DECLARE @PageID INT;
            DECLARE @EncID INT;
            DECLARE @TotalDiscountAmount BIGINT = 0;

            SELECT @Now = SamanERP.dbo.SCurdatetime();

            UPDATE dbo.Discount
               SET IsDisable = @IsDisable,
                   DiscountReferType = @DiscountReferType,
                   DiscountActionTaken = @DiscountActionTaken,
                   DiscountType = @DiscountType,
                   [Date] = CASE WHEN @Date IS NULL OR LTRIM(RTRIM(@Date)) = N'' THEN [Date] ELSE @Date END,
                   DiscountAmount = @DiscountAmount,
                   Note = @Note,
                   UserPersID = CASE WHEN @UserPersID > 0 THEN @UserPersID ELSE UserPersID END,
                   ActionDate = @Now
             WHERE DiscountID = @DiscountID;

            SELECT @PageID = PageID,
                   @EncID = EncID
              FROM dbo.Discount
             WHERE DiscountID = @DiscountID;

            IF ISNULL(@PageID, 0) > 0
            BEGIN
                SELECT @TotalDiscountAmount = ISNULL(SUM(DiscountAmount), 0)
                  FROM dbo.Discount
                 WHERE IsDisable = 0
                   AND PageID = @PageID;

                UPDATE dbo.Page
                   SET DiscountAmount = @TotalDiscountAmount,
                       IsReadOnly = 1
                 WHERE PageID = @PageID;

                EXEC dbo.spPageAmountSave @PageID = @PageID;
                EXEC dbo.spServiceRegCalcDiscountPrice @PageID = @PageID;

                IF ISNULL(@EncID, 0) > 0
                BEGIN
                    BEGIN TRY
                        EXEC dbo.spEncBillSummarySave @EncID = @EncID, @SDrAcceptAmount = 0, @PersID = @UserPersID;
                    END TRY
                    BEGIN CATCH
                        SELECT 1;
                    END CATCH
                END
            END";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@DiscountID", discount.DiscountID);
        com.Parameters.AddWithValue("@IsDisable", discount.IsDisable);
        com.Parameters.AddWithValue("@DiscountReferType", discount.DiscountReferType);
        com.Parameters.AddWithValue("@DiscountActionTaken", discount.DiscountActionTaken);
        com.Parameters.AddWithValue("@DiscountType", discount.DiscountType);
        com.Parameters.AddWithValue("@Date", (object?)discount.Date ?? DBNull.Value);
        com.Parameters.AddWithValue("@DiscountAmount", discount.DiscountAmount);
        com.Parameters.AddWithValue("@Note", (object?)discount.Note ?? DBNull.Value);
        com.Parameters.AddWithValue("@UserPersID", userPersID);

        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

    public List<Models.CashEncPatient> InpatientDiscountPatientList(string? date1, string? date2, string? searchText, int encTypeFilter = -1)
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
    ISNULL(pg.TotalAmount, 0) AS TotalAmount,
    ISNULL(pg.PatientAmount, 0) AS PatientAmount,
    ISNULL(pg.PayAmount, 0) AS PayAmount,
    ISNULL(pg.DiscountAmount, 0) AS DiscountAmount,
    ISNULL(pg.ResultAmount, 0) AS ResultAmount,
    ISNULL(pg.RemainAmount, 0) AS RemainAmount,
    ISNULL(pg.PageCount, 0) AS PageCount
FROM dbo.Enc e
INNER JOIN dbo.Patient p ON p.PatientID = e.PatientID
LEFT JOIN dbo.EncContact ec ON ec.EncID = e.EncID
LEFT JOIN dbo.Dep d ON d.DepID = e.DepID
LEFT JOIN dbo.vDr dr ON dr.DrID = e.DrID
LEFT JOIN dbo.vADR et ON et.ADName = N'EncType' AND et.ID = e.EncType
LEFT JOIN dbo.vADR es ON es.ADName = N'EncStatus' AND es.ID = e.EncStatus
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
WHERE ISNULL(e.IsCancel, 0) = 0
  AND ISNULL(e.EncStatus, 0) NOT IN (4, 5, 27, 28)
  AND ISNULL(e.EncType, 0) IN (1, 2)
  AND (@EncTypeFilter < 0 OR ISNULL(e.EncType, 0) = @EncTypeFilter)
  AND (@Date1 = N'' OR LEFT(ISNULL(e.StartDate, N''), 10) >= @Date1)
  AND (@Date2 = N'' OR LEFT(ISNULL(e.StartDate, N''), 10) <= @Date2)
  AND (
        @SearchText = N''
        OR CONVERT(NVARCHAR(20), e.EncID) LIKE N'%' + @SearchText + N'%'
        OR p.NationalCode LIKE N'%' + @SearchText + N'%'
        OR p.FirstName LIKE N'%' + @SearchText + N'%'
        OR p.LastName LIKE N'%' + @SearchText + N'%'
        OR ISNULL(ec.Mobile, N'') LIKE N'%' + @SearchText + N'%'
      )
ORDER BY e.EncID DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@Date1", date1 ?? "");
        com.Parameters.AddWithValue("@Date2", date2 ?? "");
        com.Parameters.AddWithValue("@SearchText", searchText ?? "");
        com.Parameters.AddWithValue("@EncTypeFilter", encTypeFilter);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.CashEncPatient>(dt);
    }

    public List<Models.CashEncPage> InpatientDiscountPageList(int encID)
    {
        if (encID <= 0) return new List<Models.CashEncPage>();

        const string tsql = @"
SELECT
    CAST(0 AS bit) AS Selected,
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

    public List<Models.Discount> DiscountByEncID(int encID)
    {
        if (encID <= 0) return new List<Models.Discount>();

        const string tsql = @"
SELECT *
FROM dbo.vDiscount
WHERE EncID = @EncID
ORDER BY Date DESC, DiscountID DESC";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.Discount>(dt);
    }

    public string InpatientPageDiscountSave(Models.Discount discount, int userPersID)
    {
        if (discount == null) return "اطلاعات تخفیف نامعتبر است.";
        if (discount.EncID <= 0 || discount.PageID <= 0) return "بیمار یا برگه انتخاب نشده است.";
        if (discount.DiscountAmount <= 0) return "مبلغ تخفیف باید بزرگتر از صفر باشد.";

        DiscountCRUD(discount);
        RecalculateDiscountPageAndEnc(discount.PageID, discount.EncID, userPersID);
        return "تخفیف برگه انتخاب‌شده ثبت و محاسبات مالی بیمار به‌روزرسانی شد.";
    }

    public void RecalculateDiscountPageAndEnc(int pageID, int encID, int userPersID)
    {
        if (pageID <= 0) return;

        const string tsql = @"
DECLARE @TotalDiscountAmount BIGINT = 0;

SELECT @TotalDiscountAmount = ISNULL(SUM(DiscountAmount), 0)
FROM dbo.Discount
WHERE IsDisable = 0
  AND PageID = @PageID;

UPDATE dbo.Page
   SET DiscountAmount = @TotalDiscountAmount,
       IsReadOnly = 1
 WHERE PageID = @PageID;

EXEC dbo.spPageAmountSave @PageID = @PageID;
EXEC dbo.spServiceRegCalcDiscountPrice @PageID = @PageID;

IF @EncID > 0
BEGIN
    BEGIN TRY
        EXEC dbo.spEncBillSummarySave @EncID = @EncID, @SDrAcceptAmount = 0, @PersID = @UserPersID;
    END TRY
    BEGIN CATCH
        SELECT 1;
    END CATCH
END";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@PageID", pageID);
        com.Parameters.AddWithValue("@EncID", encID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

}