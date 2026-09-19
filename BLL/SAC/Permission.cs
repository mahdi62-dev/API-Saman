using System.Data;
using APP;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL.SAC;

public class Permission
{
    private readonly ConvertDtToList _appConvertDtToList = new();

    public void EnsureRolePermissionTables()
    {
        const string tsql = @"
IF OBJECT_ID(N'dbo.SACRole', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SACRole
    (
        RoleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SACRole PRIMARY KEY,
        RoleCode NVARCHAR(80) NOT NULL,
        RoleName NVARCHAR(200) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_SACRole_IsActive DEFAULT(1),
        SortID INT NOT NULL CONSTRAINT DF_SACRole_SortID DEFAULT(0),
        CenterID INT NOT NULL CONSTRAINT DF_SACRole_CenterID DEFAULT(1),
        UserPersID INT NOT NULL CONSTRAINT DF_SACRole_UserPersID DEFAULT(0),
        ActionDate NCHAR(16) NULL
    );
    CREATE UNIQUE INDEX UX_SACRole_RoleCode_CenterID ON dbo.SACRole(RoleCode, CenterID);
END

IF OBJECT_ID(N'dbo.SACRolePermission', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SACRolePermission
    (
        RolePermissionID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SACRolePermission PRIMARY KEY,
        RoleID INT NOT NULL,
        ActionID INT NOT NULL,
        IsAllowed BIT NOT NULL CONSTRAINT DF_SACRolePermission_IsAllowed DEFAULT(1),
        CenterID INT NOT NULL CONSTRAINT DF_SACRolePermission_CenterID DEFAULT(1),
        UserPersID INT NOT NULL CONSTRAINT DF_SACRolePermission_UserPersID DEFAULT(0),
        ActionDate NCHAR(16) NULL
    );
    CREATE UNIQUE INDEX UX_SACRolePermission_Role_Action ON dbo.SACRolePermission(RoleID, ActionID);
END

IF OBJECT_ID(N'dbo.SACUserRole', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SACUserRole
    (
        UserRoleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SACUserRole PRIMARY KEY,
        UserID INT NOT NULL,
        RoleID INT NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_SACUserRole_IsActive DEFAULT(1),
        CenterID INT NOT NULL CONSTRAINT DF_SACUserRole_CenterID DEFAULT(1),
        UserPersID INT NOT NULL CONSTRAINT DF_SACUserRole_UserPersID DEFAULT(0),
        ActionDate NCHAR(16) NULL
    );
    CREATE UNIQUE INDEX UX_SACUserRole_User_Role ON dbo.SACUserRole(UserID, RoleID);
END

DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
DECLARE @Roles TABLE(RoleCode NVARCHAR(80), RoleName NVARCHAR(200), SortID INT);
INSERT INTO @Roles(RoleCode, RoleName, SortID)
VALUES
(N'Admission', N'پذیرش', 10),
(N'AdmissionManager', N'مسئول پذیرش', 20),
(N'DayCareClerk', N'منشی DayCare', 30),
(N'Cashier', N'صندوقدار', 40),
(N'CashManager', N'مدیر صندوق', 50),
(N'Discharge', N'ترخیص', 60),
(N'DischargeManager', N'مسئول ترخیص', 70),
(N'SocialWork', N'تخفیف و مددکاری', 80),
(N'HISAdmin', N'مدیر HIS', 90);

MERGE dbo.SACRole AS T
USING @Roles AS S ON T.RoleCode=S.RoleCode AND T.CenterID=1
WHEN MATCHED THEN UPDATE SET RoleName=S.RoleName, SortID=S.SortID, IsActive=1, ActionDate=@Now
WHEN NOT MATCHED THEN INSERT(RoleCode, RoleName, SortID, CenterID, UserPersID, ActionDate) VALUES(S.RoleCode, S.RoleName, S.SortID, 1, 0, @Now);";
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, new SqlCommand(), tsql);
    }

    public List<Models.SAC.UserPermission> GetUserList(bool showDisabled = false)
    {
        var strTSQL = @"
SELECT ResuID, ResuName, Drowssap, PersID, PersName, IsDisable
FROM dbo.vSACResuInfo
WHERE (@ShowDisabled = 1 OR IsDisable = 0)
ORDER BY PersID, PersName, ResuName";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ShowDisabled", showDisabled);

        var dalData = new DataService();
        var dt = dalData.GetDataTableByText(CSet.cnStringHIS, com, strTSQL);
        return _appConvertDtToList.ConvertDataTable<Models.SAC.UserPermission>(dt);
    }

    public List<Models.SAC.SACPermissionItem> GetPermissionList(int resuID)
    {
        var strTSQL = @"
SELECT
    p.ActionID,
    ISNULL(p.ActionName, N'') AS ActionName,
    p.ModID,
    ISNULL(p.ActionNameEn, N'') AS ActionNameEn,
    p.ParentID,
    ISNULL(p.CenterID, 1) AS CenterID,
    ISNULL(parent.ActionName, N'') AS ParentName,
    ISNULL(modList.Name, N'') AS ModName,
    CAST(CASE WHEN up.ActionID IS NULL THEN 0 ELSE 1 END AS bit) AS IsAllow,
    CAST(0 AS bit) AS IsChanged
FROM dbo.SACPermission p
LEFT JOIN dbo.SACPermission parent ON parent.ActionID = p.ParentID
LEFT JOIN dbo.vMod modList ON modList.ID = p.ModID
LEFT JOIN dbo.SACUserPermission up ON up.ActionID = p.ActionID AND up.UserID = @ResuID
ORDER BY p.ModID, p.ParentID, p.ActionID";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ResuID", resuID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableByText(CSet.cnStringHIS, com, strTSQL);
        return _appConvertDtToList.ConvertDataTable<Models.SAC.SACPermissionItem>(dt);
    }

    public void SyncPermissionCatalog(IEnumerable<Models.SAC.SACPermissionSeedItem> permissionList)
    {
        const string tsql = @"
IF EXISTS (SELECT 1 FROM dbo.SACPermission WHERE ActionID = @ActionID OR ActionNameEn = @ActionNameEn)
BEGIN
    UPDATE dbo.SACPermission
    SET ActionName = @ActionName,
        ModID = @ModID,
        ActionNameEn = @ActionNameEn,
        ParentID = @ParentID,
        CenterID = @CenterID
    WHERE ActionID = @ActionID OR ActionNameEn = @ActionNameEn;
END
ELSE
BEGIN
    INSERT INTO dbo.SACPermission (ActionID, ActionName, ModID, ActionNameEn, ParentID, CenterID)
    VALUES (@ActionID, @ActionName, @ModID, @ActionNameEn, @ParentID, @CenterID);
END";

        var dalData = new DataService();

        foreach (var item in permissionList.OrderBy(p => p.ActionID))
        {
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@ActionID", item.ActionID);
            com.Parameters.AddWithValue("@ActionName", item.ActionName ?? "");
            com.Parameters.AddWithValue("@ModID", item.ModID);
            com.Parameters.AddWithValue("@ActionNameEn", item.ActionNameEn ?? "");
            com.Parameters.AddWithValue("@ParentID", item.ParentID);
            com.Parameters.AddWithValue("@CenterID", item.CenterID == 0 ? 1 : item.CenterID);

            dalData.ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
        }
    }

    public void SyncDepPermissionCatalog()
    {
        const string tsql = @"
IF NOT EXISTS (SELECT 1 FROM dbo.SACPermission WHERE ActionID = 600000 OR ActionNameEn = N'DepAccess')
    INSERT INTO dbo.SACPermission(ActionID, ActionName, ModID, ActionNameEn, ParentID, CenterID)
    VALUES(600000, N'دسترسی بخش‌ها', 26, N'DepAccess', 0, 1);
ELSE
    UPDATE dbo.SACPermission SET ActionName=N'دسترسی بخش‌ها', ModID=26, ActionNameEn=N'DepAccess', ParentID=0, CenterID=1 WHERE ActionID=600000;

IF NOT EXISTS (SELECT 1 FROM dbo.SACPermission WHERE ActionID = 600100 OR ActionNameEn = N'DepAccess.Page')
    INSERT INTO dbo.SACPermission(ActionID, ActionName, ModID, ActionNameEn, ParentID, CenterID)
    VALUES(600100, N'بخش‌های مجاز در ثبت خدمات', 26, N'DepAccess.Page', 600000, 1);
ELSE
    UPDATE dbo.SACPermission SET ActionName=N'بخش‌های مجاز در ثبت خدمات', ModID=26, ActionNameEn=N'DepAccess.Page', ParentID=600000, CenterID=1 WHERE ActionID=600100;

IF NOT EXISTS (SELECT 1 FROM dbo.SACPermission WHERE ActionID = 600200 OR ActionNameEn = N'DepAccess.Enc')
    INSERT INTO dbo.SACPermission(ActionID, ActionName, ModID, ActionNameEn, ParentID, CenterID)
    VALUES(600200, N'بخش‌های مجاز در پذیرش', 26, N'DepAccess.Enc', 600000, 1);
ELSE
    UPDATE dbo.SACPermission SET ActionName=N'بخش‌های مجاز در پذیرش', ModID=26, ActionNameEn=N'DepAccess.Enc', ParentID=600000, CenterID=1 WHERE ActionID=600200;

;WITH D AS
(
    SELECT DepID, ISNULL(Name, N'') AS DepName
    FROM dbo.vDep
    WHERE DepID > 0
)
MERGE dbo.SACPermission AS T
USING
(
    SELECT 610000 + DepID AS ActionID,
           N'ثبت خدمات: ' + DepName AS ActionName,
           26 AS ModID,
           N'DepAccess.Page.' + CONVERT(NVARCHAR(20), DepID) AS ActionNameEn,
           600100 AS ParentID,
           1 AS CenterID
    FROM D
    UNION ALL
    SELECT 620000 + DepID AS ActionID,
           N'پذیرش: ' + DepName AS ActionName,
           26 AS ModID,
           N'DepAccess.Enc.' + CONVERT(NVARCHAR(20), DepID) AS ActionNameEn,
           600200 AS ParentID,
           1 AS CenterID
    FROM D
) AS S
ON T.ActionID = S.ActionID OR T.ActionNameEn = S.ActionNameEn
WHEN MATCHED THEN
    UPDATE SET ActionName=S.ActionName, ModID=S.ModID, ActionNameEn=S.ActionNameEn, ParentID=S.ParentID, CenterID=S.CenterID
WHEN NOT MATCHED THEN
    INSERT(ActionID, ActionName, ModID, ActionNameEn, ParentID, CenterID)
    VALUES(S.ActionID, S.ActionName, S.ModID, S.ActionNameEn, S.ParentID, S.CenterID);";

        var dalData = new DataService();
        dalData.ExecuteNonQueryByText(CSet.cnStringHIS, new SqlCommand(), tsql);
    }

    public Models.SAC.UserPermission SaveUserAccount(Models.SAC.UserPermission user, int userPersID)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", 2);
        com.Parameters.AddWithValue("@ResuID", user.ResuID);
        com.Parameters.AddWithValue("@ResuName", string.IsNullOrWhiteSpace(user.ResuName) ? (object)DBNull.Value : user.ResuName);
        com.Parameters.AddWithValue("@Drowssap", string.IsNullOrWhiteSpace(user.Drowssap) ? (object)DBNull.Value : user.Drowssap);
        com.Parameters.AddWithValue("@PersID", user.PersID);
        com.Parameters.AddWithValue("@IsDisable", user.IsDisable);
        com.Parameters.AddWithValue("@UserPersID", userPersID);

        var dalData = new DataService();
        dalData.ExecuteNonQueryBySp(CSet.cnStringHIS, com, "spSACResuInfo");

        return GetUserList(true).FirstOrDefault(x => x.PersID == user.PersID && x.ResuName == user.ResuName) ?? user;
    }

