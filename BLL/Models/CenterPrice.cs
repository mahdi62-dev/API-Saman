using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BLL.Models;

[Table("CenterPrice")]
public class CenterPrice
{
    public CenterPrice()
    {
        CRUD = 1;
        FuncType = 0;
        CenterID = 1;
        CenterType = 0;
        PriceType = 0;
        BasePrice = 0;
    }

    public int CRUD { get; set; }
    public int FuncType { get; set; }

    [Description("شناسه")]
    public int PriceId { get; set; }

    [Description("نوع مرکز")]
    public byte CenterType { get; set; }

    [Description("نوع قیمت")]
    public byte PriceType { get; set; }

    [MaxLength(1000)]
    [Description("نام نوع قیمت")]
    public string? PriceTypeName { get; set; }

    [Description("مبلغ پایه")]
    public long BasePrice { get; set; }

    [MaxLength(16)]
    [Description("تاریخ شروع")]
    public string? StartDate { get; set; }

    [MaxLength(16)]
    [Description("تاریخ پایان")]
    public string? EndDate { get; set; }

    [MaxLength(16)]
    [Description("تاریخ عملیات")]
    public string? ActionDate { get; set; }

    [Description("کد مرکز")]
    public int CenterID { get; set; }

    // برای فیلتر/نمایش وضعیت در UI (فعال = بدون تاریخ پایان)
    public bool IsActive => string.IsNullOrWhiteSpace(EndDate);
}
