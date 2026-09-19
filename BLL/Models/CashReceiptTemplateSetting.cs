namespace BLL.Models;

public class CashReceiptTemplateSetting
{
    public int TemplateID { get; set; }
    public string TemplateName { get; set; } = "";
    public string ReceiptType { get; set; } = "CashEnc";
    public string PaperSize { get; set; } = "Thermal80";
    public int WidthMm { get; set; } = 80;
    public int HeightMm { get; set; } = 0;
    public int MarginTopMm { get; set; } = 2;
    public int MarginRightMm { get; set; } = 2;
    public int MarginBottomMm { get; set; } = 2;
    public int MarginLeftMm { get; set; } = 2;
    public string FontName { get; set; } = "Tahoma";
    public int FontSize { get; set; } = 11;
    public bool ShowLogo { get; set; } = true;
    public string LogoPath { get; set; } = "images/logo-mini.png";
    public int LogoWidthMm { get; set; } = 16;
    public string CenterName { get; set; } = "سامان سلامت";
    public string CenterSubTitle { get; set; } = "";
    public string Address { get; set; } = "";
    public string Tel { get; set; } = "";
    public string FooterText { get; set; } = "";
    public bool ShowPageDetails { get; set; } = true;
    public bool ShowOperatorName { get; set; } = true;
    public bool ShowPrintDate { get; set; } = true;
    public int Copies { get; set; } = 1;
    public bool IsDefault { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public int UserPersID { get; set; }
    public string ActionDate { get; set; } = "";
}
