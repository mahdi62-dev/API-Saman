using APP;
using BLL.Models;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL;

public class CashReceiptTemplateSettingBLL
{
    private readonly ConvertDtToList _convert = new();

    public List<CashReceiptTemplateSetting> LoadList(string receiptType = "CashEnc")
    {
        EnsureTable();
        const string tsql = @"
SELECT *
FROM dbo.CashReceiptTemplateSetting
WHERE ISNULL(IsActive, 1) = 1
  AND (@ReceiptType = N'' OR ReceiptType = @ReceiptType)
ORDER BY IsDefault DESC, TemplateID";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ReceiptType", receiptType ?? string.Empty);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<CashReceiptTemplateSetting>(dt);
    }

    public CashReceiptTemplateSetting LoadDefault(string receiptType = "CashEnc")
    {
        var list = LoadList(receiptType);
        return list.FirstOrDefault(x => x.IsDefault) ?? list.FirstOrDefault() ?? DefaultTemplate(receiptType);
    }

    public CashReceiptTemplateSetting Save(CashReceiptTemplateSetting item, int userPersID)
    {
        EnsureTable();
        item ??= DefaultTemplate();
        Normalize(item);

        const string tsql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();

IF @IsDefault = 1
BEGIN
    UPDATE dbo.CashReceiptTemplateSetting
       SET IsDefault = 0
     WHERE ReceiptType = @ReceiptType
       AND TemplateID <> @TemplateID;
END

IF EXISTS (SELECT 1 FROM dbo.CashReceiptTemplateSetting WHERE TemplateID = @TemplateID AND @TemplateID > 0)
BEGIN
    UPDATE dbo.CashReceiptTemplateSetting
       SET TemplateName = @TemplateName,
           ReceiptType = @ReceiptType,
           PaperSize = @PaperSize,
           WidthMm = @WidthMm,
           HeightMm = @HeightMm,
           MarginTopMm = @MarginTopMm,
           MarginRightMm = @MarginRightMm,
           MarginBottomMm = @MarginBottomMm,
           MarginLeftMm = @MarginLeftMm,
           FontName = @FontName,
           FontSize = @FontSize,
           ShowLogo = @ShowLogo,
           LogoPath = @LogoPath,
           LogoWidthMm = @LogoWidthMm,
           CenterName = @CenterName,
           CenterSubTitle = @CenterSubTitle,
           Address = @Address,
           Tel = @Tel,
           FooterText = @FooterText,
           ShowPageDetails = @ShowPageDetails,
           ShowOperatorName = @ShowOperatorName,
           ShowPrintDate = @ShowPrintDate,
           Copies = @Copies,
           IsDefault = @IsDefault,
           IsActive = @IsActive,
           UserPersID = @UserPersID,
           ActionDate = @Now
     WHERE TemplateID = @TemplateID;
END
ELSE
BEGIN
    INSERT INTO dbo.CashReceiptTemplateSetting
    (TemplateName, ReceiptType, PaperSize, WidthMm, HeightMm, MarginTopMm, MarginRightMm, MarginBottomMm, MarginLeftMm, FontName, FontSize,
     ShowLogo, LogoPath, LogoWidthMm, CenterName, CenterSubTitle, Address, Tel, FooterText, ShowPageDetails, ShowOperatorName, ShowPrintDate,
     Copies, IsDefault, IsActive, UserPersID, ActionDate)
    VALUES
    (@TemplateName, @ReceiptType, @PaperSize, @WidthMm, @HeightMm, @MarginTopMm, @MarginRightMm, @MarginBottomMm, @MarginLeftMm, @FontName, @FontSize,
     @ShowLogo, @LogoPath, @LogoWidthMm, @CenterName, @CenterSubTitle, @Address, @Tel, @FooterText, @ShowPageDetails, @ShowOperatorName, @ShowPrintDate,
     @Copies, @IsDefault, @IsActive, @UserPersID, @Now);
    SET @TemplateID = SCOPE_IDENTITY();
END

SELECT * FROM dbo.CashReceiptTemplateSetting WHERE TemplateID = @TemplateID;";

        var com = new SqlCommand();
        AddParams(com, item, userPersID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<CashReceiptTemplateSetting>(dt).FirstOrDefault() ?? item;
    }

    public void Delete(int templateID, int userPersID)
    {
        EnsureTable();
        if (templateID <= 0) return;
        const string tsql = @"
UPDATE dbo.CashReceiptTemplateSetting
   SET IsActive = 0,
       UserPersID = @UserPersID,
       ActionDate = dbo.SCurdatetime()
 WHERE TemplateID = @TemplateID";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@TemplateID", templateID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }

    private static void AddParams(SqlCommand com, CashReceiptTemplateSetting item, int userPersID)
    {
        com.Parameters.AddWithValue("@TemplateID", item.TemplateID);
        com.Parameters.AddWithValue("@TemplateName", item.TemplateName ?? "");
        com.Parameters.AddWithValue("@ReceiptType", item.ReceiptType ?? "CashEnc");
        com.Parameters.AddWithValue("@PaperSize", item.PaperSize ?? "Thermal80");
        com.Parameters.AddWithValue("@WidthMm", item.WidthMm);
        com.Parameters.AddWithValue("@HeightMm", item.HeightMm);
        com.Parameters.AddWithValue("@MarginTopMm", item.MarginTopMm);
        com.Parameters.AddWithValue("@MarginRightMm", item.MarginRightMm);
        com.Parameters.AddWithValue("@MarginBottomMm", item.MarginBottomMm);
        com.Parameters.AddWithValue("@MarginLeftMm", item.MarginLeftMm);
        com.Parameters.AddWithValue("@FontName", item.FontName ?? "Tahoma");
        com.Parameters.AddWithValue("@FontSize", item.FontSize);
        com.Parameters.AddWithValue("@ShowLogo", item.ShowLogo);
        com.Parameters.AddWithValue("@LogoPath", item.LogoPath ?? "");
        com.Parameters.AddWithValue("@LogoWidthMm", item.LogoWidthMm);
        com.Parameters.AddWithValue("@CenterName", item.CenterName ?? "");
        com.Parameters.AddWithValue("@CenterSubTitle", item.CenterSubTitle ?? "");
        com.Parameters.AddWithValue("@Address", item.Address ?? "");
        com.Parameters.AddWithValue("@Tel", item.Tel ?? "");
        com.Parameters.AddWithValue("@FooterText", item.FooterText ?? "");
        com.Parameters.AddWithValue("@ShowPageDetails", item.ShowPageDetails);
        com.Parameters.AddWithValue("@ShowOperatorName", item.ShowOperatorName);
        com.Parameters.AddWithValue("@ShowPrintDate", item.ShowPrintDate);
        com.Parameters.AddWithValue("@Copies", item.Copies);
        com.Parameters.AddWithValue("@IsDefault", item.IsDefault);
        com.Parameters.AddWithValue("@IsActive", item.IsActive);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
    }

    private static void Normalize(CashReceiptTemplateSetting item)
    {
        item.TemplateName = string.IsNullOrWhiteSpace(item.TemplateName) ? "قبض صندوق بستری" : item.TemplateName.Trim();
        item.ReceiptType = string.IsNullOrWhiteSpace(item.ReceiptType) ? "CashEnc" : item.ReceiptType.Trim();
        item.PaperSize = string.IsNullOrWhiteSpace(item.PaperSize) ? "Thermal80" : item.PaperSize.Trim();
        if (item.WidthMm <= 0) item.WidthMm = item.PaperSize == "Thermal58" ? 58 : item.PaperSize == "A5" ? 148 : item.PaperSize == "A4" ? 210 : 80;
        if (item.MarginTopMm < 0) item.MarginTopMm = 0;
        if (item.MarginRightMm < 0) item.MarginRightMm = 0;
        if (item.MarginBottomMm < 0) item.MarginBottomMm = 0;
        if (item.MarginLeftMm < 0) item.MarginLeftMm = 0;
        if (item.FontSize <= 0) item.FontSize = 11;
        if (item.LogoWidthMm <= 0) item.LogoWidthMm = 16;
        if (item.Copies <= 0) item.Copies = 1;
    }

    private static CashReceiptTemplateSetting DefaultTemplate(string receiptType = "CashEnc") => new()
    {
        TemplateName = "قبض صندوق بستری",
        ReceiptType = receiptType,
        PaperSize = "Thermal80",
        WidthMm = 80,
        HeightMm = 0,
        MarginTopMm = 2,
        MarginRightMm = 2,
        MarginBottomMm = 2,
        MarginLeftMm = 2,
        FontName = "Tahoma",
        FontSize = 11,
        ShowLogo = true,
        LogoPath = "images/logo-mini.png",
        LogoWidthMm = 16,
        CenterName = "سامان سلامت",
        FooterText = "با تشکر از مراجعه شما",
        ShowPageDetails = true,
        ShowOperatorName = true,
        ShowPrintDate = true,
        Copies = 1,
        IsDefault = true,
        IsActive = true
    };

    private static void EnsureTable()
    {
        const string tsql = @"
IF OBJECT_ID(N'dbo.CashReceiptTemplateSetting', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CashReceiptTemplateSetting
    (
        TemplateID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CashReceiptTemplateSetting PRIMARY KEY,
        TemplateName NVARCHAR(100) NOT NULL,
        ReceiptType NVARCHAR(50) NOT NULL,
        PaperSize NVARCHAR(30) NOT NULL,
        WidthMm INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_WidthMm DEFAULT(80),
        HeightMm INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_HeightMm DEFAULT(0),
        MarginTopMm INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_MarginTopMm DEFAULT(2),
        MarginRightMm INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_MarginRightMm DEFAULT(2),
        MarginBottomMm INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_MarginBottomMm DEFAULT(2),
        MarginLeftMm INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_MarginLeftMm DEFAULT(2),
        FontName NVARCHAR(100) NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_FontName DEFAULT(N'Tahoma'),
        FontSize INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_FontSize DEFAULT(11),
        ShowLogo BIT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_ShowLogo DEFAULT(1),
        LogoPath NVARCHAR(500) NULL,
        LogoWidthMm INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_LogoWidthMm DEFAULT(16),
        CenterName NVARCHAR(200) NULL,
        CenterSubTitle NVARCHAR(200) NULL,
        Address NVARCHAR(500) NULL,
        Tel NVARCHAR(100) NULL,
        FooterText NVARCHAR(500) NULL,
        ShowPageDetails BIT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_ShowPageDetails DEFAULT(1),
        ShowOperatorName BIT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_ShowOperatorName DEFAULT(1),
        ShowPrintDate BIT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_ShowPrintDate DEFAULT(1),
        Copies INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_Copies DEFAULT(1),
        IsDefault BIT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_IsDefault DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_IsActive DEFAULT(1),
        UserPersID INT NOT NULL CONSTRAINT DF_CashReceiptTemplateSetting_UserPersID DEFAULT(0),
        ActionDate NCHAR(16) NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.CashReceiptTemplateSetting WHERE ReceiptType = N'CashEnc' AND IsActive = 1)
BEGIN
    INSERT INTO dbo.CashReceiptTemplateSetting
    (TemplateName, ReceiptType, PaperSize, WidthMm, HeightMm, MarginTopMm, MarginRightMm, MarginBottomMm, MarginLeftMm, FontName, FontSize,
     ShowLogo, LogoPath, LogoWidthMm, CenterName, CenterSubTitle, Address, Tel, FooterText, ShowPageDetails, ShowOperatorName, ShowPrintDate,
     Copies, IsDefault, IsActive, UserPersID, ActionDate)
    VALUES
    (N'قبض صندوق بستری', N'CashEnc', N'Thermal80', 80, 0, 2, 2, 2, 2, N'Tahoma', 11,
     1, N'images/logo-mini.png', 16, N'سامان سلامت', N'', N'', N'', N'با تشکر از مراجعه شما', 1, 1, 1,
     1, 1, 1, 0, dbo.SCurdatetime());
END";
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, new SqlCommand(), tsql);
    }
}
