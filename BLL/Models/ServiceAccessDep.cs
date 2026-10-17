namespace BLL.Models;

public sealed class ServiceAccessDep
{
    public int DepID { get; set; }
    public int ServiceCode { get; set; }
    public short ServiceCategory { get; set; }
    public int CenterID { get; set; }
}

public sealed class ServiceAccessDepUpdate
{
    public int ServiceCode { get; set; }
    public short ServiceCategory { get; set; }
    public int CenterID { get; set; }
    public List<int> DepIDs { get; set; } = new();
}