    public void CopyUserPermission(int sourceResuID, int targetResuID, int userPersID)
    {
        const string tsql = @"
DECLARE @SCurdatetime NCHAR(16);
SELECT @SCurdatetime = dbo.SCurdatetime();

BEGIN TRAN;

DELETE FROM dbo.SACUserPermission
WHERE UserID = @TargetResuID;

INSERT INTO dbo.SACUserPermission (UserID, ModID, ActionID, UserPersID, ActionDate, CenterID)
SELECT @TargetResuID, ModID, ActionID, @UserPersID, @SCurdatetime, CenterID
FROM dbo.SACUserPermission
WHERE UserID = @SourceResuID;

COMMIT TRAN;";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@SourceResuID", sourceResuID);
        com.Parameters.AddWithValue("@TargetResuID", targetResuID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);

        var dalData = new DataService();
        dalData.ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }



    public HashSet<int> GetAllowedDepIDs(int resuID, string accessType)
    {
        var result = new HashSet<int>();
        if (resuID <= 0 || string.IsNullOrWhiteSpace(accessType)) return result;

        var prefix = accessType.Equals("Enc", StringComparison.OrdinalIgnoreCase)
            ? "DepAccess.Enc."
            : "DepAccess.Page.";

        const string tsql = @"
SELECT p.ActionNameEn
FROM dbo.SACUserPermission up
INNER JOIN dbo.SACPermission p ON p.ActionID = up.ActionID
WHERE up.UserID = @ResuID
  AND p.ActionNameEn LIKE @Prefix + N'%'";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ResuID", resuID);
        com.Parameters.AddWithValue("@Prefix", prefix);

        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        foreach (DataRow row in dt.Rows)
        {
            var key = row["ActionNameEn"]?.ToString() ?? string.Empty;
            var idx = key.LastIndexOf('.');
            if (idx >= 0 && int.TryParse(key[(idx + 1)..], out var depID) && depID > 0)
                result.Add(depID);
        }

        return result;
    }

    public void SavePermission(int actionID, int resuID, int modID, bool permission, int userPersID)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ActionID", actionID);
        com.Parameters.AddWithValue("@ResuID", resuID);
        com.Parameters.AddWithValue("@ModID", modID);
        com.Parameters.AddWithValue("@Permission", permission);
        com.Parameters.AddWithValue("@UserPersID", userPersID);

        var dalData = new DataService();
        dalData.ExecuteNonQueryBySp(CSet.cnStringHIS, com, "spSACUserPermission");
    }

    public void SavePermissionList(IEnumerable<Models.SAC.SACPermissionItem> permissionList, int resuID, int userPersID)
    {
        foreach (var item in permissionList)
            SavePermission(item.ActionID, resuID, item.ModID, item.IsAllow, userPersID);
    }

    public List<Models.SAC.SACRole> GetRoleList(bool showInactive = true)
    {
        EnsureRolePermissionTables();
        const string tsql = @"
SELECT RoleID, RoleCode, RoleName, IsActive, SortID, CenterID, UserPersID, ISNULL(ActionDate,N'') AS ActionDate
FROM dbo.SACRole
WHERE (@ShowInactive = 1 OR IsActive = 1)
ORDER BY SortID, RoleName";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ShowInactive", showInactive);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.SAC.SACRole>(dt);
    }

    public Models.SAC.SACRole SaveRole(Models.SAC.SACRole role, int userPersID)
    {
        EnsureRolePermissionTables();
        if (role == null) throw new ArgumentNullException(nameof(role));
        if (string.IsNullOrWhiteSpace(role.RoleName)) throw new InvalidOperationException("نام گروه دسترسی الزامی است.");
        if (string.IsNullOrWhiteSpace(role.RoleCode))
            role.RoleCode = "Role_" + DateTime.Now.ToString("yyyyMMddHHmmss");

        const string tsql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
IF @RoleID > 0 AND EXISTS(SELECT 1 FROM dbo.SACRole WHERE RoleID=@RoleID)
BEGIN
    UPDATE dbo.SACRole
       SET RoleCode=@RoleCode, RoleName=@RoleName, IsActive=@IsActive, SortID=@SortID, UserPersID=@UserPersID, ActionDate=@Now
     WHERE RoleID=@RoleID;
END
ELSE
BEGIN
    INSERT INTO dbo.SACRole(RoleCode, RoleName, IsActive, SortID, CenterID, UserPersID, ActionDate)
    VALUES(@RoleCode, @RoleName, @IsActive, @SortID, 1, @UserPersID, @Now);
    SET @RoleID = SCOPE_IDENTITY();
END
SELECT RoleID, RoleCode, RoleName, IsActive, SortID, CenterID, UserPersID, ISNULL(ActionDate,N'') AS ActionDate
FROM dbo.SACRole
WHERE RoleID=@RoleID";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@RoleID", role.RoleID);
        com.Parameters.AddWithValue("@RoleCode", role.RoleCode.Trim());
        com.Parameters.AddWithValue("@RoleName", role.RoleName.Trim());
        com.Parameters.AddWithValue("@IsActive", role.IsActive);
        com.Parameters.AddWithValue("@SortID", role.SortID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.SAC.SACRole>(dt).FirstOrDefault() ?? role;
    }

    public List<Models.SAC.SACPermissionItem> GetRolePermissionList(int roleID)
    {
        EnsureRolePermissionTables();
        const string tsql = @"
SELECT
    p.ActionID,
    ISNULL(p.ActionName, N'') AS ActionName,
    p.ModID,
    ISNULL(p.ActionNameEn, N'') AS ActionNameEn,
    p.ParentID,
    ISNULL(p.CenterID, 1) AS CenterID,
    ISNULL(parent.ActionName, N'') AS ParentName,
    ISNULL(modList.Name, N'') AS ModName,
    CAST(CASE WHEN rp.ActionID IS NULL THEN 0 ELSE 1 END AS bit) AS IsAllow,
    CAST(0 AS bit) AS IsChanged
FROM dbo.SACPermission p
LEFT JOIN dbo.SACPermission parent ON parent.ActionID = p.ParentID
LEFT JOIN dbo.vMod modList ON modList.ID = p.ModID
LEFT JOIN dbo.SACRolePermission rp ON rp.ActionID = p.ActionID AND rp.RoleID = @RoleID AND ISNULL(rp.IsAllowed,1)=1
ORDER BY p.ModID, p.ParentID, p.ActionID";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@RoleID", roleID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.SAC.SACPermissionItem>(dt);
    }

    public void SaveRolePermissionList(IEnumerable<Models.SAC.SACPermissionItem> permissionList, int roleID, int userPersID)
    {
        EnsureRolePermissionTables();
        if (roleID <= 0) throw new InvalidOperationException("گروه دسترسی انتخاب نشده است.");

        const string deleteSql = "DELETE FROM dbo.SACRolePermission WHERE RoleID=@RoleID";
        var del = new SqlCommand();
        del.Parameters.AddWithValue("@RoleID", roleID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, del, deleteSql);

        const string insertSql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
INSERT INTO dbo.SACRolePermission(RoleID, ActionID, IsAllowed, CenterID, UserPersID, ActionDate)
VALUES(@RoleID, @ActionID, 1, 1, @UserPersID, @Now)";
        foreach (var item in permissionList.Where(x => x.IsAllow))
        {
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@RoleID", roleID);
            com.Parameters.AddWithValue("@ActionID", item.ActionID);
            com.Parameters.AddWithValue("@UserPersID", userPersID);
            new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, insertSql);
        }
    }

    public List<Models.SAC.SACUserRoleItem> GetUserRoleList(int resuID)
    {
        EnsureRolePermissionTables();
        const string tsql = @"
SELECT
    r.RoleID, r.RoleCode, r.RoleName, r.IsActive, r.SortID, r.CenterID, r.UserPersID, ISNULL(r.ActionDate,N'') AS ActionDate,
    ISNULL(ur.UserRoleID, 0) AS UserRoleID,
    @ResuID AS UserID,
    CAST(CASE WHEN ur.UserRoleID IS NULL OR ISNULL(ur.IsActive,1)=0 THEN 0 ELSE 1 END AS bit) AS IsAssigned,
    CAST(0 AS bit) AS IsChanged
FROM dbo.SACRole r
LEFT JOIN dbo.SACUserRole ur ON ur.RoleID = r.RoleID AND ur.UserID = @ResuID
WHERE r.IsActive = 1
ORDER BY r.SortID, r.RoleName";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ResuID", resuID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _appConvertDtToList.ConvertDataTable<Models.SAC.SACUserRoleItem>(dt);
    }

    public void SaveUserRoleList(IEnumerable<Models.SAC.SACUserRoleItem> roles, int resuID, int userPersID, bool clearDirectPermissions = false)
    {
        EnsureRolePermissionTables();
        if (resuID <= 0) throw new InvalidOperationException("کاربر انتخاب نشده است.");

        if (clearDirectPermissions)
        {
            const string clearSql = @"
DELETE FROM dbo.SACUserPermission
WHERE UserID = @ResuID;";
            var clearCom = new SqlCommand();
            clearCom.Parameters.AddWithValue("@ResuID", resuID);
            new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, clearCom, clearSql);
        }

        const string tsql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();
