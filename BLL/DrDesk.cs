using System.Data;
using APP;
using BLL.Models;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL;

public class DrDesk
{
    private readonly ConvertDRowToModel _appConvertDRowToModel = new();
    private readonly ConvertDtToList _appConvertDtToList = new();

    public List<DrDeskEncHistory> DrDeskEncHistoryCRUD(Models.DrDesk DrDesk)
    {
        var com = new SqlCommand();

        com.Parameters.AddWithValue("@DrDeskID", DrDesk.DrDeskID);
        com.Parameters.AddWithValue("@EncID", DrDesk.EncID);
        com.Parameters.AddWithValue("@PatientID", DrDesk.PatientID);
        com.Parameters.AddWithValue("@FuncType", DrDesk.FuncType);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spDrDesk");
        return _appConvertDtToList.ConvertDataTable<DrDeskEncHistory>(dt);
    }

    public List<DrDeskEncDocuments> DrDeskEncDocumentsCRUD(Models.DrDesk DrDesk)
    {
        var com = new SqlCommand();

        com.Parameters.AddWithValue("@DrDeskID", DrDesk.DrDeskID);
        com.Parameters.AddWithValue("@EncID", DrDesk.EncID);
        com.Parameters.AddWithValue("@PatientID", DrDesk.PatientID);
        com.Parameters.AddWithValue("@FuncType", DrDesk.FuncType);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spDrDesk");
        var documents = _appConvertDtToList.ConvertDataTable<DrDeskEncDocuments>(dt);

        // Add only unmapped attachment tags from ADID=63. Existing form-linked
        // attachments continue to come from spDrDesk/vSFH unchanged.
        var attachCommand = new SqlCommand();
        attachCommand.Parameters.AddWithValue("@PatientID", DrDesk.PatientID);
        attachCommand.Parameters.AddWithValue("@FuncType", 1);
        var attachDt = dalData.GetDataTableBySP(CSet.cnStringHIS, attachCommand, "spDrDeskStandaloneAttach");
        documents.AddRange(_appConvertDtToList.ConvertDataTable<DrDeskEncDocuments>(attachDt));
        return documents;
    }

    public List<DrDeskEncServiceHistory> DrDeskStandaloneAttachmentHistoryCRUD(Models.DrDesk DrDesk)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@PatientID", DrDesk.PatientID);
        com.Parameters.AddWithValue("@AttTagID", DrDesk.SFIDType);
        com.Parameters.AddWithValue("@FuncType", 2);
        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spDrDeskStandaloneAttach");
        return _appConvertDtToList.ConvertDataTable<DrDeskEncServiceHistory>(dt);
    }

    public List<DrDeskEncServiceHistory> DrDeskEncServiceHistoryCRUD(Models.DrDesk DrDesk)
    {
        var com = new SqlCommand();

        com.Parameters.AddWithValue("@DrDeskID", DrDesk.DrDeskID);
        com.Parameters.AddWithValue("@EncID", DrDesk.EncID);
        com.Parameters.AddWithValue("@PatientID", DrDesk.PatientID);
        com.Parameters.AddWithValue("@WProfileID", DrDesk.WProfileID);
        com.Parameters.AddWithValue("@FuncType", DrDesk.FuncType);
        com.Parameters.AddWithValue("@SFID", DrDesk.SFIDType);


        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spDrDesk");
        return _appConvertDtToList.ConvertDataTable<DrDeskEncServiceHistory>(dt);
    }

    public DrDeskEncStatus DrDeskEncStatusCRUD(Models.DrDesk DrDesk)
    {
        var com = new SqlCommand();

        com.Parameters.AddWithValue("@DrDeskID", DrDesk.DrDeskID);
        com.Parameters.AddWithValue("@EncID", DrDesk.EncID);
        com.Parameters.AddWithValue("@FuncType", DrDesk.FuncType);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spDrDesk");

        DataRow dRow = null;
        if (dt.Rows.Count > 0)
            dRow = dt.Rows[0];

        return _appConvertDRowToModel.CreateItemFromRow<DrDeskEncStatus>(dRow);
    }
}