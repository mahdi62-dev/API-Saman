using System.Data;
using APP;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL.SAC;

public class Oper
{
    private ConvertDRowToModel _appConvertDRowToModel = new();
    private ConvertDtToList _appConvertDtToList = new();


    public DataTable GetOperInfo(string ResuName, string Drowssap)
    {
        var strTSQL = @"
                            SELECT *
                            FROM dbo.vSACResuInfo
                            WHERE ResuName=@ResuName AND Drowssap=@Drowssap
                           ";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@ResuName", ResuName ?? (object)DBNull.Value);
        com.Parameters.AddWithValue("@Drowssap", Drowssap ?? (object)DBNull.Value);


        var dalData = new DataService();
        return dalData.GetDataTableByText(CSet.cnStringHIS, com, strTSQL);
    }

    public Models.Oper GetOperInfoModel(string ResuName, string Drowssap)
    {
        var oper = new Models.Oper();
        var dRow = GetOperInfo(ResuName, Drowssap).Rows;

        if (dRow.Count > 0)
        {
            oper.OperID = Convert.ToInt32(dRow[0]["ResuID"]);
            oper.OperName = dRow[0]["ResuName"].ToString();
            oper.OperPersID = Convert.ToInt32(dRow[0]["PersID"]);
            oper.OperPersName = dRow[0]["PersName"].ToString();
            oper.OperIsDisable = Convert.ToBoolean(dRow[0]["IsDisable"]);
        }

        return oper;
    }

    public Models.Oper GetOperInfoModelByID(int operID)
    {
        var oper = new Models.Oper();
        if (operID <= 0) return oper;

        var strTSQL = @"
                            SELECT *
                            FROM dbo.vSACResuInfo
                            WHERE ResuID=@OperID
                           ";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@OperID", operID);

        var dalData = new DataService();
        var dRow = dalData.GetDataTableByText(CSet.cnStringHIS, com, strTSQL).Rows;

        if (dRow.Count > 0)
        {
            oper.OperID = Convert.ToInt32(dRow[0]["ResuID"]);
            oper.OperName = dRow[0]["ResuName"].ToString();
            oper.OperPersID = Convert.ToInt32(dRow[0]["PersID"]);
            oper.OperPersName = dRow[0]["PersName"].ToString();
            oper.OperIsDisable = Convert.ToBoolean(dRow[0]["IsDisable"]);
        }

        return oper;
    }

    public DataTable GetSACUserPermission(int UserID)
    {
        var strTSQL = @"
DECLARE @P TABLE(UserID INT, ModID INT, ActionID INT, ActionName NVARCHAR(200), ActionNameEn NVARCHAR(200), ParentID INT);

INSERT INTO @P(UserID, ModID, ActionID, ActionName, ActionNameEn, ParentID)
SELECT up.UserID, up.ModID, up.ActionID,
       p.ActionName, p.ActionNameEn, p.ParentID
FROM dbo.vSACUserPermission up
LEFT JOIN dbo.SACPermission p ON p.ActionID = up.ActionID
WHERE up.UserID=@UserID;

IF OBJECT_ID(N'dbo.SACUserRole', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.SACRolePermission', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.SACRole', N'U') IS NOT NULL
BEGIN
    INSERT INTO @P(UserID, ModID, ActionID, ActionName, ActionNameEn, ParentID)
    SELECT @UserID AS UserID,
           p.ModID,
           p.ActionID,
           p.ActionName,
           p.ActionNameEn,
           p.ParentID
    FROM dbo.SACUserRole ur
    INNER JOIN dbo.SACRole r ON r.RoleID = ur.RoleID AND ISNULL(r.IsActive,1)=1
    INNER JOIN dbo.SACRolePermission rp ON rp.RoleID = ur.RoleID AND ISNULL(rp.IsAllowed,1)=1
    INNER JOIN dbo.SACPermission p ON p.ActionID = rp.ActionID
    WHERE ur.UserID = @UserID
      AND ISNULL(ur.IsActive,1)=1;
END

SELECT DISTINCT UserID, ModID, ActionID, ActionName, ActionNameEn, ParentID
FROM @P
WHERE ActionID IS NOT NULL;
                           ";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@UserID", UserID);


        var dalData = new DataService();
        return dalData.GetDataTableByText(CSet.cnStringHIS, com, strTSQL);
    }


    public DataTable GetSACUserPermissionMod(int UserID)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", 1);
        com.Parameters.AddWithValue("@FuncType", 1);

        com.Parameters.AddWithValue("@UserID", UserID);


        var dalData = new DataService();
        return dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spSACUserPermission");
    }


    public bool CheckPermission(DataTable SacDT, int ModID, int ActionID)
    {
        var hasPermission = false;
        var rowCount = SacDT.Select("ModID=" + ModID + " AND ActionID=" + ActionID).Length;

        if (rowCount > 0) hasPermission = true;

        return hasPermission;
    }
}