using APP;
using BLL.Models;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL;

public class EncTeamBLL
{
    private readonly ConvertDtToList _convert = new();

    public EncTeam Load(int encID)
    {
        if (encID <= 0) return new EncTeam();

        const string tsql = @"
SELECT
    EncID,
    MAX(NurseDay) AS NurseDay,
    MAX(NurseEvening) AS NurseEvening,
    MAX(NurseNight) AS NurseNight
FROM
(
    SELECT
        EncID,
        CASE WHEN RoleID = 18 THEN MAX(PersID) ELSE 0 END AS NurseDay,
        CASE WHEN RoleID = 28 THEN MAX(PersID) ELSE 0 END AS NurseEvening,
        CASE WHEN RoleID = 19 THEN MAX(PersID) ELSE 0 END AS NurseNight
    FROM dbo.EncTeam
    WHERE EncID = @EncID
    GROUP BY EncID, RoleID
) AS T
GROUP BY EncID";

        var com = new SqlCommand();
        com.Parameters.AddWithValue("@EncID", encID);
        var dt = new DataService().GetDataTableByText(CSet.cnStringHIS, com, tsql);
        return _convert.ConvertDataTable<EncTeam>(dt).FirstOrDefault() ?? new EncTeam { EncID = encID };
    }

    public void SaveNurseTeam(int encID, int nurseDay, int nurseEvening, int nurseNight, int userPersID)
    {
        if (encID <= 0) return;

        SaveRole(encID, nurseDay, 18, userPersID);     // پرستار شیفت روز
        SaveRole(encID, nurseEvening, 28, userPersID); // پرستار شیفت عصر
        SaveRole(encID, nurseNight, 19, userPersID);   // پرستار شیفت شب
    }

    private static void SaveRole(int encID, int persID, int roleID, int userPersID)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", 0);
        com.Parameters.AddWithValue("@EncID", encID);
        com.Parameters.AddWithValue("@PersID", persID);
        com.Parameters.AddWithValue("@RoleID", roleID);
        com.Parameters.AddWithValue("@UserPersID", userPersID);

        new DataService().ExecuteNonQueryBySp(CSet.cnStringHIS, com, "spEncTeamSave");
    }
}
