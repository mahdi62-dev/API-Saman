namespace BLL.Models.SAC;

public class UserPermission
{
    public int ResuID { get; set; }
    public string ResuName { get; set; } = "";
    public string Drowssap { get; set; } = "";
    public int PersID { get; set; }
    public string PersName { get; set; } = "";
    public bool IsDisable { get; set; }
}

public class SACRole
{
    public int RoleID { get; set; }
    public string RoleCode { get; set; } = "";
    public string RoleName { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public int SortID { get; set; }
    public int CenterID { get; set; } = 1;
    public int UserPersID { get; set; }
    public string ActionDate { get; set; } = "";
}

public class SACUserRoleItem : SACRole
{
    public int UserRoleID { get; set; }
    public int UserID { get; set; }
    public bool IsAssigned { get; set; }
    public bool IsChanged { get; set; }
}

public class SACPermissionItem
{
    public int ActionID { get; set; }
    public string ActionName { get; set; } = "";
    public int ModID { get; set; }
    public string ActionNameEn { get; set; } = "";
    public int ParentID { get; set; }
    public int CenterID { get; set; }

    public string ParentName { get; set; } = "";
    public string ModName { get; set; } = "";
    public bool IsAllow { get; set; }
    public bool IsChanged { get; set; }
}


public class ReportPermissionItem
{
    public int RepID { get; set; }
    public string Name { get; set; } = "";
    public string FullName { get; set; } = "";
    public int ParentID { get; set; }
    public bool IsRep { get; set; }
    public int RepType { get; set; }
    public string RepCode { get; set; } = "";
    public string DisplayText => string.IsNullOrWhiteSpace(RepCode) ? Name : $"{RepCode} - {Name}";
    public bool IsAllow { get; set; }
    public bool IsChanged { get; set; }
}
