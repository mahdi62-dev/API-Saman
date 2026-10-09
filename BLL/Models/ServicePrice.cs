using System.ComponentModel.DataAnnotations.Schema;

namespace BLL.Models;

[Table("Service")]
public class ServicePrice
{
    public ServicePrice()
    {
        CRUD = 0;
        FuncType = 0;

        TotalPrice = 0;
        TotalProPrice = 0;
        TotalTechPrice = 0;
        InsPrice = 0;
        PatPrice = 0;
        ProInsPrice = 0;
        ProPatPrice = 0;
        TechInsPrice = 0;
        TechPatPrice = 0;

        RegDate = null;
        ServiceID = 0;
        EncID = 0;
        DrID = 0;
        IsOIC = false;
        ManualPrice = 0;
        IsOpr = false;
    }

    public int CRUD { get; set; }
    public int FuncType { get; set; }

    public double TotalPrice { get; set; }
    public double  TotalProPrice { get; set; }
    public double  TotalTechPrice { get; set; }
    public double  InsPrice { get; set; }
    public double  PatPrice { get; set; }
    public double  ProInsPrice { get; set; }
    public double  ProPatPrice { get; set; }
    public double  TechInsPrice { get; set; }
    public double TechPatPrice { get; set; }

    public string RegDate { get; set; }
    public int ServiceID { get; set; }
    public int EncID { get; set; }
    public int DrID { get; set; }
    public bool IsOIC { get; set; }
    public long ManualPrice { get; set; }

    public bool IsOpr { get; set; }
}