using System;

public class DelegatesDTO
{
    public int DelegateID { get; set; }
    public int? EmployeeID { get; set; }
    public string DelCode { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsDeleted { get; set; }

    public DelegatesDTO() { }

    public DelegatesDTO(int delegateID, int? employeeID, string delCode, bool? isActive, bool? isDeleted)
    {
        this.DelegateID = delegateID;
        this.EmployeeID = employeeID;
        this.DelCode = delCode;
        this.IsActive = isActive;
        this.IsDeleted = isDeleted;
    }
}
