using APP;
using DAL;
using Microsoft.Data.SqlClient;

namespace BLL.Center;

public class CenterPrice
{
    private readonly ConvertDtToList _appConvertDtToList = new();

    public List<Models.CenterPrice> CenterPriceCRUD(Models.CenterPrice m)
    {
        var com = new SqlCommand();
        com.Parameters.AddWithValue("@CRUD", m.CRUD);
        com.Parameters.AddWithValue("@FuncType", m.FuncType);
        com.Parameters.AddWithValue("@PriceId", m.PriceId);
        com.Parameters.AddWithValue("@CenterType", m.CenterType);
        com.Parameters.AddWithValue("@PriceType", m.PriceType);
        AddParam(com, "@PriceTypeName", m.PriceTypeName);
        com.Parameters.AddWithValue("@BasePrice", m.BasePrice);
        AddParam(com, "@StartDate", m.StartDate);
        AddParam(com, "@EndDate", m.EndDate);
        AddParam(com, "@ActionDate", m.ActionDate);
        com.Parameters.AddWithValue("@CenterID", m.CenterID);

        var dalData = new DataService();
        var dt = dalData.GetDataTableBySP(CSet.cnStringHIS, com, "spCenterPrice");
        return _appConvertDtToList.ConvertDataTable<Models.CenterPrice>(dt);
    }

    public Models.CenterPrice GetByID(int priceId)
    {
        var list = CenterPriceCRUD(new Models.CenterPrice
        {
            CRUD = 1,
            PriceId = priceId
        });

        return list.FirstOrDefault() ?? new Models.CenterPrice();
    }

    public List<Models.CenterPrice> CenterPriceCreateNewVersion(Models.CenterPrice m)
    {
        m.CRUD = 6;
        return CenterPriceCRUD(m);
    }

    private static void AddParam(SqlCommand com, string name, object? value)
    {
        if (value is string str && string.IsNullOrWhiteSpace(str))
            value = DBNull.Value;

        com.Parameters.AddWithValue(name, value ?? DBNull.Value);
    }
}