IF @IsAssigned = 1
BEGIN
    IF EXISTS(SELECT 1 FROM dbo.SACUserRole WHERE UserID=@ResuID AND RoleID=@RoleID)
        UPDATE dbo.SACUserRole SET IsActive=1, UserPersID=@UserPersID, ActionDate=@Now WHERE UserID=@ResuID AND RoleID=@RoleID;
    ELSE
        INSERT INTO dbo.SACUserRole(UserID, RoleID, IsActive, CenterID, UserPersID, ActionDate) VALUES(@ResuID, @RoleID, 1, 1, @UserPersID, @Now);
END
ELSE
BEGIN
    UPDATE dbo.SACUserRole SET IsActive=0, UserPersID=@UserPersID, ActionDate=@Now WHERE UserID=@ResuID AND RoleID=@RoleID;
END";
        foreach (var role in roles)
        {
            var com = new SqlCommand();
            com.Parameters.AddWithValue("@ResuID", resuID);
            com.Parameters.AddWithValue("@RoleID", role.RoleID);
            com.Parameters.AddWithValue("@IsAssigned", role.IsAssigned);
            com.Parameters.AddWithValue("@UserPersID", userPersID);
            new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
        }

        if (clearDirectPermissions)
            SnapshotAssignedRolePermissionsToUser(resuID, userPersID);
    }

    private void SnapshotAssignedRolePermissionsToUser(int resuID, int userPersID)
    {
        const string tsql = @"
DECLARE @Now NCHAR(16) = dbo.SCurdatetime();

INSERT INTO dbo.SACUserPermission(UserID, ModID, ActionID, UserPersID, ActionDate, CenterID)
SELECT DISTINCT
       @ResuID,
       p.ModID,
       p.ActionID,
       @UserPersID,
       @Now,
       ISNULL(p.CenterID, 1)
FROM dbo.SACUserRole ur
INNER JOIN dbo.SACRole r ON r.RoleID = ur.RoleID AND ISNULL(r.IsActive,1)=1
INNER JOIN dbo.SACRolePermission rp ON rp.RoleID = ur.RoleID AND ISNULL(rp.IsAllowed,1)=1
INNER JOIN dbo.SACPermission p ON p.ActionID = rp.ActionID
WHERE ur.UserID = @ResuID
  AND ISNULL(ur.IsActive,1)=1
  AND NOT EXISTS
  (
      SELECT 1
      FROM dbo.SACUserPermission up
      WHERE up.UserID = @ResuID
        AND up.ActionID = p.ActionID
  );";
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ResuID", resuID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);
        new DataService().ExecuteNonQueryByText(CSet.cnStringHIS, com, tsql);
    }
}
